using UnityEngine;

public class SplineCameraTrigger : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && Camera.main.GetComponent<SplineCamera>().enabled)
		{
			string text = base.transform.name;
			string[] array = text.Split('_');
			int index = int.Parse(array[1]);
			Camera.main.GetComponent<SplineCamera>().setIndex(index);
		}
	}
}
