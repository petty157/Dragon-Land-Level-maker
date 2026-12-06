using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryWalkerWormBehavior : EnemyBehavior
{
	public enum Direction
	{
		HORIZONTAL = 0,
		VERTICAL = 1
	}

	[HideInInspector]
	public bool IsFollowing;

	public DetectAction BehaviourDetectAction;

	public float ChaseSpeed = 5f;

	public float AccelTime = 2f;

	public float ChaseTime = 4f;

	public float BreakTime = 2f;

	public float StopTime = 1f;

	public float MaxRadiusFollow = 5f;

	public float MinTimeDirectionChange = 1f;

	public float AccelPerHit = 0.5f;

	public float MaxChaseSpeed = 7f;

	private float _timeCounter;

	private float _lastDirectionChange;

	private GameObject _dustParticles;

	private Direction _direction = Direction.VERTICAL;

	private Vector3 _forward;

	public GameObject MinionPrefab;

	public List<SpikyWormBossMinionBehavior> _minions;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		IsFollowing = true;
		_timeCounter = 0f;
		_direction = Direction.VERTICAL;
		_lastDirectionChange = Time.time;
		EffectAngry();
		GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-walker");
		_forward = _player.GetDragon().transform.position - base.transform.position;
		_forward.x = 0f;
		_forward.y = 0f;
		_forward.Normalize();
		for (int i = 0; i < _minions.Count; i++)
		{
			_minions[i].WormHead = this;
			IEnemy component = _minions[i].GetComponent<IEnemy>();
			if (i == 0)
			{
				_minions[i].FollowEnemy(_baseEnemy);
			}
			else
			{
				_minions[i].FollowEnemy(_minions[i - 1].GetComponent<IEnemy>());
			}
			_minions[i].GetComponent<Rigidbody>().isKinematic = true;
			component.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		}
	}

	public override float GetSpeed()
	{
		return CurrentSpeed();
	}

	public override void TakesDamage(int damage)
	{
		if (_baseEnemy.HP > 0 && _minions.Count < 9)
		{
			GameObject gameObject = Object.Instantiate(MinionPrefab, _minions[_minions.Count - 1].transform.position, _minions[_minions.Count - 1].transform.rotation) as GameObject;
			SpikyWormBossMinionBehavior component = gameObject.GetComponent<SpikyWormBossMinionBehavior>();
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<IEnemy>().SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
			component.WormHead = this;
			component.FollowEnemy(_minions[_minions.Count - 1].GetComponent<IEnemy>());
			component.SetRoamPositions(_minions[_minions.Count - 1].GetRoamPositions());
			_minions.Add(component);
			Object.Destroy(Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), gameObject.transform.position + Vector3.up * 0.5f, gameObject.transform.rotation), 3f);
		}
		ChaseSpeed = Mathf.Min(ChaseSpeed + AccelPerHit, MaxChaseSpeed);
	}

	public override void Death()
	{
		for (int i = 0; i < _minions.Count; i++)
		{
			_minions[i].GetComponent<IEnemy>().Invulnerable = false;
			_minions[i].GetComponent<IEnemy>().InstantDeath();
		}
	}

	protected float CurrentSpeed()
	{
		float num = 1f;
		if (_timeCounter < AccelTime)
		{
			num = Mathf.Lerp(0f, 1f, _timeCounter / AccelTime * (_timeCounter / AccelTime));
		}
		if (_baseEnemy.EnemyMob == null && (BehaviourDetectAction == DetectAction.ATTACK_BY_TIME || (BehaviourDetectAction == DetectAction.ATTACK_BY_DISTANCE && Vector3.Distance(_player.GetDragon().transform.position, base.transform.position) > MaxRadiusFollow)) && _timeCounter > ChaseTime)
		{
			num = Mathf.Lerp(1f, 0f, (_timeCounter - ChaseTime) / BreakTime);
		}
		return ChaseSpeed * num;
	}

	private void UpdateMovement()
	{
		if (_player != null && !(_player.GetDragon() == null))
		{
			if (Time.time - _lastDirectionChange >= MinTimeDirectionChange && base.transform.InverseTransformPoint(_player.GetDragon().transform.position).z < 0f)
			{
				SwitchDirection();
			}
			_movement = _forward * CurrentSpeed();
		}
	}

	private bool PausedEnemy()
	{
		return TutorialManager.Instance.IsTutorialActive() || IGameController.GameTimeScale == 0f;
	}

	private void FixedUpdate()
	{
		Rigidbody component = GetComponent<Rigidbody>();
		if (!component.isKinematic)
		{
			component.isKinematic = true;
		}
		if (PausedEnemy())
		{
			return;
		}
		UpdateMovement();
		if (!IGameController.IGCInstance.Is2DLevel || !PhysicsHelper.IsBlockedEnemy(base.transform))
		{
			GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + _movement * Time.deltaTime * _baseEnemy.GetSpeedModifierFactor());
		}
		_timeCounter += Time.fixedDeltaTime;
		if (BehaviourDetectAction == DetectAction.ATTACK_BY_TIME)
		{
			if (_timeCounter > ChaseTime + BreakTime + StopTime)
			{
				ChangeBehaviourToIdle();
			}
		}
		else if (Vector3.Distance(_player.GetDragon().transform.position, base.transform.position) > MaxRadiusFollow)
		{
			ChangeBehaviourToIdle();
		}
		if (PhysicsHelper.HaveTurnAround(base.transform, _behaviorController.CanFall))
		{
			SwitchDirection();
		}
	}

	private void SwitchDirection()
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		if (_direction == Direction.VERTICAL)
		{
			_direction = Direction.HORIZONTAL;
		}
		else
		{
			_direction = Direction.VERTICAL;
		}
		_lastDirectionChange = Time.time;
		if (_direction == Direction.VERTICAL)
		{
			vector.x = 0f;
			vector.Normalize();
		}
		else
		{
			vector.z = 0f;
			vector.Normalize();
		}
		_forward = vector.normalized;
		foreach (SpikyWormBossMinionBehavior minion in _minions)
		{
			minion.AddRoamPoint(base.transform.position);
		}
	}

	private void ChangeBehaviourToIdle()
	{
		if (_baseEnemy.EnemyMob != null)
		{
			IsFollowing = false;
		}
		else
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	private void EffectAngry()
	{
		if ((bool)_dustParticles)
		{
			Object.Destroy(_dustParticles);
		}
		_dustParticles = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("dustEnemy", ResourcesFolderPathHelper.ENEMY_PARTICLES)), base.transform.position - base.transform.forward * 0.5f, Quaternion.LookRotation(-base.transform.forward)) as GameObject;
		_dustParticles.transform.parent = base.transform;
		StartCoroutine(StopParticlesAfter(_dustParticles.GetComponent<ParticleSystem>(), AccelTime + ChaseTime));
		MasterAudio.PlaySoundAndForget("GPEnemyAlert");
	}

	private IEnumerator StopParticlesAfter(ParticleSystem emitter, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (emitter != null)
		{
			emitter.Stop();
		}
	}

	private void OnDisable()
	{
		if ((bool)_dustParticles)
		{
			Object.Destroy(_dustParticles);
		}
	}
}
