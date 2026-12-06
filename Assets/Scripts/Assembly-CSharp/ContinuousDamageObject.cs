using UnityEngine;

public class ContinuousDamageObject : DamageObject
{
	public float TimeBetweenHits = 1f;

	public string DamageParticlePrefabName;

	private bool _canHit = true;

	private float _timeCounter;

	private GameObject _particles;

	private void Update()
	{
		if (!_canHit)
		{
			_timeCounter += Time.deltaTime;
			if (_timeCounter > TimeBetweenHits)
			{
				_canHit = true;
				_timeCounter = 0f;
			}
		}
	}

	public override void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (_canHit)
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, AttackPower, Type.ToString(), true, string.Empty);
				other.GetComponent<LifePlayer>().ActiveAlphaDamage(0.3f);
				_canHit = false;
			}
		}
		else if (other.CompareTag("Enemy") && (bool)other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			_particles = Object.Instantiate(ResourcesEx.Load(DamageParticlePrefabName), other.transform.position + Vector3.up * 0.5f, Quaternion.identity) as GameObject;
			_particles.transform.parent = other.transform;
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Object.Destroy(_particles);
		}
	}
}
