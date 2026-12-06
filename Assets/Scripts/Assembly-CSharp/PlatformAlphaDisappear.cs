using UnityEngine;

public class PlatformAlphaDisappear : ActivationItem
{
	public enum BlinkingPlatformState
	{
		DELAY = 0,
		OFF = 1,
		APPEARING = 2,
		ON = 3,
		DISSAPEARING = 4,
		WAITING_APPEAR = 5,
		WAITING_DISAPPEAR = 6,
		BLINKING = 7,
		FADE = 8
	}

	private const float kAlphaEndFirstTime = 0f;

	private const float kAlphaStart = 0.8f;

	private const float kAlphaEnd = 0f;

	private const float kMaxTimeAlpha = 0.1f;

	public BoxCollider PlatformCollider;

	public Renderer _renderer;

	public float TimeInitialDelay;

	public float TimeOff = 3f;

	public float TimeAppearing = 0.5f;

	public float TimeOn = 1.5f;

	public float TimeDissapearing = 0.5f;

	private BlinkingPlatformState state;

	private Color _color = Color.white;

	private float _fadeOutTime;

	private float _blinkTime;

	private float _deltaTime;

	private float _maxTime;

	private float _startAlpha;

	private float _endAlpha;

	private int _step;

	private void Start()
	{
		TimeDissapearing += 0.1f;
		_renderer = GetComponentInChildren<Renderer>();
		_fadeOutTime = TimeDissapearing * 0.25f;
		_blinkTime = (TimeDissapearing - _fadeOutTime) / 8f;
		EnableCollider(false);
		state = BlinkingPlatformState.DELAY;
		if (TimeInitialDelay == 0f)
		{
			state = BlinkingPlatformState.APPEARING;
		}
		_color = _renderer.material.GetColor("_TintColor");
		_color.a = 0f;
		_renderer.material.SetColor("_TintColor", _color);
	}

	private void InitParameters(float maxTime, float endAlpha)
	{
		_maxTime = maxTime;
		_startAlpha = _renderer.material.GetColor("_TintColor").a;
		_endAlpha = endAlpha;
		_deltaTime = 0f;
	}

	private void UpdateWaitingInitialDelay()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= TimeInitialDelay)
		{
			_deltaTime = 0f;
			state = BlinkingPlatformState.APPEARING;
		}
	}

	private void UpdateWaitingTimeAppearing()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxTime)
		{
			_deltaTime = 0f;
			state = BlinkingPlatformState.DISSAPEARING;
		}
	}

	private void UpdateWaitingTimeDisappearing()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxTime)
		{
			_deltaTime = 0f;
			state = BlinkingPlatformState.APPEARING;
		}
	}

	private void UpdateFade()
	{
		_deltaTime += Time.deltaTime;
		_color.a = Mathf.Lerp(_startAlpha, _endAlpha, HelperEaseCurves.GetLerpEaseIn(_deltaTime, _maxTime));
		_renderer.material.SetColor("_TintColor", _color);
		if (_deltaTime >= _maxTime)
		{
			_deltaTime = 0f;
			state = BlinkingPlatformState.ON;
		}
	}

	private void UpdateChangeState(BlinkingPlatformState newState, float maxTime)
	{
		_deltaTime = 0f;
		_maxTime = maxTime;
		state = newState;
	}

	private void Update()
	{
		CheckPhasePlatform();
	}

	private void CheckPhasePlatform()
	{
		switch (state)
		{
		case BlinkingPlatformState.WAITING_APPEAR:
			UpdateWaitingTimeAppearing();
			break;
		case BlinkingPlatformState.WAITING_DISAPPEAR:
			UpdateWaitingTimeDisappearing();
			break;
		case BlinkingPlatformState.BLINKING:
			UpdateBlinking();
			break;
		case BlinkingPlatformState.FADE:
			UpdateFade();
			break;
		case BlinkingPlatformState.DELAY:
			UpdateWaitingInitialDelay();
			break;
		case BlinkingPlatformState.OFF:
			EnableCollider(false);
			UpdateChangeState(BlinkingPlatformState.WAITING_DISAPPEAR, TimeOff);
			break;
		case BlinkingPlatformState.APPEARING:
			AlphaPlatform(TimeAppearing, true);
			break;
		case BlinkingPlatformState.ON:
			UpdateChangeState(BlinkingPlatformState.WAITING_APPEAR, TimeOn);
			break;
		case BlinkingPlatformState.DISSAPEARING:
			AlphaPlatform(TimeDissapearing, false);
			break;
		}
	}

	private void UpdateBlinking()
	{
		_deltaTime += Time.deltaTime;
		_color.a = Mathf.Lerp(_startAlpha, _endAlpha, HelperEaseCurves.GetLerpEaseIn(_deltaTime, _maxTime));
		_renderer.material.SetColor("_TintColor", _color);
		if (_deltaTime >= _maxTime)
		{
			_deltaTime = 0f;
			CheckAlphaPlatform();
		}
	}

	private void CheckAlphaPlatform()
	{
		_step++;
		float endAlpha = 0f;
		bool flag = _step < 9;
		if (_step == 1)
		{
			endAlpha = 0.3f;
		}
		else if (_step == 2)
		{
			endAlpha = 0.15f;
		}
		else if (_step == 3)
		{
			endAlpha = 0.3f;
		}
		else if (_step == 4)
		{
			endAlpha = 0.1f;
		}
		else if (_step == 5)
		{
			endAlpha = 0.3f;
		}
		else if (_step == 6)
		{
			endAlpha = 0.05f;
		}
		else if (_step == 7)
		{
			endAlpha = 0.3f;
		}
		else if (_step == 8)
		{
			endAlpha = 0f;
		}
		else if (_step == 9)
		{
			_step = 0;
			_deltaTime = 0f;
			state = BlinkingPlatformState.OFF;
		}
		if (flag)
		{
			InitParameters(_blinkTime, endAlpha);
		}
	}

	private void AlphaPlatform(float newTime, bool show)
	{
		if (show)
		{
			EnableCollider(true);
			InitParameters(newTime, 0.8f);
			state = BlinkingPlatformState.FADE;
		}
		else
		{
			InitParameters(_fadeOutTime, 0f);
			state = BlinkingPlatformState.BLINKING;
		}
	}

	private void EnableCollider(bool enable)
	{
		if (PlatformCollider != null)
		{
			PlatformCollider.enabled = enable;
		}
	}

	public override bool IsSafe()
	{
		return state == BlinkingPlatformState.APPEARING || state == BlinkingPlatformState.ON;
	}
}
