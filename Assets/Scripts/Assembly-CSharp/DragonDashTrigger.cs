using UnityEngine;

public class DragonDashTrigger : MonoBehaviour
{
	public DragonMovementControllerDash DMCdash;

	private DragonCharacterController _dragon;

	private void Start()
	{
		_dragon = base.transform.parent.GetComponent<DragonCharacterController>();
	}

	private void OnTriggerEnter(Collider other)
	{
		Box componentInChildren = other.GetComponentInChildren<Box>();
		if ((bool)componentInChildren)
		{
			componentInChildren.InstantlyDestroy();
		}
		Egg component = other.GetComponent<Egg>();
		if ((bool)_dragon && (bool)component)
		{
			component.OnHit(_dragon.gameObject);
		}
		EggPenguin componentInParent = other.GetComponentInParent<EggPenguin>();
		if ((bool)componentInParent)
		{
			componentInParent.OnHit(_dragon.gameObject);
		}
		if (other.GetComponent<EnemyCollision>() != null)
		{
			IEnemy component2 = other.transform.parent.GetComponent<IEnemy>();
			if ((bool)component2)
			{
				DMCdash.DashingHitEnemyLogic(component2);
			}
		}
		BreakableBlock component3 = other.GetComponent<BreakableBlock>();
		if ((bool)component3)
		{
			component3.Break();
		}
	}
}
