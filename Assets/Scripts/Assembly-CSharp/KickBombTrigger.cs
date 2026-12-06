using UnityEngine;

public class KickBombTrigger : MonoBehaviour
{
	public KickingBombParameters KickBombParameters;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			KickBombParameters.SetPlayerIsInside(true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			KickBombParameters.SetPlayerIsInside(false);
		}
	}
}
