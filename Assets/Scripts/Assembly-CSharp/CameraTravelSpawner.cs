using System;
using UnityEngine;

public class CameraTravelSpawner : MonoBehaviour
{
	private enum PhaseCam
	{
		MOVE = 0,
		WAIT = 1,
		RETURN = 2,
		FINISH = 3
	}

	public Vector3 StartPoint = Vector3.zero;

	public Quaternion StartRotation = Quaternion.identity;

	public Vector3 EndPoint;

	public Quaternion EndRotation;

	public float TimeMovement = 1f;

	public float TimeWaiting = 1f;

	public bool CanApplyShake = true;

	public Action OnWaitCallback;

	public Action OnEndCallback;

	private float _deltaTime;

	private PhaseCam _phase;

	private bool _waitCallbackCalled;

	private void Start()
	{
		EnableMainCamera(false);
		StartPoint = base.transform.position;
		StartRotation = base.transform.rotation;
	}

	private void EnableMainCamera(bool enabled)
	{
		if ((bool)CameraController.Instance)
		{
			CameraController.Instance.EnableCameraController(enabled);
		}
		else
		{
			Camera.main.GetComponent<CameraOrientativeTrigger>().enabled = enabled;
		}
	}

	private void Update()
	{
		_deltaTime += Time.deltaTime;
		switch (_phase)
		{
		case PhaseCam.MOVE:
		case PhaseCam.RETURN:
			CheckMovement(_phase == PhaseCam.RETURN);
			break;
		case PhaseCam.WAIT:
			base.transform.position = EndPoint;
			base.transform.rotation = EndRotation;
			if (OnWaitCallback != null && !_waitCallbackCalled)
			{
				_waitCallbackCalled = true;
				OnWaitCallback();
			}
			break;
		}
		if (_deltaTime >= TimeMovement && _phase != PhaseCam.WAIT)
		{
			iTween.Stop(base.gameObject);
			_deltaTime = 0f;
			_phase = ((_phase == PhaseCam.MOVE) ? PhaseCam.WAIT : PhaseCam.FINISH);
			if (_phase == PhaseCam.WAIT && CanApplyShake)
			{
				iTween.ShakePosition(base.gameObject, iTween.Hash("amount", Vector3.one * 0.05f, "time", (TimeMovement + TimeWaiting) * 0.9f));
			}
		}
		else if (_deltaTime >= TimeWaiting && _phase == PhaseCam.WAIT)
		{
			iTween.Stop(base.gameObject);
			Vector3 outPosition = Vector3.zero;
			Quaternion rotation = Quaternion.identity;
			if (!GameController.instance.Is2DLevel)
			{
				ForceEndPosition(ref outPosition, ref rotation);
				StartPoint = outPosition;
				StartRotation = rotation;
			}
			_deltaTime = 0f;
			_phase = PhaseCam.RETURN;
		}
		if (_phase == PhaseCam.FINISH)
		{
			if (OnEndCallback != null)
			{
				OnEndCallback();
			}
			EnableMainCamera(true);
			Camera.main.transform.position = StartPoint;
			Camera.main.transform.rotation = StartRotation;
			UnityEngine.Object.Destroy(this);
		}
	}

	private void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
		if ((bool)CameraController.Instance)
		{
			CameraController.Instance.ForceEndPosition(ref outPosition, ref rotation);
		}
		else
		{
			Camera.main.GetComponent<CameraOrientativeTrigger>().ForceEndPosition(ref outPosition, ref rotation);
		}
	}

	private void CheckMovement(bool isReturn)
	{
		float t = ((!isReturn) ? (_deltaTime / TimeMovement) : (1f - _deltaTime / TimeMovement));
		base.transform.position = Vector3.Lerp(StartPoint, EndPoint, t);
		base.transform.rotation = Quaternion.Lerp(StartRotation, EndRotation, t);
	}
}
