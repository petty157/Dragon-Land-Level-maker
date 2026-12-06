using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PenguinBoss : IEnemy
{
	public delegate bool BossCanDestroyEgg();

	private CoreographyPenguin.BreakEggs _allEggsBroken;

	private CoreographyPenguin.CallbackBombDestroy _callbackDestroyBomb;

	private Action _cleanAllObjects;

	private Action _callbackIncrementStep;

	private bool _needRespawnEggs;

	private float _heightDamage = 2f;

	private float _distanceDamage = 2f;

	private float _delayAppearEggs;

	private float _deltaTime;

	private bool _firstRespawn = true;

	private Animator _animator;

	private AngryPenguinBossBehaviour _angryPenguin;

	private bool IsStunned
	{
		get
		{
			return _angryPenguin.StateBoss == AngryPenguinBossBehaviour.State.STUNNED;
		}
	}

	protected override void Start()
	{
		_animator = GetComponentInChildren<Animator>();
		base.Start();
		_angryPenguin = _behaviorController.ActiveBehavior as AngryPenguinBossBehaviour;
	}

	public void InitCallbacks(Action callbackAppearEggs, CoreographyPenguin.BreakEggs eggsBroken, Action callbackIncrementStep, Action cleanAllObjects, CoreographyPenguin.CallbackBombDestroy callbackDestroyBomb)
	{
		_allEggsBroken = eggsBroken;
		callbackAppearEggs = (Action)Delegate.Combine(callbackAppearEggs, new Action(CheckHitPlayer));
		_angryPenguin.SetCallbackAfterJumping(callbackAppearEggs);
		_callbackIncrementStep = callbackIncrementStep;
		_cleanAllObjects = cleanAllObjects;
		_callbackDestroyBomb = callbackDestroyBomb;
	}

	private void CheckHitPlayer()
	{
		ProxyPlayer playerControllerProxyRef = IGameController.IGCInstance.PlayerControllerProxyRef;
		Vector3 position = playerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = base.transform.position;
		if (position.y - position2.y < _heightDamage && Vector3.SqrMagnitude(position - position2) < _distanceDamage * _distanceDamage && playerControllerProxyRef.GetDragon().PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
		{
			playerControllerProxyRef.GetDragon().GetCollisionController().HitByEnemyProjectile(playerControllerProxyRef.GetDragon().transform.position - base.transform.position, base.gameObject, AttackPower);
		}
	}

	public void InitParameters(float accelTime, float chaseSpeed, float maxRotation, float maxTimeStunned, float delayAppearEggs, int stepEnemy, float distanceDamage, float heightDamage, float forceImpact)
	{
		_delayAppearEggs = delayAppearEggs;
		_distanceDamage = distanceDamage;
		_heightDamage = heightDamage;
		_angryPenguin.SetParameters(accelTime, chaseSpeed, maxRotation, maxTimeStunned, stepEnemy);
		HitByPlayerCollider.SetOverrideImpactForce(forceImpact);
	}

	public void NeedRespawn()
	{
		_needRespawnEggs = true;
	}

	public bool CanDestroyEgg()
	{
		return _angryPenguin.CanDestroyEggs;
	}

	private void Stun()
	{
		_angryPenguin.Stunned();
		_needRespawnEggs = false;
		_deltaTime = 0f;
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_Stunned_bosses"), base.transform.position + base.transform.up * 7f, Quaternion.LookRotation(Vector3.up)), 2f);
	}

	public override void TakesDamage(int damage)
	{
	}

	private void CheckStepBoss()
	{
		if (_callbackIncrementStep != null)
		{
			_callbackIncrementStep();
		}
	}

	public override void TakesDamage(ProxyPlayer damager, Hit typeHit, int damage)
	{
		if (typeHit == Hit.KICKING_BOMB)
		{
			Damage(damage);
			if (!IsDead())
			{
				MasterAudio.PlaySoundAndForget("BossDizzy");
				CheckStepBoss();
				Stun();
			}
			else
			{
				MasterAudio.PlaySoundAndForget("GPEnemyPenguinDie");
				Death();
			}
		}
	}

	protected override void Death()
	{
		base.Death();
		if (_cleanAllObjects != null)
		{
			_cleanAllObjects();
		}
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		_animator.SetBool("dead", true);
		_animator.SetTrigger("Death");
		_animator.ResetTrigger("Alive");
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	public bool BreakEgg(EggPenguin egg)
	{
		if (_allEggsBroken(egg) && !IsStunned)
		{
			RespawnEggs();
		}
		return true;
	}

	private void RespawnEggs()
	{
		if (_cleanAllObjects != null)
		{
			_cleanAllObjects();
		}
		_needRespawnEggs = true;
		_angryPenguin.ChangeAnimation("Search");
		_angryPenguin.ChangeState(AngryPenguinBossBehaviour.State.IDLE);
		_deltaTime = 0f;
	}

	public bool DecrementBomb(EnemyKickingBomb bomb)
	{
		if (_callbackDestroyBomb != null && _callbackDestroyBomb(bomb) && !IsStunned)
		{
			RespawnEggs();
		}
		return true;
	}

	protected override void Update()
	{
		if (_needRespawnEggs)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime >= _delayAppearEggs || _firstRespawn)
			{
				if (_firstRespawn)
				{
					_angryPenguin.ChangeState(AngryPenguinBossBehaviour.State.JUMPING_PREPARING);
				}
				else
				{
					_angryPenguin.ChangeStateWaiting(AngryPenguinBossBehaviour.State.JUMPING_PREPARING, true);
				}
				_firstRespawn = false;
				_needRespawnEggs = false;
				_deltaTime = 0f;
			}
		}
		base.Update();
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!collision.collider.CompareTag("Enemy"))
		{
			return;
		}
		IEnemy component = collision.collider.GetComponent<IEnemy>();
		if ((bool)component && component.GetEnemyType() != EnemyType.KICKING_BOMB && component.Tier != EnemyTier.TBOSS)
		{
			component.InstantDeath();
			Rigidbody component2 = component.GetComponent<Rigidbody>();
			if (component2 != null)
			{
				component2.detectCollisions = false;
			}
			EffectDeathSpecialEarth effectDeathSpecialEarth = component.gameObject.AddComponent<EffectDeathSpecialEarth>();
			effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
		}
		else if ((bool)component && component.GetEnemyType() == EnemyType.KICKING_BOMB)
		{
			EnemyKickingBomb enemyKickingBomb = component as EnemyKickingBomb;
			if (enemyKickingBomb.IsInMovement)
			{
				enemyKickingBomb.Explosion();
			}
		}
	}
}
