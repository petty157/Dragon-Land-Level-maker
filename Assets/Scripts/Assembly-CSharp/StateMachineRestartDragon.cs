using System;
using System.Collections.Generic;
using UnityEngine;

public class StateMachineRestartDragon : MonoBehaviour
{
	private class TimeCallback
	{
		public float Delay { get; private set; }

		public Action Callback { get; private set; }

		public TimeCallback(float delay, Action callback)
		{
			Delay = delay;
			Callback = callback;
		}
	}

	private List<TimeCallback> _callbacks = new List<TimeCallback>();

	private float _deltaTime;

	private int _indexCallback;

	private bool _end;

	public void AddCallback(float time, Action callback)
	{
		_callbacks.Add(new TimeCallback(time, callback));
	}

	private void Update()
	{
		if (!_end && _indexCallback != _callbacks.Count)
		{
			UpdateStates();
		}
	}

	private void UpdateStates()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _callbacks[_indexCallback].Delay)
		{
			if (_callbacks[_indexCallback].Callback != null)
			{
				_callbacks[_indexCallback].Callback();
			}
			_deltaTime = 0f;
			_indexCallback++;
			if (_indexCallback == _callbacks.Count)
			{
				_end = true;
				UnityEngine.Object.Destroy(this);
			}
		}
	}

	private void OnDisable()
	{
		_end = true;
		UnityEngine.Object.Destroy(this);
	}
}
