using UnityEngine;

public class DamageObject : UnsafeMapElement
{
	public enum ObstacleType
	{
		NONE = 0,
		SPIKES = 1,
		CANNON_BALL = 2,
		SHMASH_LOG = 3,
		FIRE_RING = 4,
		SPIKE_BALL = 5,
		SPIKE_STICK = 6,
		TENTACLE = 7,
		CROSS_FIRE = 8,
		CONTINUOUS_DAMAGE = 9
	}

	public ObstacleType Type;
	public int AttackPower = 5;

	public virtual void Start()
	{
		if (GameData.Instance != null && UserState.Instance != null)
		{
			GameplayElementsValues.TrapValues trapValues = GameData.Instance.GetTrapValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, Type.ToString(), base.gameObject.name);
			if (trapValues != null)
			{
				AttackPower = trapValues.Damage;
			}
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other == null) return;
		if (other.CompareTag("Player"))
		{
			DragonCharacterController dcc = other.GetComponent<DragonCharacterController>();
			if (dcc != null && dcc.GetCollisionController() != null)
			{
				dcc.GetCollisionController().HitByTrap(other.transform.position - base.transform.position, AttackPower, Type.ToString());
			}
		}
		else if (other.CompareTag("Enemy"))
		{
			IEnemy enemy = other.GetComponent<IEnemy>();
			if (enemy != null)
			{
				enemy.InstantDeath();
			}
		}
	}

	public override bool IsSafe()
	{
		return false;
	}
}
