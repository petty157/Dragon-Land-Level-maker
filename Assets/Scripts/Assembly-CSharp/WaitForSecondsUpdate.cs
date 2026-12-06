using System;
using UnityEngine;

public class WaitForSecondsUpdate : MonoBehaviour
{
	public float MaxTime = 0.5f;

	public Action Callback;

	private bool _destroyMono = true;

	private float _deltaTime;

	private bool _start = true;

	private void Update()
	{
		if (!_start)
		{
			return;
		}
		_deltaTime += Time.deltaTime;
		if (!(_deltaTime >= MaxTime))
		{
			return;
		}
		if (Callback != null)
		{
			try
			{
				Callback();
			}
			catch
			{
			}
		}
		if (_destroyMono)
		{
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			_start = false;
		}
	}

	public void DontDestroyMono()
	{
		_destroyMono = false;
	}

	public void PauseStart()
	{
		_start = false;
		_destroyMono = false;
	}

	public void Restart()
	{
		_deltaTime = 0f;
		_start = true;
	}
}
