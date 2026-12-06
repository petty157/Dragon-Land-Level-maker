using UnityEngine;

public class AdjustPlayerToZ : MonoBehaviour
{
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && other.transform.position.z != base.transform.position.z)
		{
			Vector3 position = other.transform.position;
			position.z = base.transform.position.z;
			other.transform.position = position;
		}
	}
}
