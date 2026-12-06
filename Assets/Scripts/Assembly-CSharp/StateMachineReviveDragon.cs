using System;
using UnityEngine;

public class StateMachineReviveDragon : MonoBehaviour
{
	private enum StateRestart
	{
		PREPARATION = 0,
		WAIT_BEFORE_RESPAWN = 1,
		WAIT_POSITION = 2,
		END = 3
	}

	private float _timePreparation = 0.3f;

	private float _timeBeforeRespawn = 0.3f;

	private float _timeBeforePosition = 0.3f;

	private float _timeBeforeEndAnimation = 0.3f;

	private float _deltaTime;

	private Action _callbackPreparation;

	private Action _callbackRespawn;

	private Action _callbackReposition;

	private Action _callbackEnd;

	private bool _end;

	private StateRestart _phaseRestart;

	public void SetCallbackPreparation(float time, Action callback)
	{
		_callbackPreparation = callback;
		_timePreparation = time;
	}

	public void SetCallbackRespawn(float time, Action callback)
	{
		_callbackRespawn = callback;
		_timeBeforeRespawn = time;
	}

	public void SetCallbackPosition(float time, Action callback)
	{
		_callbackReposition = callback;
		_timeBeforePosition = time;
	}

	public void SetCallbackEnd(float time, Action callback)
	{
		_callbackEnd = callback;
		_timeBeforeEndAnimation = time;
	}

	private void Update()
	{
		if (!_end)
		{
			UpdateStates();
		}
	}

	private void UpdateStates()
	{
		switch (_phaseRestart)
		{
		case StateRestart.PREPARATION:
			UpdatePreparation();
			break;
		case StateRestart.WAIT_BEFORE_RESPAWN:
			UpdateWaitRespawn();
			break;
		case StateRestart.WAIT_POSITION:
			UpdateWaitPosition();
			break;
		case StateRestart.END:
			UpdateWaitEnd();
			break;
		}
	}

	private void UpdatePreparation()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timePreparation)
		{
			_deltaTime = 0f;
			_phaseRestart = StateRestart.WAIT_BEFORE_RESPAWN;
			if (_callbackPreparation != null)
			{
				_callbackPreparation();
			}
		}
	}

	private void UpdateWaitRespawn()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeBeforeRespawn)
		{
			_deltaTime = 0f;
			_phaseRestart = StateRestart.WAIT_POSITION;
			if (_callbackRespawn != null)
			{
				_callbackRespawn();
			}
		}
	}

	private void UpdateWaitPosition()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeBeforePosition)
		{
			_deltaTime = 0f;
			_phaseRestart = StateRestart.END;
			if (_callbackReposition != null)
			{
				_callbackReposition();
			}
		}
	}

	private void UpdateWaitEnd()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeBeforeEndAnimation)
		{
			_deltaTime = 0f;
			_end = true;
			if (_callbackEnd != null)
			{
				_callbackEnd();
			}
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnDisable()
	{
		_end = true;
		UnityEngine.Object.Destroy(this);
	}
}
