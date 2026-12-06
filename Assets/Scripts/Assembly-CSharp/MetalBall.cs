using System.Collections.Generic;
using UnityEngine;

public class MetalBall : MonoBehaviour
{
	private const float _horizontalSpeed = 15f;

	private const float kMaxDistanceVisiblity = 50f;

	private const float kMaxHeight = 2f;

	private const float kMaxAngle = 60f;

	private const float kAngleRotate = 35f;

	private const float kMinAngleToStartRotate = 5f;

	private const float kDistanceBySecond = 20f;

	public int AttackPower = 10;

	private ParticleSystem[] m_particleSystems;

	private SphereCollider ballcollider;

	private float _deltaTimeFireball;

	private float _maxTimeFireball = 3f;

	private bool _exploded;

	private GameObject _target;

	private void OnEnable()
	{
		m_particleSystems = GetComponentsInChildren<ParticleSystem>();
		GetComponent<Rigidbody>().freezeRotation = true;
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Boxes");
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			list.Add(array2[j]);
		}
		_target = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
		_deltaTimeFireball = 0f;
		ballcollider = GetComponent<SphereCollider>();
		if (ballcollider != null)
		{
			ballcollider.enabled = true;
		}
	}

	private void FixedUpdate()
	{
		_deltaTimeFireball += Time.deltaTime;
		if (_deltaTimeFireball < _maxTimeFireball && !_exploded)
		{
			Vector3 position = base.transform.position + base.transform.forward * 15f * Time.fixedDeltaTime;
			PrototypeHelper.RotationProjectile(_target, base.transform, 5f, 35f);
			PrototypeHelper.MovementProjectile(base.transform, position);
		}
		else if (_deltaTimeFireball != -1f)
		{
			_deltaTimeFireball = -1f;
			CustomDestroyTimed();
		}
	}

	private void LookingForTarget()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Boxes");
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			list.Add(array2[j]);
		}
		_target = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (PhysicsHelper.IsProjectileCollisioning(other))
		{
			Vector3 forward = other.transform.position - base.transform.position;
			RaycastHit hit;
			if (PhysicsHelper.IsProjectileImpacted(forward, base.transform, out hit))
			{
				if (other.tag == "Enemy")
				{
					GameObject gameObject = other.transform.gameObject;
					IEnemy component = gameObject.GetComponent<IEnemy>();
					if (component != null && component.GetEnemyType() != EnemyType.KICKING_BOMB)
					{
						component.TakesDamage(AttackPower);
						component.StunEnemy(2f);
						if (component.IsStackEnemy())
						{
							component.RemoveFromStackableFormation();
						}
						if (!component.InmuneToForces)
						{
							Vector3 vector = gameObject.transform.position - base.transform.position;
							vector.y = 0f;
							vector = vector.normalized * 10f;
							vector.y = 10f;
							BouncingEffect bouncingEffect = gameObject.gameObject.AddComponent<BouncingEffect>();
							bouncingEffect.Init(vector, -25f, 0.4f, 1f);
						}
						LookingForTarget();
					}
				}
				else if (other.tag == "Boxes")
				{
					other.GetComponentInChildren<Box>().OnHitPlayer(false);
					LookingForTarget();
				}
			}
		}
		BreakableBlock component2 = other.GetComponent<BreakableBlock>();
		if ((bool)component2)
		{
			component2.Break();
		}
		DestroyableObject component3 = other.GetComponent<DestroyableObject>();
		if ((bool)component3)
		{
			component3.OnHit(base.transform.gameObject);
		}
	}

	private void CustomDestroyTimed()
	{
		if (ballcollider != null)
		{
			ballcollider.enabled = false;
		}
		ParticleManager.Instance.StopParticles(m_particleSystems);
	}
}
