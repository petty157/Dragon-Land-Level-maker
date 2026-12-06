using UnityEngine;

public class RotateCollectable : MonoBehaviour
{
	public float AngularSpeed;

	private void Update()
	{
		base.transform.Rotate(new Vector3(0f, Time.fixedDeltaTime * AngularSpeed, 0f));
	}
}
