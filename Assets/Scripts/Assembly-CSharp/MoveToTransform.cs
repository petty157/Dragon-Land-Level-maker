using UnityEngine;

public class MoveToTransform : MonoBehaviour
{
	public Transform destination;

	private void Update()
	{
		if (destination != null)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, destination.position, 4f * Time.deltaTime);
		}
	}
}
