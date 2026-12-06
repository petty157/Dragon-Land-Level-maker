using UnityEngine;

public class TutorialForwardDragon : MonoBehaviour
{
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && !IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().IsGrounded)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.forward = base.transform.forward;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
