using UnityEngine;

public class MortarBallBoss : MonoBehaviour
{
	private float _maxTime;

	private float _currentTime;

	private MoonBoss.CheckBlocksCallback _callback;

	private bool _started;

	public void Init(float maxTime, MoonBoss.CheckBlocksCallback callback)
	{
		_callback = callback;
		_maxTime = maxTime;
		_started = true;
		_currentTime = 0f;
	}

	private void Update()
	{
		if (!_started)
		{
			return;
		}
		_currentTime += Time.deltaTime;
		if (_currentTime >= _maxTime)
		{
			_currentTime = 0f;
			_started = false;
			if (_callback != null)
			{
				_callback(base.gameObject);
			}
			base.enabled = false;
		}
	}
}
