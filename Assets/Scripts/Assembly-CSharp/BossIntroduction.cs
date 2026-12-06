using System;
using UnityEngine;

public class BossIntroduction : MonoBehaviour
{
	public float kTime = 1f;

	public float TimeShakeAppear = 0.5f;

	public LoadIntroduction _lI;

	public GameObject dummyEndPoint;

	public GameObject leftHand;

	public GameObject rightHand;

	public float MaxHeight = 5f;

	private float _delta;

	private Vector3 _startPoint = Vector3.zero;

	private bool _activate;

	private void Start()
	{
		_startPoint = base.transform.position;
		base.transform.position = _startPoint + dummyEndPoint.transform.position.y * Vector3.up;
	}

	private void Update()
	{
		if (_activate)
		{
			if (_delta > kTime)
			{
				_activate = false;
				iTween.ShakePosition(Camera.main.gameObject, Vector3.one * 0.2f, TimeShakeAppear);
				_lI.ExecuteCallback();
			}
			else
			{
				_delta += Time.deltaTime;
				float num = _delta / kTime;
				Vector3 position = Vector3.Lerp(_startPoint, dummyEndPoint.transform.position, Mathf.Sin(num * (float)Math.PI * 0.5f));
				position += Mathf.Sin((float)Math.PI * (_delta / (kTime * 2f) + 0.5f)) * Vector3.up * MaxHeight;
				base.transform.position = position;
			}
		}
	}

	public void ActivateKinematic()
	{
		_activate = true;
	}

	public void ThrowCages()
	{
		GetComponentInChildren<Animator>().SetTrigger("ATTACK");
	}

	public void ChangeTransition()
	{
		GetComponentInChildren<Animator>().SetTrigger("ATTACK02");
	}

	private void OnDrawGizmos()
	{
		if (!(dummyEndPoint == null))
		{
			float num = 0f;
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.position;
			while (num < kTime)
			{
				num += Time.fixedDeltaTime;
				position = vector;
				float num2 = num / kTime;
				vector = Vector3.Lerp(base.transform.position, dummyEndPoint.transform.position, Mathf.Sin(num2 * (float)Math.PI * 0.5f));
				vector += Mathf.Sin((float)Math.PI * (num / (kTime * 2f) + 0.5f)) * Vector3.up * MaxHeight;
				Gizmos.DrawLine(vector, position);
			}
		}
	}
}
