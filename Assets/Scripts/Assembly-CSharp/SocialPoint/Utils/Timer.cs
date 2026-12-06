using UnityEngine;

namespace SocialPoint.Utils
{
	public class Timer
	{
		private float _startTime;

		private float _endTime;

		private bool _isCanceled;

		public bool IsWaiting
		{
			get
			{
				if (_isCanceled)
				{
					return false;
				}
				return Time.timeSinceLevelLoad < _endTime;
			}
		}

		public bool IsFinished
		{
			get
			{
				if (_isCanceled)
				{
					return false;
				}
				return Time.timeSinceLevelLoad >= _endTime;
			}
		}

		public float Delta
		{
			get
			{
				return Time.timeSinceLevelLoad - _startTime;
			}
		}

		public float DeltaNormalized
		{
			get
			{
				float value = Delta / (_endTime - _startTime);
				return Mathf.Clamp(value, 0f, 1f);
			}
		}

		public Timer()
		{
			_startTime = 0f;
			_endTime = 0f;
		}

		public void Wait(float waitTime)
		{
			_startTime = Time.timeSinceLevelLoad;
			_endTime = _startTime + waitTime;
			_isCanceled = false;
		}

		public void Cancel()
		{
			_isCanceled = true;
		}
	}
}
