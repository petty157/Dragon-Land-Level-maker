using UnityEngine;

public class BasicCinematic : MonoBehaviour
{
	public float Elasticity = 0.02f;

	public Vector3 position;

	public Transform orientation;

	private Vector3 _currentOrientation;

	private void Start()
	{
		_currentOrientation = base.transform.position + base.transform.forward * 5f;
	}

	private void FixedUpdate()
	{
		Vector3 vector = Vector3.Lerp(base.transform.position, position, Elasticity);
		Vector3 vector2 = Vector3.Lerp(_currentOrientation, orientation.position, Elasticity);
		base.transform.position = vector;
		base.transform.LookAt(vector2);
		_currentOrientation = vector2;
	}
}
