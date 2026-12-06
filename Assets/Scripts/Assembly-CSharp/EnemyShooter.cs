using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyShooter : IEnemy
{
	private Animator _animator;

	public float VisionAngle = 135f;

	public float VisionDistance = 10f;

	public float VisionBlind = 15f;

	protected override void Start()
	{
		base.Start();
		_animator = GetComponentInChildren<Animator>();
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.SHOOTER;
	}

	protected override void Update()
	{
		base.Update();
		if (_dead)
		{
			return;
		}
		LookAtDirectionLerp(_behaviorController.GetFrameOrientation(), 0.075f);
		if (_player == null)
		{
			_player = IGameController.IGCInstance.PlayerControllerProxyRef;
		}
		if (_player == null)
		{
			return;
		}
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
		{
			if (Vector3.Angle(vector, base.transform.forward) < VisionAngle && Vector3.SqrMagnitude(vector) < VisionDistance * VisionDistance && IGameController.IGCInstance.LevelStarted)
			{
				_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
			}
		}
		else if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active && (!(Vector3.Angle(vector, base.transform.forward) < VisionAngle) || !(Vector3.SqrMagnitude(vector) < VisionBlind * VisionBlind) || !IGameController.IGCInstance.LevelStarted))
		{
			_animator.SetTrigger("Idle");
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == Hit.PHYSIC)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
		}
		SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
		smashEnemy.Smash(0.3f);
	}

	public override void TakesDamage(int damage)
	{
		base.TakesDamage(damage);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
		SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
		smashEnemy.Smash(0.3f);
	}

	protected override void Death()
	{
		base.Death();
		MasterAudio.PlaySoundAndForget("GPEnemyShooterDeath");
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		_animator.SetTrigger("Death");
		StartCoroutine(WaitAndRewardAndDestroy(1f));
	}

	public override string GetEnemyName()
	{
		return "EnemyShooter" + GetTierString();
	}

	protected void OnDrawGizmosSelected()
	{
	}

	private void DrawGizmoCone(float distance, Color color)
	{
		VisionAngle = Mathf.Min(VisionAngle, 360f);
		Vector3 vector = base.transform.position + Vector3.up * 0.5f;
		int num = ((!(VisionAngle <= 180f)) ? 12 : 6);
		float num2 = VisionAngle / (float)num;
		Vector3 to = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		Gizmos.color = color;
		for (int i = 0; i <= num; i++)
		{
			Quaternion quaternion = Quaternion.AngleAxis(VisionAngle * 0.5f - num2 * (float)i, Vector3.up);
			Vector3 vector3 = quaternion * base.transform.forward;
			Vector3 vector4 = vector + vector3 * distance;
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
