using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyKickingBomb : IEnemy
{
	private enum Phase
	{
		IN_GROUND = 0,
		IN_MOVEMENT = 1,
		EXPLOTED = 2,
		EXPLODED_RESULTS = 3,
		END = 4
	}

	public delegate void RemoveKickingBall(EnemyKickingBomb bomb);

	public delegate EnemyKickingBomb AddKickingBall();

	private const float kMaxAngleToChangeArc = 90f;

	private const float kMaxTimeRecoverCollider = 0.3f;

	private const float kMaxTimeRecoverColliderBoss = 1f;

	private const float kSpeedRotation = 360f;

	private const float kMinDistanceToPickCoins = 1f;

	private const float kMaxRotationPerSeconds = 5f;

	private const float kDistanceOffsetKickBomb = 5f;

	private const float kHeightOffsetKickBomb = 3f;

	private const float kDistanceOffsetKickBombOutsideCone = 100f;

	public GameObject Particle;

	private bool _isKicked;

	private Phase _phase;

	private float _timeMovement;

	private float _coneVisionTarget;

	private float _height;

	private float _arc;

	private float _blastRadius;

	private Vector3 _targetPoint = Vector3.zero;

	private Vector3 _initPoint = Vector3.zero;

	private CherryPrefab[] _coins;

	private Collider _collider;

	private Vector3 _arcV = Vector3.zero;

	private float _deltaTime;

	private float _maxTimeRecoverCollider = 0.3f;

	private float _distance;

	private Vector3 _forwardTarget = Vector3.zero;

	private float _deltaTimeEnableCollider = -1f;

	private RemoveKickingBall _callback;

	private int _frameToResult;

	private bool _affectExplosionToPlayer = true;

	private bool _affectExplosionToBoss = true;

	private CoreographyPenguin.CallbackBombDestroy _callbackKickBomb;

	private bool _destroyBomb;

	public bool IsKicked
	{
		get
		{
			return _isKicked;
		}
	}

	public bool IsInMovement
	{
		get
		{
			return _phase == Phase.IN_MOVEMENT;
		}
	}

	public void Init(float timeMovement, float height, float arc, float blastRadius, Vector3 targetPoint, Vector3 initPoint, float coneVision, CherryPrefab[] coins, RemoveKickingBall callback, bool destroyBomb = false)
	{
		_affectExplosionToBoss = true;
		Particle.gameObject.SetActive(false);
		_isKicked = false;
		_phase = Phase.IN_GROUND;
		_deltaTime = 0f;
		_coneVisionTarget = coneVision;
		_timeMovement = timeMovement;
		_height = height;
		_arc = arc;
		_blastRadius = blastRadius;
		_targetPoint = targetPoint;
		_initPoint = initPoint;
		_callback = callback;
		base.transform.position = initPoint;
		_distance = Vector3.Distance(_initPoint, _targetPoint);
		_forwardTarget = targetPoint - initPoint;
		_forwardTarget.y = 0f;
		_deltaTimeEnableCollider = -1f;
		_forwardTarget.Normalize();
		_coins = coins;
		_frameToResult = 0;
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		_collider = GetComponent<Collider>();
		_collider.enabled = true;
		_destroyBomb = destroyBomb;
		if (EnemyVisual != null)
		{
			EnemyVisual.gameObject.SetActive(true);
			EnemyVisual.transform.rotation = Quaternion.identity;
		}
	}

	private void CheckStatesPhysics()
	{
		Phase phase = _phase;
		if (phase == Phase.IN_MOVEMENT)
		{
			Movement();
			CheckEnableCollider();
		}
	}

	private void CheckEnableCollider()
	{
		if (_deltaTimeEnableCollider >= 0f)
		{
			_deltaTimeEnableCollider += Time.deltaTime;
			if (_deltaTimeEnableCollider >= _maxTimeRecoverCollider)
			{
				_collider.enabled = true;
				_deltaTimeEnableCollider = -1f;
			}
		}
	}

	private void Movement()
	{
		_deltaTime += Time.deltaTime;
		if (EnemyVisual != null)
		{
			EnemyVisual.transform.Rotate(-EnemyVisual.transform.right * Time.deltaTime * 360f * 5f);
		}
		if (_deltaTime >= _timeMovement)
		{
			base.MyRigidbody.MovePosition(_targetPoint);
			Explosion();
		}
		else
		{
			Vector3 position = Vector3.Lerp(_initPoint, _targetPoint, HelperEaseCurves.GetLerpLinear(_deltaTime, _timeMovement));
			position += Mathf.Sin((float)Math.PI * HelperEaseCurves.GetLerpLinear(_deltaTime, _timeMovement)) * _height * _arcV;
			base.MyRigidbody.MovePosition(position);
		}
		int num = 0;
		while (_coins != null && num < _coins.Length)
		{
			if (_coins[num] != null && Vector3.SqrMagnitude(_coins[num].transform.position - base.transform.position) <= 1f)
			{
				_coins[num].Owner = IGameController.IGCInstance.PlayerControllerProxyRef;
				_coins[num].CherryPicked();
			}
			num++;
		}
	}

	private void CheckPlayer()
	{
		Vector3 position = base.transform.position;
		float radius = _blastRadius * _blastRadius;
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
			if (proxyPlayer != null && IsInsideExplosion(proxyPlayer.GetDragon().transform.position, position, radius) && proxyPlayer.GetDragon().PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
			{
				proxyPlayer.GetDragon().GetCollisionController().HitByEnemyProjectile(proxyPlayer.GetDragon().transform.position - base.transform.position, base.gameObject, AttackPower);
			}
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

	private void CheckStatesExplosion()
	{
		Phase phase = _phase;
		if (phase == Phase.EXPLODED_RESULTS)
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
				if (enemy.Tier != EnemyTier.TBOSS)
				{
					enemy.InstantDeath();
				}
				else if (_affectExplosionToBoss)
				{
					enemy.TakesDamage(IGameController.IGCInstance.PlayerControllerProxyRef, Hit.KICKING_BOMB, AttackPower);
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
		_phase = Phase.END;
		IGameController.IGCInstance.RemoveEnemy(this);
		if (_callback != null)
		{
			_callback(this);
		}
		if (_destroyBomb)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void Explosion()
	{
		_phase = Phase.EXPLOTED;
		if (_callbackKickBomb != null)
		{
			_callbackKickBomb(this);
		}
		if (_affectExplosionToPlayer)
		{
			CheckPlayer();
		}
		EnemyVisual.gameObject.SetActive(false);
		_phase = Phase.EXPLODED_RESULTS;
		_frameToResult++;
		Vector3 position = base.transform.position;
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, position, Quaternion.LookRotation(Vector3.up));
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EXPLOSION_BOMB, position, Quaternion.LookRotation(Vector3.up));
		}
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", position);
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((other.CompareTag("Player") || other.CompareTag("PlayerBot") || other.CompareTag("Enemy")) && !other.isTrigger && _phase == Phase.IN_GROUND)
		{
			Particle.SetActive(true);
			if (other.CompareTag("Enemy"))
			{
				_affectExplosionToPlayer = true;
			}
			MasterAudio.PlaySound3DAtVector3AndForget("GPBombKick", base.transform.position);
			_phase = Phase.IN_MOVEMENT;
			_isKicked = true;
			_arcV = Vector3.up;
			_arcV = Quaternion.AngleAxis(_arc, Vector3.forward) * _arcV;
			float num = Vector3.Angle(_arcV, other.transform.forward);
			if (num > 90f)
			{
				_arc *= -1f;
				_arcV = Vector3.up;
				_arcV = Quaternion.AngleAxis(_arc, Vector3.forward) * _arcV;
			}
			float f = Vector3.Angle(other.transform.forward, _forwardTarget);
			if (Mathf.Abs(f) > _coneVisionTarget)
			{
				_targetPoint = _initPoint + other.transform.forward * _distance;
			}
			_collider.enabled = false;
			_maxTimeRecoverCollider = 0.3f;
			if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>().Tier == EnemyTier.TBOSS)
			{
				Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
				Vector3 position2 = other.transform.position;
				Vector3 normalized = (position - position2).normalized;
				float num2 = Vector3.Angle(other.transform.forward, normalized);
				if (num2 < _coneVisionTarget)
				{
					normalized.x = 0f;
					normalized.Normalize();
					_targetPoint = position + normalized * 5f;
					_height = 3f;
				}
				else
				{
					_targetPoint = _initPoint + other.transform.forward * 100f;
				}
				_affectExplosionToBoss = false;
				_maxTimeRecoverCollider = 1f;
			}
			_deltaTimeEnableCollider = 0f;
		}
		else if (!other.CompareTag("Player") && !other.isTrigger && _phase == Phase.IN_MOVEMENT)
		{
			Explosion();
		}
	}

	public void SetCallbackKickingBomb(CoreographyPenguin.CallbackBombDestroy callback)
	{
		_callbackKickBomb = callback;
	}

	public void SetAffectPlayer(bool affectPlayer)
	{
		_affectExplosionToPlayer = affectPlayer;
	}

	protected override void FixedUpdate()
	{
		CheckStatesPhysics();
	}

	protected override void Update()
	{
		CheckStatesExplosion();
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.KICKING_BOMB;
	}
}
