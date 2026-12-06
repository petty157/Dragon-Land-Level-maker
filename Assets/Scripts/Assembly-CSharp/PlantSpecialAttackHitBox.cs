using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class PlantSpecialAttackHitBox : MonoBehaviour
{
	public int AttackPower = 10;

	public SphereCollider Collider;

	private float _endSize;

	private float _duration;

	private float _counter;

	private bool _active;

	private List<IEnemy> _enemiesHit = new List<IEnemy>();

	private void OnEnable()
	{
		_enemiesHit.Clear();
	}

	private void FixedUpdate()
	{
		if (_active)
		{
			_counter += Time.fixedDeltaTime;
			if (_counter >= _duration)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	public void SetProperties(float duration, float growTime, float startSize, float endSize)
	{
		_endSize = endSize;
		_duration = duration;
		_counter = 0f;
		_active = true;
		Collider.radius = _endSize;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponent<EnemyCollision>() != null)
		{
			IEnemy component = other.transform.parent.GetComponent<IEnemy>();
			if (component != null && !_enemiesHit.Contains(component) && component.GetEnemyType() != EnemyType.KICKING_BOMB)
			{
				component.TakesDamage(AttackPower);
				component.StunEnemy(2f);
				if (component.IsStackEnemy())
				{
					component.RemoveFromStackableFormation();
				}
				if (!component.InmuneToForces)
				{
					Vector3 vector = component.transform.position - base.transform.position;
					vector.y = 0f;
					vector = vector.normalized * 10f;
					vector.y = 10f;
					BouncingEffect bouncingEffect = component.gameObject.AddComponent<BouncingEffect>();
					bouncingEffect.Init(vector, -25f, 0.4f, 1f);
				}
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
				_enemiesHit.Add(component);
			}
		}
		Box componentInChildren = other.GetComponentInChildren<Box>();
		if ((bool)componentInChildren)
		{
			componentInChildren.InstantlyDestroy();
		}
		DestroyableObject component2 = other.GetComponent<DestroyableObject>();
		if ((bool)component2)
		{
			component2.OnHit(base.transform.gameObject);
		}
	}

	private void OnDrawGizmos()
	{
		Color green = Color.green;
		green.a = 0.5f;
		Gizmos.color = green;
		Gizmos.DrawSphere(base.transform.position, Collider.radius);
	}
}
