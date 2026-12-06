using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class MortarBall : DamageObject
{
	private enum STATE
	{
		NONE = 0,
		IN_MOVEMENT = 1,
		EXPLOTED = 2,
		EXPLODED_RESULTS = 3,
		END = 4
	}

	private const float kMaxTimeRecoverCollider = 0.5f;

	private const float kSpeedRotation = 360f;

	private const float kMaxRotationPerSeconds = 5f;

	public GameObject MeshBall;

	public Rigidbody MyRigidbody;

	private float _timeMovement;

	private float _height;

	private float _blastRadius;

	private Vector3 _targetPoint = Vector3.zero;

	private Vector3 _initPoint = Vector3.zero;

	private int _frameToResult;

	private float _deltaTimeEnableCollider;

	private float _deltaTime;

	private Collider _collider;

	private STATE _phase;

	public void Init(float timeMovement, float height, float blastRadius, Vector3 targetPoint, Vector3 initPoint)
	{
		_timeMovement = timeMovement;
		_height = height;
		_blastRadius = blastRadius;
		_targetPoint = targetPoint;
		_initPoint = initPoint;
		_frameToResult = 0;
		_collider = GetComponent<Collider>();
		_collider.enabled = false;
		_phase = STATE.IN_MOVEMENT;
		MasterAudio.PlaySoundAndForget("GPBombFall");
	}

	private void CheckEnableCollider()
	{
		if (_deltaTimeEnableCollider >= 0f)
		{
			_deltaTimeEnableCollider += Time.deltaTime;
			if (_deltaTimeEnableCollider >= 0.5f)
			{
				_collider.enabled = true;
				_deltaTimeEnableCollider = -1f;
			}
		}
	}

	private void Movement()
	{
		_deltaTime += Time.deltaTime;
		if (MeshBall != null)
		{
			MeshBall.transform.Rotate(-base.transform.right * Time.deltaTime * 360f * 5f);
		}
		if (_deltaTime >= _timeMovement)
		{
			MyRigidbody.MovePosition(_targetPoint);
			Explosion();
		}
		else
		{
			Vector3 position = Vector3.Lerp(_initPoint, _targetPoint, HelperEaseCurves.GetLerpLinear(_deltaTime, _timeMovement));
			position += Mathf.Sin((float)Math.PI * HelperEaseCurves.GetLerpLinear(_deltaTime, _timeMovement)) * _height * Vector3.up;
			MyRigidbody.MovePosition(position);
		}
	}

	private void CheckFramesExplosion()
	{
		switch (_frameToResult)
		{
		case 1:
			_frameToResult++;
			break;
		case 2:
			CheckExplosionBoxes();
			break;
		case 3:
			CheckExplosionEnemies();
			break;
		case 4:
			CheckExplosionBreakableBlocks();
			break;
		case 5:
			CheckExplosionBrokenPlatforms();
			break;
		case 6:
			CheckEndExplosion();
			break;
		}
	}

	private void CheckStatesPhysics()
	{
		STATE phase = _phase;
		if (phase == STATE.IN_MOVEMENT)
		{
			Movement();
			CheckEnableCollider();
		}
	}

	private void CheckStatesExplosion()
	{
		STATE phase = _phase;
		if (phase == STATE.EXPLODED_RESULTS)
		{
			CheckFramesExplosion();
		}
	}

	private bool IsInsideExplosion(Vector3 target, Vector3 startPosition, float radius)
	{
		return Vector3.SqrMagnitude(target - startPosition) < radius;
	}

	private void CheckExplosionBoxes()
	{
		Vector3 position = base.transform.position;
		List<Box> boxes = IGameController.IGCInstance.GetBoxes();
		float radius = _blastRadius * _blastRadius;
		for (int i = 0; i < boxes.Count; i++)
		{
			if ((bool)boxes[i] && IsInsideExplosion(boxes[i].transform.position, position, radius))
			{
				boxes[i].OnHitInBox(false);
			}
		}
		_frameToResult++;
	}

	private void CheckExplosionEnemies()
	{
		Vector3 position = base.transform.position;
		float radius = _blastRadius * _blastRadius;
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		for (int i = 0; i < enemies.Count; i++)
		{
			IEnemy enemy = enemies[i];
			if ((bool)enemy && IsInsideExplosion(enemy.transform.position, position, radius) && enemy.GetEnemyType() != EnemyType.KICKING_BOMB)
			{
				if (enemy.Tier != IEnemy.EnemyTier.TBOSS)
				{
					enemy.InstantDeath();
				}
				else
				{
					enemy.TakesDamage(IGameController.IGCInstance.PlayerControllerProxyRef, IEnemy.Hit.PROJECTILE, AttackPower);
				}
			}
		}
		_frameToResult++;
	}

	private void CheckExplosionBreakableBlocks()
	{
		Vector3 position = base.transform.position;
		List<BreakableBlock> breakableBlocks = IGameController.IGCInstance.GetBreakableBlocks();
		float radius = _blastRadius * _blastRadius;
		for (int i = 0; i < breakableBlocks.Count; i++)
		{
			if (IsInsideExplosion(breakableBlocks[i].transform.position, position, radius))
			{
				breakableBlocks[i].Break();
			}
		}
		_frameToResult++;
	}

	private void CheckExplosionBrokenPlatforms()
	{
		Vector3 position = base.transform.position;
		float radius = _blastRadius * _blastRadius;
		List<PlatformDisappear> platformsDisappear = IGameController.IGCInstance.GetPlatformsDisappear();
		for (int i = 0; i < platformsDisappear.Count; i++)
		{
			if (IsInsideExplosion(platformsDisappear[i].transform.position, position, radius))
			{
				platformsDisappear[i].ActivatePlatform();
			}
		}
		_frameToResult++;
	}

	private void CheckEndExplosion()
	{
		_phase = STATE.END;
		base.gameObject.SetActive(false);
	}

	public void Explosion()
	{
		_phase = STATE.EXPLOTED;
		_phase = STATE.EXPLODED_RESULTS;
		_frameToResult++;
		Vector3 position = base.transform.position;
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, position, Quaternion.LookRotation(Vector3.up));
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") && !other.isTrigger && _phase == STATE.IN_MOVEMENT)
		{
			if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
			{
				MasterAudio.PlaySoundAndForget("BossEp10Shield");
			}
			else
			{
				MasterAudio.PlaySoundAndForget("EFExplosion");
			}
			Explosion();
		}
	}

	private void FixedUpdate()
	{
		CheckStatesPhysics();
	}

	private void Update()
	{
		CheckStatesExplosion();
	}
}
