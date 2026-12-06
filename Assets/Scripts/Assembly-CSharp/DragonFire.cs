using UnityEngine;

public class DragonFire : MonoBehaviour
{
	private const float kFireCollisions = 2.35f;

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
		if (_timeCounter > 2.35f && !_isEnd)
		{
			if (_containerTriggers != null)
			{
				_containerTriggers.gameObject.SetActive(false);
			}
			DragonCharacterController dragonCharacterController = null;
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
			{
				dragonCharacterController = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			}
			GameObject gameObject = Object.Instantiate(ResourcesEx.Load("smoke_fire")) as GameObject;
			if (dragonCharacterController != null)
			{
				gameObject.transform.parent = dragonCharacterController.transform.GetChildRecursive("Fire");
			}
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			Object.Destroy(gameObject, 2f);
			if (_particleSystems.Length > 0)
			{
				ParticleManager.Instance.StopParticles(_particleSystems);
			}
			_isEnd = true;
		}
	}
}
