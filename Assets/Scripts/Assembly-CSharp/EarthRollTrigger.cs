using UnityEngine;

public class EarthRollTrigger : MonoBehaviour
{
	[HideInInspector]
	public SpecialPropertiesDragonEarth SPDE;

	private DragonCharacterController _dragon;

	private void Start()
	{
		_dragon = GetComponentInParent<DragonCharacterController>();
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
		DestroyableObject component2 = other.GetComponent<DestroyableObject>();
		if ((bool)component2)
		{
			component2.OnHit(base.transform.gameObject);
		}
		if (other.GetComponent<EnemyCollision>() != null)
		{
			IEnemy component3 = other.transform.parent.GetComponent<IEnemy>();
			if ((bool)component3)
			{
				SPDE.EnemyHitSpecialAttack(component3);
			}
		}
		BreakableBlock component4 = other.GetComponent<BreakableBlock>();
		if ((bool)component4)
		{
			component4.Break();
		}
	}
}
