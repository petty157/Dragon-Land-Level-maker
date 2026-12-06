using System;
using UnityEngine;

public class DragonAnimationDeadCameraScroll : MonoBehaviour
{
	private float _delta;

	public Vector3 endPoint;

	public float MaxTimeAnimation;

	public bool InstantDestroy;

	private Vector3 _startPoint = Vector3.zero;

	private void Start()
	{
		_startPoint = base.transform.position;
	}

	private void Update()
	{
		_delta += Time.deltaTime;
		if (_delta < MaxTimeAnimation * 0.75f && !InstantDestroy)
		{
			base.transform.position = Vector3.Lerp(_startPoint, endPoint, _delta / MaxTimeAnimation) + Mathf.Sin((float)Math.PI * _delta / MaxTimeAnimation) * Vector3.up * 4f;
			base.transform.Rotate(base.transform.right * 1440f * Time.deltaTime);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(this);
		}
	}
}
