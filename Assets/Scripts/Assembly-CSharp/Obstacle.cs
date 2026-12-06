using UnityEngine;

public class Obstacle : MonoBehaviour
{
	public int AttackPower = 5;

	protected virtual void PlayerHit(DragonCollisionController player)
	{
	}

	protected virtual void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCollisionController component = other.GetComponent<DragonCollisionController>();
			if ((bool)component && component.HitByTrap(other.transform.position - base.transform.position, AttackPower, "Obstacle"))
			{
				PlayerHit(component);
			}
		}
		else if (other.CompareTag("Enemy") && (bool)other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}
}
