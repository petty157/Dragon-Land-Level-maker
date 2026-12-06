using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SamuraiBoss : IEnemy
{
	public delegate void SetInvulnerableCallback(bool invulnerable);

	private const float kScaleShield = 2f;

	private const float kOffsetHeight = 1.75f;

	private const float kImpactForce = 5f;

	private const float kHeightDamage = 1f;

	private const float kDistanceDamage = 3f;

	public Transform ParentHitPoints;

	private Action _callbackHit;

	private CoreographySamurai.ChargingShuriken _needSpawnShuriken;

	private AngrySamuraiBossBehaviour _angrySamurai;

	private ShurikenSamuraiBossBehaviour _shurikenStateSamurai;

	private SamuraiBossStunBehaviour _samuraiBossStun;

	private Vector3 _targetPoint = Vector3.zero;

	private GameObject _shieldBoss;

	private bool _invulnerable;

	private bool IsStunned
	{
		get
		{
			return _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Stun;
		}
	}

	protected override void Start()
	{
		base.Start();
		_angrySamurai = _behaviorController.ActiveBehavior as AngrySamuraiBossBehaviour;
		_shurikenStateSamurai = _behaviorController.PassiveBehavior as ShurikenSamuraiBossBehaviour;
		_samuraiBossStun = _behaviorController.StunnedBehavior as SamuraiBossStunBehaviour;
		HitByPlayerCollider.SetOverrideImpactForce(5f);
		HitByPlayerCollider.SetGetDirectionCallback(GetDirectionHit);
	}

	public void InitParameters(int numberShurikens, int numberWaves, int numberShurikensFollowingPlayer, int numberWavesFollowingPlayer, float prechargeTime, float staticRotationTime, float jumpTime, float speedMovement, float accelTime, float maxRotation, float timeToFollowPlayer, float delayBeforeRotation, float timeRotatingBeforeThrowShuriken, float delayBetweenWaves, float delayBetweenShurikens, bool isInCircleFormation, float delayBetweenWavesFollowingPlayer, float delayBetweenShurikenFollowingPlayer, string nameProjectile, float velocityShuriken, float lifeTimeShuriken, float timeStunned, Vector3 endPoint, Action callbackHit, CoreographySamurai.ChargingShuriken needChargeShuriken)
	{
		_shurikenStateSamurai.SetParameters(delayBeforeRotation, timeRotatingBeforeThrowShuriken, delayBetweenWaves, delayBetweenShurikens, delayBetweenWavesFollowingPlayer, delayBetweenShurikenFollowingPlayer, numberWaves, numberShurikens, numberWavesFollowingPlayer, numberShurikensFollowingPlayer, isInCircleFormation, nameProjectile, velocityShuriken, lifeTimeShuriken, FinishThrowShuriken);
		_samuraiBossStun.SetParameters(timeStunned, jumpTime, staticRotationTime, endPoint, RecoverStun, SetInvulnerable, CheckHitPlayer);
		_needSpawnShuriken = needChargeShuriken;
		_targetPoint = endPoint;
		_angrySamurai.SetParameters(accelTime, speedMovement, maxRotation, timeToFollowPlayer, prechargeTime, staticRotationTime, HitWall);
		_callbackHit = callbackHit;
	}

	private Vector3 GetDirectionHit(ref bool updateDirection)
	{
		Vector3 result = Vector3.zero;
		if (ParentHitPoints != null)
		{
			updateDirection = true;
			Vector3 position = _player.GetDragon().transform.position;
			updateDirection = true;
			float num = 1E+11f;
			int childCount = ParentHitPoints.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Vector3 position2 = ParentHitPoints.GetChild(i).position;
				position2.y = position.y;
				Vector3 vector = position2 - position;
				float num2 = Vector3.SqrMagnitude(vector);
				if (num2 < num)
				{
					num = num2;
					result = vector;
				}
			}
		}
		return result;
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

	public override void TakesDamage(int damage)
	{
	}

	private void SetInvulnerable(bool invulnerable)
	{
		_invulnerable = invulnerable;
		if (_invulnerable)
		{
			if (!_shieldBoss)
			{
				_shieldBoss = UnityEngine.Object.Instantiate(Resources.Load("Shield_boss"), Vector3.zero, Quaternion.identity) as GameObject;
				_shieldBoss.transform.SetParent(EnemyVisual.transform);
				_shieldBoss.transform.localPosition = Vector3.up * 1.75f;
				_shieldBoss.transform.localScale = Vector3.one * 2f;
			}
			if (!_shieldBoss.activeSelf)
			{
				_shieldBoss.SetActive(true);
			}
		}
		else if ((bool)_shieldBoss && _shieldBoss.activeSelf)
		{
			_shieldBoss.SetActive(false);
		}
	}

	private void HitWall()
	{
		_shurikenStateSamurai.ChangeThrowShurikens(ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CONSECUTIVE);
		SetInvulnerable(false);
		ChangeToStun(false);
	}

	public override void StunEnemy(float seconds)
	{
	}

	public void Init()
	{
		SetInvulnerable(true);
		ChangeToAngry();
		float y = PhysicsHelper.GetGroundCollision(_player.GetDragon().transform.position).y;
		_shurikenStateSamurai.SetHeightPlayer(y);
	}

	private void RecoverStun(bool followPlayer)
	{
		if (_needSpawnShuriken != null && _needSpawnShuriken(followPlayer))
		{
			ChangeToShuriken();
		}
		else
		{
			ChangeToAngry();
		}
	}

	private void ChangeToShuriken()
	{
		SetInvulnerable(true);
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		_shurikenStateSamurai.ResetState();
	}

	public bool SpawnShurikenInPool(int maxShurikens, string nameProjectile)
	{
		return _shurikenStateSamurai.SpawnShuriken(maxShurikens, nameProjectile);
	}

	private void ChangeToAngry()
	{
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
		_angrySamurai.ResetState();
	}

	private void ChangeToStun(bool hit)
	{
		if (_behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Stun)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Stun);
			_samuraiBossStun.ResetState();
		}
		if (hit)
		{
			_shurikenStateSamurai.ChangeThrowShurikens(ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE);
			_samuraiBossStun.Hit(_targetPoint);
		}
	}

	private void FinishThrowShuriken()
	{
		ChangeToAngry();
	}

	private void DeadAnimation()
	{
		_behaviorController.SetTriggerAnimator("Death");
	}

	public override void TakesDamage(ProxyPlayer damager, Hit typeHit, int damage)
	{
		if (typeHit != Hit.TRAP || _invulnerable)
		{
			return;
		}
		SetInvulnerable(true);
		Damage(damage);
		if (!IsDead())
		{
			if (_callbackHit != null)
			{
				_callbackHit();
			}
			ChangeToStun(true);
		}
		else
		{
			Death();
		}
	}

	protected override void Death()
	{
		base.Death();
		DeadAnimation();
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		MasterAudio.PlaySoundAndForget("BossEp9Die");
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	private void OnDestroy()
	{
		if (HitByPlayerCollider != null)
		{
			HitByPlayerCollider.ReleaseGetDirectionCallback();
		}
		if (_samuraiBossStun != null)
		{
			_samuraiBossStun.UnregisterCallbacks();
		}
	}
}
