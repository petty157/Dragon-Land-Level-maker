using UnityEngine;

public class RotateTo : MonoBehaviour
{
	private Vector3 DefaultRotation;

	public float Duration;

	public Vector3 DestRotation;

	private float _timeCounter;

	private void Start()
	{
		DefaultRotation = base.transform.rotation.eulerAngles;
	}

	private void Update()
	{
		_timeCounter += Time.deltaTime;
		float num = _timeCounter / Duration;
		base.transform.rotation = Quaternion.Euler(Vector3.Lerp(DefaultRotation, DestRotation, num));
		if (num > 1f)
		{
			Object.Destroy(this);
		}
	}
}
