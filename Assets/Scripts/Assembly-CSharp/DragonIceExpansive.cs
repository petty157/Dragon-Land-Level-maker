using UnityEngine;

public class DragonIceExpansive : MonoBehaviour
{
	private ParticleSystem[] _particleSystems;

	public float TimeFreeze = 3f;

	public float DistanceToDeath = 5f;

	public float TimeDisappearParticle = 2f;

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
		if (_timeCounter > TimeDisappearParticle && !_isEnd)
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
