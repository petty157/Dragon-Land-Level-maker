using UnityEngine;

public class DestroyParent : MonoBehaviour
{
	public GameObject parentGameObject;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			if (parentGameObject != null)
			{
				Object.Destroy(parentGameObject);
			}
			else
			{
				Object.Destroy(base.gameObject.transform.parent.gameObject);
			}
		}
	}
}
