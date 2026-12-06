using System.Collections.Generic;
using UnityEngine;

public class TriggerActivationGamePlayElements : MonoBehaviour
{
	private List<ActivationBaseItem> activation = new List<ActivationBaseItem>();

	private void EnableItems(bool enabled)
	{
		for (int i = 0; i < activation.Count; i++)
		{
			if (activation[i] != null)
			{
				if (enabled)
				{
					activation[i].ActivateItem();
				}
				else
				{
					activation[i].DeactivateItem();
				}
			}
		}
	}

	public void AddActivateItem(ActivationBaseItem item)
	{
		activation.Add(item);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			EnableItems(true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			EnableItems(false);
		}
	}
}
