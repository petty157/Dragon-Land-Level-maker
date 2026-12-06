using UnityEngine;

public class GUICoinParticle : MonoBehaviour
{
	private enum State
	{
		APPEAR = 0,
		IDLE = 1,
		MOVING = 2,
		WAIT = 3
	}

	private const float kAppearTime = 0.3f;

	private const float kIdleTime = 1f;

	private const float kMovingTime = 1f;

	private const float kScaleMin = 0.8f;

	private const float kScaleMax = 1.2f;

	private const float kTimeMin = 0f;

	private const float kTimeMax = 0.3f;

	private const float kMoveMin = 0.6f;

	private const float kMoveMax = 1.4f;

	private const float kBlendFactor = 0.95f;

	private State state = State.IDLE;

	private float _currentTime;

	private float _zoomFactor;

	private Vector3 _origin;

	private Vector3 _target;

	private Vector3 _curve;

	private Camera _2dCamera;

	public UI2DSprite Sprite;

	private float _moveFactor = 0.25f;

	private float _scaleFactor = 2f;

	public GUICoinParticle Init(Camera uiCamera, float zoomFactor, Vector3 origin, Vector3 target)
	{
		_2dCamera = uiCamera;
		_origin = _2dCamera.WorldToViewportPoint(origin);
		_target = _2dCamera.WorldToViewportPoint(target);
		_zoomFactor = zoomFactor;
		return this;
	}

	private void Update()
	{
		switch (state)
		{
		case State.APPEAR:
			AppearBehaviour();
			break;
		case State.IDLE:
			IdleBehaviour();
			break;
		case State.MOVING:
			MovingBehaviour();
			break;
		case State.WAIT:
			break;
		}
	}

	private void Destroy()
	{
		base.gameObject.Destroy();
	}

	private void SetAppear()
	{
		state = State.APPEAR;
		Sprite.enabled = true;
	}

	private void SetMoving()
	{
		state = State.MOVING;
		_currentTime = 1f;
		float num = 1f * Random.Range(0.6f, 1.4f);
		iTween.MoveTo(base.gameObject, iTween.Hash("islocal", false, "position", _target, "time", num, "easetype", iTween.EaseType.easeInOutSine, "oncomplete", "Destroy"));
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", Vector3.one * Random.Range(0.8f, 1.2f), "time", num, "easetype", iTween.EaseType.easeInOutSine));
	}

	private void AppearBehaviour()
	{
		_currentTime = Random.Range(0f, 0.3f);
		base.transform.position = _2dCamera.ViewportToWorldPoint(new Vector3(_origin.x + Random.Range((0f - _moveFactor) / _zoomFactor, _moveFactor / _zoomFactor), _origin.y + Random.Range((0f - _moveFactor) / _zoomFactor, _moveFactor / _zoomFactor), 0f));
		_target = _2dCamera.ViewportToWorldPoint(_target);
		Vector3 normalized = (_target - base.transform.position).normalized;
		_curve.x = 0f - normalized.y;
		_curve.y = normalized.x;
		_curve *= Random.Range(-1f, 1f);
		base.transform.localScale = Vector3.zero;
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", Vector3.one * Random.Range(_scaleFactor / _zoomFactor * 0.8f, _scaleFactor / _zoomFactor * 1.2f), "time", Random.Range(0f, 0.3f), "easetype", iTween.EaseType.easeInOutSine, "oncomplete", "SetMoving"));
		state = State.WAIT;
	}

	private void IdleBehaviour()
	{
		_currentTime -= Time.deltaTime;
		if (_currentTime <= 0f)
		{
			SetAppear();
		}
	}

	private void MovingBehaviour()
	{
	}
}
