using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyChained : IEnemy
{
	public float VisionAngle = 90f;

	public float VisionDistance = 7f;

	public float AngryInterval = 6f;

	public GameObject House;

	public VisualChain Chain;

	public float MaxDistance;

	private float _lastAngryTime;

	private Animator _animator;

	protected override void Start()
	{
		base.Start();
		_lastAngryTime = 0f;
		_animator = GetComponentInChildren<Animator>();
	}

	protected override void Update()
	{
		base.Update();
		if (_dead)
		{
			return;
		}
		LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), 0.1f);
		_animator.SetFloat("speed", _behaviorController.GetSpeed());
		if (_player == null)
		{
			_player = IGameController.IGCInstance.PlayerControllerProxyRef;
		}
		if (_player != null && _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive && Time.time > _lastAngryTime + AngryInterval)
		{
			Vector3 vector = _player.GetDragon().transform.position - House.transform.position;
			if (Vector3.Angle(vector, base.transform.forward) < VisionAngle && Vector3.SqrMagnitude(vector) < VisionDistance * VisionDistance)
			{
				_animator.SetTrigger("Alert");
				_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
				_lastAngryTime = Time.time;
			}
		}
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.CHAINED;
	}

	public override string GetEnemyName()
	{
		return "EnemyChained" + GetTierString();
	}

	public override void PlayerWasHit()
	{
		base.PlayerWasHit();
		_animator.SetTrigger("Attack");
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		if (CanDamageToDog(damager, hitType == Hit.PHYSIC))
		{
			base.TakesDamage(damager, hitType, damage);
			if (hitType == Hit.PHYSIC)
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
				SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
				smashEnemy.Smash(0.3f);
			}
		}
	}

	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyWalkerDeath");
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		Chain.DestroyRecursive();
		_animator.SetTrigger("Death");
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	private bool CanDamageToDog(ProxyPlayer damager, bool isPhysicHit)
	{
		return true;
	}

	protected void OnDrawGizmos()
	{
		if (!(VisionDistance > 0f))
		{
			return;
		}
		VisionAngle = Mathf.Min(VisionAngle, 360f);
		Vector3 vector = base.transform.position + Vector3.up * 0.5f;
		int num = ((!(VisionAngle <= 180f)) ? 12 : 6);
		float num2 = VisionAngle / (float)num;
		Vector3 to = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		for (int i = 0; i <= num; i++)
		{
			Quaternion quaternion = Quaternion.AngleAxis(VisionAngle * 0.5f - num2 * (float)i, Vector3.up);
			Vector3 vector3 = quaternion * base.transform.forward;
			Vector3 vector4 = vector + vector3 * VisionDistance;
			if (i == 0)
			{
				to = vector4;
				if (VisionAngle < 360f)
				{
					Gizmos.DrawLine(vector, vector4);
				}
			}
			else if (i == num)
			{
				if (VisionAngle < 360f)
				{
					Gizmos.DrawLine(vector, vector4);
					Gizmos.DrawLine(vector2, vector4);
				}
				else
				{
					Gizmos.DrawLine(vector2, to);
				}
			}
			else
			{
				Gizmos.DrawLine(vector2, vector4);
			}
			vector2 = vector4;
		}
	}
}
