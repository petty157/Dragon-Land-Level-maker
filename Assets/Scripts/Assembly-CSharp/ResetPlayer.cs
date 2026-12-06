using UnityEngine;

public class ResetPlayer : MonoBehaviour
{
	private const float kMaxTimeLookAt = 1f;

	private bool _lookAt;

	private ProxyPlayer _player;

	private float _deltaTimeToLookAt;

	private Vector3 _collisionPoint;

	private void Update()
	{
		if (_lookAt && _player != null)
		{
			_deltaTimeToLookAt += Time.deltaTime;
			if (_deltaTimeToLookAt > 1f)
			{
				_lookAt = false;
				_player = null;
				_deltaTimeToLookAt = 0f;
			}
			else if (_player == IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				Vector3 forward = _collisionPoint + Vector3.up * 2f - Camera.main.transform.position;
				Quaternion b = Quaternion.LookRotation(forward);
				Camera.main.transform.rotation = Quaternion.Lerp(Camera.main.transform.rotation, b, 0.1f);
			}
		}
	}

	public void ForceTriggerEnter()
	{
		OnTriggerEnter(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<Collider>());
	}

	private void OnTriggerEnter(Collider other)
	{
		if (((other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject) || other.CompareTag("PlayerBot")) && IGameController.IGCInstance.LevelStarted)
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.DistanceAcumGlideNoDying = 0f;
			component.GlideAcumNoDying = 0;
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			_collisionPoint = component.transform.position;
			_player = proxyPlayer;
			_lookAt = true;
			component.DragonMovementController.ResetSpecialAbilities();
			if (IGameController.IGCInstance.RestartController != null)
			{
				if (IGameController.IGCInstance.IsMicroLevel())
				{
					component.DragonCollisionController.InfiniteInmune(false);
				}
				UIController.Instance.ShowBlockScreen(false);
				IGameController.IGCInstance.RestartController.RestartPlayer(_player, true);
			}
			component.Dead();
		}
		else if (other.CompareTag("Enemy") && (bool)other.GetComponent<IEnemy>() && other.GetComponent<IEnemy>().CanAffectWater)
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	private void OnDrawGizmos()
	{
		if (_lookAt && _player != null && _deltaTimeToLookAt < 1f && _player == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			Gizmos.color = Color.black;
			Gizmos.DrawSphere(_collisionPoint + Vector3.up * 2f, 1f);
		}
	}
}
