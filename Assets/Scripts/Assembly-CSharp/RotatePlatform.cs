using UnityEngine;

public class RotatePlatform : MonoBehaviour
{
	public float delay = 1f;

	public float timeRotation = 2f;

	public float inverseDirection = 1f;

	private float _deltaTimeDelay;

	private float _deltaTime = -1f;

	private float endRotation;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = base.transform;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = null;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && !other.transform.parent)
		{
			other.transform.parent = base.transform;
		}
	}

	private void FixedUpdate()
	{
		if (_deltaTimeDelay < delay && _deltaTime == -1f)
		{
			_deltaTimeDelay += Time.deltaTime;
		}
		else if (_deltaTimeDelay >= delay && _deltaTime == -1f)
		{
			_deltaTime = 0f;
		}
		else
		{
			if (!(_deltaTime >= 0f))
			{
				return;
			}
			if (_deltaTime >= timeRotation)
			{
				_deltaTime = -1f;
				_deltaTimeDelay = 0f;
				endRotation = 0f;
				return;
			}
			_deltaTime += Time.deltaTime;
			float num = Time.deltaTime * 90f * (1f / timeRotation);
			endRotation += num;
			if (endRotation > 90f)
			{
				num = endRotation - 90f;
			}
			base.transform.Rotate(Vector3.forward * num * inverseDirection);
		}
	}
}
