using UnityEngine;

public class SafeZone : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
			RaycastHit hitInfo;
			if (Physics.Raycast(other.transform.position, -Vector3.up, out hitInfo, 10f, defaultCollisionLayer))
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(hitInfo.point + Vector3.up * 0.1f);
			}
			else
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(other.transform.position);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
			RaycastHit hitInfo;
			if (Physics.Raycast(other.transform.position, -Vector3.up, out hitInfo, 10f, defaultCollisionLayer))
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(hitInfo.point + Vector3.up * 0.1f);
			}
			else
			{
				other.GetComponent<DragonCharacterController>().SetSafeZone(other.transform.position);
			}
		}
	}
}
