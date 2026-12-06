using UnityEngine;

public class DragonClaw : MonoBehaviour
{
	private const float kHitTime = 0.2f;

	private float _timeAlive;

	public int ClawDamage = 10;

	public int StunTime = 1;

	private DragonCharacterController _dragon;

	private void FixedUpdate()
	{
		_timeAlive += Time.fixedDeltaTime;
		if (_timeAlive > 0.2f)
		{
			Object.Destroy(GetComponent<Collider>());
		}
	}

	public void SetDragon(DragonCharacterController dragon)
	{
		_dragon = dragon;
	}

	private void OnTriggerEnter(Collider other)
	{
		IEnemy component = other.GetComponent<IEnemy>();
		if ((bool)component && !component.IsDead())
		{
			component.TakesDamage(ClawDamage);
			component.StunEnemy(StunTime);
			if (component.IsStackEnemy())
			{
				component.RemoveFromStackableFormation();
			}
			if (!component.InmuneToForces)
			{
				Vector3 direction = component.transform.position - _dragon.transform.position;
				direction.y = 0f;
				direction.Normalize();
				direction *= 7f;
				direction.y = 5f;
				BouncingEffect bouncingEffect = component.gameObject.AddComponent<BouncingEffect>();
				bouncingEffect.Init(direction, -20f, 0.4f, 3f);
			}
		}
		Box component2 = other.GetComponent<Box>();
		if ((bool)component2)
		{
			component2.OnHitInBox();
		}
		EnemyCollision component3 = other.GetComponent<EnemyCollision>();
		if ((bool)component3 && component3.CanHit)
		{
			component = component3.transform.parent.GetComponent<IEnemy>();
			if ((bool)component && !component.IsDead())
			{
				component.TakesDamage(ClawDamage);
				component.StunEnemy(StunTime);
				if (component.IsStackEnemy())
				{
					component.RemoveFromStackableFormation();
				}
				if (!component.InmuneToForces)
				{
					Vector3 direction2 = component.transform.position - _dragon.transform.position;
					direction2.y = 0f;
					direction2.Normalize();
					direction2 *= 7f;
					direction2.y = 5f;
					BouncingEffect bouncingEffect2 = component.gameObject.AddComponent<BouncingEffect>();
					bouncingEffect2.Init(direction2, -20f, 0.4f, 3f);
				}
			}
		}
		BreakableBlock component4 = other.GetComponent<BreakableBlock>();
		if ((bool)component4)
		{
			component4.Break();
		}
		if (_dragon != null)
		{
			Egg component5 = other.GetComponent<Egg>();
			if ((bool)component5)
			{
				component5.OnHit(_dragon.gameObject);
			}
		}
	}
}
