using UnityEngine;

public class Teleport : MonoBehaviour
{
	public GameObject TeleportTo;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			other.transform.position = TeleportTo.transform.position;
			other.transform.rotation = TeleportTo.transform.rotation;
		}
	}
}
