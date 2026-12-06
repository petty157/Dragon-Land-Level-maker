using UnityEngine;

public class RotateAround : MonoBehaviour
{
	public Transform AroundPoint;

	private float speed = 20f;

	private void Update()
	{
		if (AroundPoint != null)
		{
			base.transform.RotateAround(AroundPoint.position, Vector3.up, speed * Time.deltaTime);
		}
	}
}
