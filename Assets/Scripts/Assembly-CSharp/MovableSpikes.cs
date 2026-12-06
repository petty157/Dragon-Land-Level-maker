using DarkTonic.MasterAudio;
using UnityEngine;

public class MovableSpikes : MonoBehaviour
{
	public enum MovingSpikesState
	{
		DELAY = 0,
		GOING_UP_WARNING = 1,
		WARNING = 2,
		GOING_UP = 3,
		UP = 4,
		GOING_DOWN = 5,
		DOWN = 6
	}

	private const float kSizeTriggerUnsafe = 3f;

	private const float kScaleTrigger = 10f;

	public BoxCollider MeshCollider;

	public GameObject MeshRenderer;

	public float TimeInitialDelay;

	public float TimeTranWarning = 0.1f;

	public float TimeWarning = 0.6f;

	public float TimeTranOn = 0.3f;

	public float TimeOn = 2f;

	public float TimeTranOff = 1f;

	public float TimeOff = 2f;

	public iTween.EaseType AnimationTranWarning = iTween.EaseType.linear;

	public iTween.EaseType AnimationTranOn = iTween.EaseType.linear;

	public iTween.EaseType AnimationTranOff = iTween.EaseType.linear;

	private bool _changeState = true;

	public float _displacementWarning = 1f;

	public float _displacementUp = 1.5f;

	public float _displacementDown;

	private MovingSpikesState state;

	private WaitForSecondsUpdate _wfSU;

	private float _deltaTime;

	private bool _moving;

	private float _targetMaxTime;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private Rigidbody _rigidbody;

	private Spikes _spikes;

	private void Start()
	{
		_wfSU = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		_wfSU.PauseStart();
		_displacementDown = 0f - (_displacementWarning + _displacementUp);
		EnableCollider(false);
		if (MultiplayerGameController.instance == null)
		{
			state = MovingSpikesState.DELAY;
		}
		if (MeshCollider != null)
		{
			Spikes component = MeshCollider.GetComponent<Spikes>();
			if (!component && !MeshCollider.GetComponent<UnSafeZone>())
			{
				GameObject gameObject = Object.Instantiate(Resources.Load("UnsafeZone")) as GameObject;
				gameObject.transform.SetParent(base.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localPosition += Vector3.forward * 3f;
				gameObject.transform.localPosition += Vector3.right * 3f;
				gameObject.transform.localScale = Vector3.one * 10f;
			}
			else if ((bool)component)
			{
				MeshCollider.GetComponent<Spikes>();
			}
			_rigidbody = MeshCollider.GetComponent<Rigidbody>();
		}
	}

	private void CheckMoving()
	{
		if (!_moving)
		{
			return;
		}
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _targetMaxTime)
		{
			_moving = false;
			MeshRenderer.transform.localPosition = _endPosition;
			return;
		}
		Vector3 lerpEaseInOutElastic = HelperEaseCurves.GetLerpEaseInOutElastic(_startPosition, _endPosition, _deltaTime, _targetMaxTime);
		if ((bool)_rigidbody)
		{
			lerpEaseInOutElastic = base.transform.TransformDirection(lerpEaseInOutElastic);
			_rigidbody.MovePosition(base.transform.position + lerpEaseInOutElastic);
		}
		else
		{
			MeshRenderer.transform.localPosition = lerpEaseInOutElastic;
		}
	}

	private void Update()
	{
		if (!_changeState && MultiplayerGameController.instance != null && IGameController.IGCInstance.LevelStarted)
		{
			_changeState = true;
		}
		if (_changeState)
		{
			_changeState = false;
			switch (state)
			{
			case MovingSpikesState.DELAY:
				Pause(TimeInitialDelay, MovingSpikesState.GOING_UP_WARNING);
				break;
			case MovingSpikesState.GOING_UP_WARNING:
				MoveTo(_displacementWarning, TimeTranWarning, MovingSpikesState.WARNING, AnimationTranWarning);
				break;
			case MovingSpikesState.WARNING:
				Pause(TimeWarning, MovingSpikesState.GOING_UP);
				break;
			case MovingSpikesState.GOING_UP:
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementGroundSpikes", base.transform.position);
				EnableCollider(true);
				MoveTo(_displacementUp, TimeTranOn, MovingSpikesState.UP, AnimationTranOn);
				break;
			case MovingSpikesState.UP:
				Pause(TimeOn, MovingSpikesState.GOING_DOWN);
				break;
			case MovingSpikesState.GOING_DOWN:
				MoveTo(_displacementDown, TimeTranOff, MovingSpikesState.DOWN, AnimationTranOff);
				EnableCollider(false);
				DisableDamageSpike();
				break;
			case MovingSpikesState.DOWN:
				Pause(TimeOff, MovingSpikesState.GOING_UP_WARNING);
				break;
			}
		}
		CheckMoving();
	}

	private void MoveTo(float displacement, float newTime, MovingSpikesState newState, iTween.EaseType ease = iTween.EaseType.linear)
	{
		_targetMaxTime = newTime;
		_deltaTime = 0f;
		_startPosition = MeshRenderer.transform.localPosition;
		_endPosition = MeshRenderer.transform.localPosition;
		_moving = true;
		_endPosition.y += displacement;
		_wfSU.Callback = delegate
		{
			ChangeState(newState);
		};
		_wfSU.MaxTime = newTime;
		_wfSU.Restart();
	}

	private void Pause(float time, MovingSpikesState newState)
	{
		_wfSU.Callback = delegate
		{
			ChangeState(newState);
		};
		_wfSU.MaxTime = time;
		_wfSU.Restart();
	}

	private void ChangeState(MovingSpikesState newState)
	{
		state = newState;
		_changeState = true;
	}

	private void EnableCollider(bool enable)
	{
		MeshCollider.enabled = enable;
	}

	private void DisableDamageSpike()
	{
		if (!_spikes)
		{
			_spikes = MeshCollider.GetComponent<Spikes>();
		}
		if ((bool)_spikes)
		{
			_spikes.DisableCollider();
		}
	}
}
