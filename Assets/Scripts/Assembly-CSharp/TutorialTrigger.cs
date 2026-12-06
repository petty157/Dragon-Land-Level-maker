using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			TutorialController.instance.OnTriggerEvent();
			Object.Destroy(base.gameObject);
		}
	}
}
