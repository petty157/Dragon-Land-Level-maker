using System;
using UnityEngine;

public class MovementEndIntro : MonoBehaviour
{
	public LoadIntroduction _lI;

	public float MaxTime = 2f;

	public float MaxHeight = 10f;

	public GameObject DummyEndPosition;

	[HideInInspector]
	public bool CanStart;

	private Vector3 _startPoint = Vector3.zero;

	private float _delta;

	private void Start()
	{
		_startPoint = base.transform.position;
	}

	private void Update()
	{
		if (CanStart)
		{
			UpdateMovement();
		}
	}

	private void UpdateMovement()
	{
		if (_delta > MaxTime)
		{
			CanStart = false;
			_lI.ExecuteCallback();
			UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position, Quaternion.identity);
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			_delta += Time.deltaTime;
			float num = _delta / MaxTime;
			Vector3 position = Vector3.Lerp(_startPoint, DummyEndPosition.transform.position, 1f - Mathf.Cos(num * (float)Math.PI * 0.5f));
			position += Mathf.Sin((float)Math.PI * (_delta / (MaxTime * 2f))) * Vector3.up * MaxHeight;
			base.transform.position = position;
		}
	}

	private void OnDrawGizmos()
	{
		if (!(DummyEndPosition == null))
		{
			float num = 0f;
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.position;
			while (num < MaxTime)
			{
				num += Time.fixedDeltaTime;
				position = vector;
				float num2 = num / MaxTime;
				vector = Vector3.Lerp(base.transform.position, DummyEndPosition.transform.position, 1f - Mathf.Cos(num2 * (float)Math.PI * 0.5f));
				vector += Mathf.Sin((float)Math.PI * (num / (MaxTime * 2f))) * Vector3.up * MaxHeight;
				Gizmos.DrawLine(vector, position);
			}
		}
	}
}
