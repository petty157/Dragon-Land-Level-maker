using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyWalker : IEnemy
{
	private bool _isEnemyAngry;

	protected Animator _animator;

	public float VisionAngle = 90f;

	public float VisionDistance = 7f;

	public float TimeIdleAfterHit = 2f;

	private float _timeCounter;

	private bool _canGetAngry = true;

	private bool _usePlayMaker;

	protected override void Awake()
	{
		base.Awake();
		_animator = GetComponentInChildren<Animator>();
	}

	protected override void Start()
	{
		_usePlayMaker = GetComponent<PlayMakerFSM>() != null && _behaviorController.ActiveBehavior == null && _behaviorController.PassiveBehavior == null;
		base.Start();
		UseGravity = true;
	}

	public override float GetVisionDistance()
	{
		return VisionDistance;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.WALKER;
	}

	protected override void Update()
	{
		base.Update();
		if (_dead || !IGameController.IGCInstance || !IGameController.IGCInstance.LevelStarted || !CanAffectWater || _usePlayMaker || _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.None)
		{
			return;
		}
		LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), 0.1f);
		_animator.SetFloat("speed", _behaviorController.GetSpeed());
		if (!CanChangeBehaviourState())
		{
			return;
		}
		if (!_canGetAngry)
		{
			_timeCounter += Time.deltaTime;
			if (_timeCounter > TimeIdleAfterHit)
			{
				_canGetAngry = true;
			}
		}
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
			if (_isEnemyAngry || !_canGetAngry || _behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Passive)
			{
				continue;
			}
			Vector3 vector = proxyPlayer.GetDragon().transform.position - base.transform.position;
			if (VisionDistance > 0f && Vector3.Angle(vector, base.transform.forward) < VisionAngle && vector.y <= GameData.Instance.GetGlobalsEnemyByKey("enemy_height_angry", 1.5f) && Vector3.SqrMagnitude(vector) < VisionDistance * VisionDistance)
			{
				if (EnemyMob == null)
				{
					SetAngry(proxyPlayer);
					continue;
				}
				CheckStateAngry();
				_isEnemyAngry = true;
				EnemyMob.ChangeMobState(BehaviorController.BehaviorState.Active, proxyPlayer);
			}
		}
	}

	protected override void OnMobActionStart(object sender, OnMobActionStart e)
	{
		base.OnMobActionStart(sender, e);
		BehaviorController.BehaviorState state = e._state;
		if (state == BehaviorController.BehaviorState.Active)
		{
			SetAngry(e._dragon);
		}
	}

	protected override void OnMobActionEnd(object sender, OnMobActionEnd e)
	{
		base.OnMobActionEnd(sender, e);
		_isEnemyAngry = false;
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	public override void SetAngry(ProxyPlayer player)
	{
		base.SetAngry(player);
		CheckStateAngry();
		if (_behaviorController.GetCurrentBehavior().ShouldPlaySurpriseAnimation())
		{
			_animator.SetTrigger("Alert");
		}
	}

	protected virtual void CheckStateAngry()
	{
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
	}

	public override void PlayerWasHit()
	{
		base.PlayerWasHit();
		if (_behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.None && CanChangeBehaviourState())
		{
			_animator.SetTrigger("Attack");
			_canGetAngry = false;
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == Hit.PHYSIC)
		{
			if (!_usePlayMaker)
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
			}
			if ((bool)EnemyVisual)
			{
				SmashEnemy smashEnemy = EnemyVisual.AddComponent<SmashEnemy>();
				smashEnemy.Smash(0.3f);
			}
		}
	}

	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyWalkerDeath");
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		if (_animator != null)
		{
			_animator.SetTrigger("Death");
		}
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	public override string GetEnemyName()
	{
		return "EnemyWalker" + GetTierString();
	}

	protected void OnDrawGizmosSelected()
	{
	}
}
