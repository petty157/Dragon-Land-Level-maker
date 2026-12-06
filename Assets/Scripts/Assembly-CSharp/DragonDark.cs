using UnityEngine;

public class DragonDark : MonoBehaviour
{
	private const float kDarkCollisions = 5f;

	private const float kVelocityProjectile = 10f;

	private ParticleSystem[] _particleSystems;

	private float _timeCounter;

	private Transform _containerTriggers;

	private void OnEnable()
	{
		_particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		_containerTriggers = base.transform.Find("ContainerTriggers");
		if (_containerTriggers != null)
		{
			_containerTriggers.gameObject.SetActive(true);
		}
		_timeCounter = 0f;
	}

	private void Update()
	{
		base.transform.position += base.transform.forward * 10f * Time.deltaTime;
		_timeCounter += Time.deltaTime;
		if (_timeCounter > 5f)
		{
			StopParticles();
		}
	}

	private void StopParticles()
	{
		if (_containerTriggers != null)
		{
			_containerTriggers.gameObject.SetActive(false);
		}
		if (_particleSystems.Length > 0)
		{
			ParticleManager.Instance.StopParticles(_particleSystems);
		}
		Object.Destroy(base.gameObject);
	}
}
