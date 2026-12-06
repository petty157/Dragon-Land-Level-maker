using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class CoreoUnlockKeys : MonoBehaviour
{
	private enum PhaseCoreo
	{
		START_ROTATION = 0,
		SCALING_UP = 1,
		WAIT = 2,
		FLASH = 3,
		APPEAR = 4,
		END = 5
	}

	private const float kTimeRotation = 1f;

	private const float kTimeScale = 1.5f;

	private const float kTimeWait = 0.5f;

	private const float kTimeFlash = 0.5f;

	private const float kTimeAppear = 0f;

	private const float kMaxVelocityRotation = 5f;

	private const float kTimeVelocity = 360f;

	public GameObject key;

	public GameObject ContainerAppear;

	public UILabel textRecommended;

	public GameObject ContainerDisappear;

	public UIFlare flare;

	public Action CallbackEnd;

	private Vector3 _startScale = Vector3.zero;

	private float _time;

	private float _acceleration;

	private PhaseCoreo _phase;

	private void Start()
	{
		UIController.Instance.ShowTopBlockScreen();
		if (base.transform.childCount > 0 && (bool)base.transform.GetComponentInChildren<RotateYScript>())
		{
			UnityEngine.Object.Destroy(base.transform.GetComponentInChildren<RotateYScript>());
		}
		_startScale = key.transform.localScale;
	}

	private float GetAcceleration()
	{
		return Mathf.Min(_acceleration * _acceleration * _acceleration, 5f);
	}

	private float GetAccelerationScale()
	{
		float num = _time / 1.5f;
		return num * num * num;
	}

	private void UpdateStateRotation()
	{
		_time += Time.deltaTime;
		if (_time > 1f)
		{
			_phase = PhaseCoreo.SCALING_UP;
			_time = 0f;
			_startScale = key.transform.localScale;
		}
		_acceleration += Time.deltaTime;
		key.transform.Rotate(360f * GetAcceleration() * Time.deltaTime * Vector3.up);
	}

	private void UpdateStateScalingUp()
	{
		_time += Time.deltaTime;
		if (_time > 1.5f)
		{
			_phase = PhaseCoreo.WAIT;
			_time = 0f;
			key.transform.localScale = _startScale * 2f;
		}
		else
		{
			_acceleration += Time.deltaTime;
			key.transform.Rotate(360f * GetAcceleration() * Time.deltaTime * Vector3.up);
			key.transform.localScale = Vector3.Lerp(_startScale, _startScale * 2f, GetAccelerationScale());
		}
	}

	private void UpdateWait()
	{
		if (_time > 0.5f)
		{
			_phase = PhaseCoreo.FLASH;
			_time = 0f;
			key.gameObject.SetActive(false);
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PFX_NormalWellRaysExplode"), key.transform.position, Quaternion.identity) as GameObject;
			gameObject.transform.ChangeLayerAndChildrens(key.layer);
			ContainerDisappear.gameObject.SetActive(false);
			ContainerAppear.gameObject.SetActive(true);
			flare.Show(0.16f);
			MasterAudio.PlaySoundAndForget("EFGatchaPrize");
			TweenScale[] components = ContainerAppear.GetComponents<TweenScale>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].PlayForward();
			}
			if (CallbackEnd != null)
			{
				CallbackEnd();
			}
		}
		_time += Time.deltaTime;
		_acceleration += Time.deltaTime;
		key.transform.Rotate(360f * GetAcceleration() * Time.deltaTime * Vector3.up);
	}

	private void UpdateFlash()
	{
		_time += Time.deltaTime;
		if (_time > 0.5f)
		{
			_time = 0f;
			_phase = PhaseCoreo.APPEAR;
		}
	}

	private void UpdateAppear()
	{
		_phase = PhaseCoreo.END;
		UnityEngine.Object.Destroy(this);
		UIController.Instance.UnLockBackButton();
		UIController.Instance.HideTopBlockScreen();
	}

	private void UpdateState()
	{
		switch (_phase)
		{
		case PhaseCoreo.START_ROTATION:
			UpdateStateRotation();
			break;
		case PhaseCoreo.SCALING_UP:
			UpdateStateScalingUp();
			break;
		case PhaseCoreo.WAIT:
			UpdateWait();
			break;
		case PhaseCoreo.FLASH:
			UpdateFlash();
			break;
		case PhaseCoreo.APPEAR:
			UpdateAppear();
			break;
		}
	}

	private void Update()
	{
		UpdateState();
	}
}
