using UnityEngine;

public class LookAtDirection : MonoBehaviour
{
	public Transform AroundPoint;

	public Vector3 LookAtPosition;

	private void Update()
	{
		if (AroundPoint != null)
		{
			Vector3 target = LookAtPosition - AroundPoint.position;
			float maxRadiansDelta = 20f * Time.deltaTime;
			base.transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(base.transform.forward, target, maxRadiansDelta, 0f));
		}
	}
}
