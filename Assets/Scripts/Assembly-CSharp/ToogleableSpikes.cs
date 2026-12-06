using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class ToogleableSpikes : GenericTrapAction
{
	public enum ToogleSpikesState
	{
		NONE = 0,
		GOING_UP = 1,
		UP = 2,
		GOING_DOWN = 3,
		DOWN = 4
	}

	private const float kSizeTriggerUnsafe = 3f;

	private const float kScaleTrigger = 10f;

	private const float kTimeToAppearCollider = 0.5f;

	private const float kTimeTranOn = 0.3f;

	private const float kTimeTranOff = 0.3f;

	public GameObject MeshCollidersParent;

	public GameObject MeshRenderer;

	public float Displacement = 3f;

	private float _displacementDown;

	private ToogleSpikesState _state = ToogleSpikesState.DOWN;

	private ToogleSpikesState _newState = ToogleSpikesState.DOWN;

	private ToogleSpikesState _pendingsStates;

	private BoxCollider[] MeshColliders;

	private float _deltaTime;

	private bool _moving;

	private float _targetMaxTime;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private Vector3 _startDefaultPosition = Vector3.zero;

	private Vector3 _endDefaultPosition = Vector3.zero;

	private List<Rigidbody> _rigidbodies = new List<Rigidbody>();

	private List<Spikes> _spikes = new List<Spikes>();

	private void Start()
	{
		_startDefaultPosition = MeshRenderer.transform.localPosition;
		_endDefaultPosition = _startDefaultPosition;
		if (MeshCollidersParent != null)
		{
			MeshColliders = MeshCollidersParent.GetComponentsInChildren<BoxCollider>();
		}
		EnableCollider(false);
		if (MeshColliders == null)
		{
			return;
		}
		for (int i = 0; i < MeshColliders.Length; i++)
		{
			BoxCollider boxCollider = MeshColliders[i];
			Spikes component = boxCollider.GetComponent<Spikes>();
			if (!component && !boxCollider.GetComponent<UnSafeZone>())
			{
				GameObject gameObject = Object.Instantiate(Resources.Load("UnsafeZone")) as GameObject;
				gameObject.transform.SetParent(boxCollider.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localPosition += Vector3.forward * 3f;
				gameObject.transform.localPosition += Vector3.right * 3f;
				gameObject.transform.localScale = Vector3.one * 10f;
			}
			if ((bool)component)
			{
				_spikes.Add(component);
			}
			Rigidbody component2 = MeshColliders[i].GetComponent<Rigidbody>();
			if (component2 != null)
			{
				_rigidbodies.Add(component2);
			}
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
			if (_rigidbodies.Count > 0)
			{
				for (int i = 0; i < _rigidbodies.Count; i++)
				{
					Vector3 vector = base.transform.TransformDirection(_endPosition);
					_rigidbodies[i].MovePosition(base.transform.position + vector);
				}
			}
			else
			{
				MeshRenderer.transform.localPosition = _endPosition;
			}
			ChangeState();
			return;
		}
		if (CheckEnableCollider())
		{
			EnableCollider(true);
		}
		Vector3 vector2 = HelperEaseCurves.GetLerpEaseInOutElastic(_startPosition, _endPosition, _deltaTime, _targetMaxTime);
		if (_rigidbodies.Count > 0)
		{
			for (int j = 0; j < _rigidbodies.Count; j++)
			{
				vector2 = base.transform.TransformDirection(vector2);
				_rigidbodies[j].MovePosition(base.transform.position + vector2);
			}
		}
		else
		{
			MeshRenderer.transform.localPosition = vector2;
		}
	}

	private bool CheckEnableCollider()
	{
		return _deltaTime >= 0.5f * _targetMaxTime && MeshColliders.Length > 0 && !MeshColliders[0].enabled && _state == ToogleSpikesState.GOING_UP;
	}

	private void Update()
	{
		CheckMoving();
	}

	private void MoveTo(float displacement, float newTime, ToogleSpikesState newState)
	{
		_targetMaxTime = newTime;
		_deltaTime = 0f;
		if (newState == ToogleSpikesState.DOWN)
		{
			_startPosition = MeshRenderer.transform.localPosition;
			_endPosition = _startDefaultPosition;
		}
		else
		{
			_startPosition = _startDefaultPosition;
			_endPosition = _endDefaultPosition;
			_endPosition.y += displacement;
		}
		_moving = true;
		_newState = newState;
	}

	private void ChangeState()
	{
		_state = _newState;
		CheckCorrectStateSpikes();
	}

	private void EnableCollider(bool enable)
	{
		if (MeshColliders != null)
		{
			for (int i = 0; i < MeshColliders.Length; i++)
			{
				MeshColliders[i].enabled = enable;
			}
		}
	}

	private void CheckCorrectStateSpikes()
	{
		bool flag = MeshColliders != null && MeshColliders.Length > 0 && MeshColliders[0].enabled;
		if (_getSwitchState != null && _getSwitchState() == STATE_SWITCH.OFF && flag)
		{
			_pendingsStates = ToogleSpikesState.GOING_DOWN;
		}
		else if (_getSwitchState != null && _getSwitchState() == STATE_SWITCH.ON && !flag)
		{
			_pendingsStates = ToogleSpikesState.GOING_UP;
		}
		if (_pendingsStates != ToogleSpikesState.NONE)
		{
			CheckPendingState();
		}
	}

	private void CheckPendingState()
	{
		switch (_pendingsStates)
		{
		case ToogleSpikesState.GOING_DOWN:
			GoDown();
			break;
		case ToogleSpikesState.GOING_UP:
			GoUp();
			break;
		}
		_pendingsStates = ToogleSpikesState.NONE;
	}

	private void DisableDamageSpike()
	{
		for (int i = 0; i < _spikes.Count; i++)
		{
			_spikes[i].DisableCollider();
		}
	}

	private void GoDown()
	{
		EnableCollider(false);
		_state = ToogleSpikesState.GOING_DOWN;
		_displacementDown = 0f - (MeshRenderer.transform.localPosition.y - _startDefaultPosition.y);
		MoveTo(_displacementDown, 0.3f, ToogleSpikesState.DOWN);
	}

	private void GoUp()
	{
		MasterAudio.PlaySound3DAtVector3AndForget("GPElementGroundSpikes", base.transform.position);
		_state = ToogleSpikesState.GOING_UP;
		MoveTo(Displacement, 0.3f, ToogleSpikesState.UP);
	}

	public override void Execute(STATE_SWITCH stateSwitch)
	{
		if (_state == ToogleSpikesState.DOWN && stateSwitch == STATE_SWITCH.ON)
		{
			GoUp();
		}
		else if (_state == ToogleSpikesState.UP && stateSwitch == STATE_SWITCH.OFF)
		{
			GoDown();
		}
		base.Execute(stateSwitch);
	}
}
