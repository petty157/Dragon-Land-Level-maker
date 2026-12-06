using UnityEngine;

public class SharedInterPolationCamera : MonoBehaviour
{
	private float _lerpAcceleration;

	private bool _accelerationCamera;

	public bool MaxAcceleration
	{
		get
		{
			return _accelerationCamera;
		}
		set
		{
			_accelerationCamera = value;
			if (!_accelerationCamera)
			{
				LerpAcceleration = 0f;
			}
		}
	}

	public float LerpAcceleration
	{
		get
		{
			return _lerpAcceleration;
		}
		set
		{
			_lerpAcceleration = value;
		}
	}
}
