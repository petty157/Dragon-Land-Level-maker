using UnityEngine;

public class PlayerTriggerZone : MonoBehaviour
{
	private bool _isPLayerInside;

	public bool IsPlayerInside
	{
		get
		{
			return _isPLayerInside;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && other.GetComponent<DragonCharacterController>() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			_isPLayerInside = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && other.GetComponent<DragonCharacterController>() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			_isPLayerInside = false;
		}
	}
}
