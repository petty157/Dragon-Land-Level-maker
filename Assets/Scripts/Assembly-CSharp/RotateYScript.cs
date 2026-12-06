using UnityEngine;

public class RotateYScript : MonoBehaviour
{
	public float AnglesPerSecond = 180f;

	public bool ScaleActive = true;

	private Vector3 startScale;

	private Vector3 currentRotation;

	private void Start()
	{
		startScale = base.transform.localScale;
		currentRotation = base.transform.rotation.eulerAngles;
	}

	private void FixedUpdate()
	{
		if (ScaleActive)
		{
			base.transform.localScale = startScale;
		}
		currentRotation.y = base.transform.rotation.eulerAngles.y;
		base.transform.rotation = Quaternion.Euler(currentRotation);
		Vector3 zero = Vector3.zero;
		zero.y = AnglesPerSecond;
		base.transform.Rotate(zero * Time.fixedDeltaTime);
	}
}
