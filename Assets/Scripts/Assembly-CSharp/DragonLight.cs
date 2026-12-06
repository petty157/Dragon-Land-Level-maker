using UnityEngine;

public class DragonLight : MonoBehaviour
{
	private const float kFireCollisions = 0.8f;

	private const float kFireTime = 1.5f;

	private ParticleSystem[] _particleSystems;

	private float _timeCounter;

	private bool _isEnd;

	private Transform _containerTriggers;

	private void OnEnable()
	{
		_particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		_containerTriggers = base.transform.Find("ContainerTriggers");
		if (_containerTriggers != null)
		{
			_containerTriggers.gameObject.SetActive(true);
		}
		_isEnd = false;
		_timeCounter = 0f;
	}

	private void Update()
	{
		if (_isEnd)
		{
			return;
		}
		_timeCounter += Time.deltaTime;
		if (_timeCounter > 0.8f && !_isEnd)
		{
			if (_containerTriggers != null)
			{
				_containerTriggers.gameObject.SetActive(false);
			}
			if (_particleSystems.Length > 0)
			{
				ParticleManager.Instance.StopParticles(_particleSystems);
			}
			_isEnd = true;
		}
	}
}
