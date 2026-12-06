using UnityEngine;

public class FPSRegulator : MonoBehaviour
{
	private float _frequency;

	private float _previousTime;

	private int _frames;

	private float _minThreshold;

	private int _minFPS;

	public void Init(float frequency, float minThreshold, int minFPS)
	{
		_frequency = frequency;
		_minThreshold = minThreshold;
		_minFPS = minFPS;
	}

	private void Awake()
	{
		Reset();
	}

	private void Start()
	{
		Reset();
	}

	private void Update()
	{
		if (DL_GraphicsPrefs.HasFpsOverride()) return;
		_frames++;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup > _previousTime + _frequency)
		{
			float num = (float)_frames / (realtimeSinceStartup - _previousTime);
			_frames = 0;
			_previousTime = realtimeSinceStartup;
			if (num < _minThreshold)
			{
				Application.targetFrameRate = _minFPS;
				Object.Destroy(this);
			}
		}
	}

	private void OnApplicationPause(bool paused)
	{
		Reset();
	}

	private void Reset()
	{
		_frames = 0;
		_previousTime = Time.realtimeSinceStartup;
	}
}
