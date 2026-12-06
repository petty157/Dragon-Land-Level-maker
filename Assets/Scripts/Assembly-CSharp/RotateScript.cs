using UnityEngine;

public class RotateScript : MonoBehaviour
{
	public float DegreesPerSecond = 360f;

	private void FixedUpdate()
	{
		base.transform.Rotate(new Vector3(0f, DegreesPerSecond * Time.fixedDeltaTime, 0f));
	}
}
