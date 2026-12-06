using UnityEngine;

public class GenericRotate : MonoBehaviour
{
	public Vector3 DegreesPerSecond = Vector3.up;

	private void Update()
	{
		base.transform.Rotate(DegreesPerSecond * Time.deltaTime);
	}
}
