using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class MoonBoss : IEnemy
{
	public delegate void AllEventsThrownCallback(bool allEventsThrown);

	public delegate void CancelActionsBehaviour();

	public delegate void CheckBlocksCallback(GameObject mortarBall);

	public delegate bool ActivateAngryStateCallback();

	public delegate bool CanThrowInvocationAnimation();

	private const float kScaleShield = 2f;

	private const float kOffsetHeight = 1.75f;

	private const float kImpactForce = 5f;

	private const float kHeightDamage = 1f;

	private const float kDistanceDamage = 3f;

	private const float kTimeToDisableBlocks = 2f;

	public MortarShooter mortarRight;

	public MortarShooter mortarLeft;

	public Collider colliderRight;

	public Collider colliderLeft;

	public GenericButton Button;

	public GameObject CinematicEventControllerGO;

	private MoonBossActive _angryMoonBoss;

	private MoonBossPassive _passiveMoonBoss;

	private Action _callbackIncrementStep;

	private bool _blockShoot;

	private bool _disableBlock;

	private float _deltaTime;

	private float _numDashesByStep;

	private bool IsStunned
	{
		get
		{
			return _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Stun;
		}
	}

	protected override void Start()
	{
		EnemyVisual.gameObject.SetActive(false);
		base.Start();
		_angryMoonBoss = _behaviorController.ActiveBehavior as MoonBossActive;
		_passiveMoonBoss = _behaviorController.PassiveBehavior as MoonBossPassive;
		HitByPlayerCollider.SetOverrideImpactForce(5f);
		mortarRight.AddCallbackFromBoss(CheckBlockMortarBall);
		mortarLeft.AddCallbackFromBoss(CheckBlockMortarBall);
		Button.SetCallbackAllEventThrown(EventsThrown, CancelActions);
	}

	public void ResetBlockShoot()
	{
		_blockShoot = false;
	}

	private void EventsThrown(bool allEventsThrown)
	{
		_blockShoot = true;
	}

	public void InitParameters(float timeDash, int numberDashes, float timeBetweenDashes, float delayDash, int maxAsteroidByBurst, float waitTimeBetweenBurst, float timeMinBetweenAsteroid, float timeMaxBetweenAsteroid, float delayTime, float radiusToBreakGround, int numberAsteroids, int numberMaxAsteroids, float percentageAsteroid, float distancePrediction, CoreographyMoonBoss.AddDestroyableGroundCallback callbackDestroyableGround, CoreographyMoonBoss.GetGroundCallback getGroundCallback, CoreographyMoonBoss.GetGroundCallback getGroundForRockCallback, CoreographyMoonBoss.GetSpawnAsteroid getSpawnAsteroidCallback, CoreographyMoonBoss.InstantiateProjectileCallback instantiateProjectileCallback, Action callbackIncrementStep)
	{
		_numDashesByStep = numberDashes;
		_callbackIncrementStep = callbackIncrementStep;
		_passiveMoonBoss.SetParameters(maxAsteroidByBurst, waitTimeBetweenBurst, timeMinBetweenAsteroid, timeMaxBetweenAsteroid, delayTime, radiusToBreakGround, numberAsteroids, numberMaxAsteroids, percentageAsteroid, distancePrediction, callbackDestroyableGround, getGroundCallback, getGroundForRockCallback, getSpawnAsteroidCallback, instantiateProjectileCallback, CanThrowAnimationInvocation, ActivateAngryState);
		_angryMoonBoss.InitParameters(timeDash, numberDashes, timeBetweenDashes, delayDash, ChangeToPassive);
	}

	private void CancelActions()
	{
		if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active)
		{
			_angryMoonBoss.CleanAction();
		}
		else if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
		{
			_passiveMoonBoss.CleanAction();
		}
	}

	private void CheckHitPlayer()
	{
		DragonCharacterController dragon = _player.GetDragon();
		Vector3 position = dragon.transform.position;
		Vector3 position2 = base.transform.position;
		if (position.y - position2.y < 1f && Vector3.SqrMagnitude(position - position2) < 9f && dragon.PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
		{
			dragon.GetCollisionController().HitByEnemyProjectile(position - base.transform.position, base.gameObject, AttackPower);
		}
	}

	private bool ActivateAngryState()
	{
		bool flag = _numDashesByStep > 0f;
		if (flag)
		{
			ChangeToAngry(false);
		}
		return flag;
	}

	public override void TakesDamage(int damage)
	{
	}

	public override void StunEnemy(float seconds)
	{
	}

	public void Init()
	{
		ChangeToPassive();
	}

	private void ChangeToAngry(bool incrementStep)
	{
		if (incrementStep && _callbackIncrementStep != null)
		{
			_callbackIncrementStep();
		}
		_angryMoonBoss.ResetState(incrementStep);
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
	}

	private void ChangeToPassive()
	{
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		_passiveMoonBoss.ResetState();
	}

	private bool CanThrowAnimationInvocation()
	{
		return !_disableBlock && !_blockShoot;
	}

	private void CheckBlockMortarBall(GameObject ball)
	{
		if (_blockShoot)
		{
			_blockShoot = false;
			if (base.transform.InverseTransformPoint(ball.transform.position).x < 0f)
			{
				colliderLeft.gameObject.SetActive(true);
				_behaviorController.SetSpeedAnimator(1f);
				_behaviorController.SetTriggerAnimator("SHIELD_L");
			}
			else
			{
				colliderRight.gameObject.SetActive(true);
				_behaviorController.SetSpeedAnimator(1f);
				_behaviorController.SetTriggerAnimator("SHIELD_R");
			}
			_disableBlock = true;
		}
	}

	private void HitAnimation()
	{
		_behaviorController.SetSpeedAnimator(1f);
		MasterAudio.PlaySoundAndForget("GPRocketExplosion");
		MasterAudio.PlaySoundAndForget("BossEp10Angry");
		_behaviorController.SetTriggerAnimator("HIT");
	}

	protected override void Update()
	{
		if (!_disableBlock)
		{
			return;
		}
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 2f)
		{
			_deltaTime = 0f;
			_disableBlock = false;
			colliderLeft.gameObject.SetActive(false);
			colliderRight.gameObject.SetActive(false);
			if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
			{
				_passiveMoonBoss.ResetState();
			}
		}
	}

	public override void TakesDamage(ProxyPlayer damager, Hit typeHit, int damage)
	{
		if (typeHit == Hit.PROJECTILE && !IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead)
		{
			Damage(damage);
			HitAnimation();
			if (!IsDead())
			{
				ChangeToAngry(true);
			}
			else
			{
				Death();
			}
		}
	}

	protected override void Death()
	{
		base.Death();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.InfiniteInmune(true);
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		if (CinematicEventControllerGO != null)
		{
			CinematicEventController[] components = CinematicEventControllerGO.GetComponents<CinematicEventController>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].ForceStartAnimation();
				if (components[i].IsMainCinematic)
				{
					components[i].SetEndCallback(OpenGate);
				}
			}
		}
		else
		{
			WaitAndReward();
		}
	}

	private void OpenGate()
	{
		DestroyEnemy();
	}

	private void WaitAndReward()
	{
		StartCoroutine(WaitAndRewardAndDestroy(0f));
	}

	private void OnDestroy()
	{
		if (_passiveMoonBoss != null)
		{
			_passiveMoonBoss.UnregisterCallbacks();
		}
	}
}
