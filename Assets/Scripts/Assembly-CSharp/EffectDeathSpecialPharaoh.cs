using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EffectDeathSpecialPharaoh : MonoBehaviour
{
	private const float RotationSpeed = 1000f;

	private Vector3 _initialPosition;

	private float _duration;

	private Vector3 _direction;

	private float _deltaH;

	private float _deltaV;

	private float _timeCounter;

	public void SetEffectParams(float duration, Vector3 from, float deltaHorizontal, float deltaVertical)
	{
		_initialPosition = base.transform.position;
		_duration = duration;
		_direction = base.transform.position - from;
		_direction.y = 0f;
		_direction.Normalize();
		_deltaH = deltaHorizontal;
		_deltaV = deltaVertical;
		_timeCounter = 0f;
		GetComponent<Rigidbody>().freezeRotation = false;
	}

	private void FixedUpdate()
	{
		_timeCounter += Time.fixedDeltaTime;
		Vector3 initialPosition = _initialPosition;
		initialPosition.y += Mathf.Lerp(0f, _deltaV, Mathf.Sqrt(_timeCounter / _duration));
		initialPosition += Vector3.Lerp(Vector3.zero, _direction * _deltaH, Mathf.Sqrt(_timeCounter / _duration));
		GetComponent<Rigidbody>().MovePosition(initialPosition);
		Quaternion quaternion = Quaternion.Euler(1000f * Time.fixedDeltaTime, 0f, 0f);
		GetComponent<Rigidbody>().MoveRotation(GetComponent<Rigidbody>().rotation * quaternion);
	}
}
