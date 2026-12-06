using UnityEngine;

public class SwitchButtonTrigger : MonoBehaviour
{
	private SwitchButton sB;

	private void Start()
	{
		sB = GetComponentInParent<SwitchButton>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			sB.OnTriggerEnterButton(other);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			sB.OnTriggerExitButton(other);
		}
	}
}
