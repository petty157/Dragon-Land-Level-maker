using System.Collections.Generic;
using UnityEngine;

public class DragonIntroduction : MonoBehaviour
{
	public enum PhaseDragonIntro
	{
		NONE = 0,
		WAIT = 1,
		MOVE = 2,
		WAIT_BEFORE_BOSS = 3,
		ROTATING = 4,
		MOVE_PING_PONG = 5
	}

	private const float kTimePingPong = 0.25f;

	private const float kTimeRotation = 0.5f;

	private const float kTimeJump = 0.25f;

	public float kTimeDelay = 0.5f;

	public float kTimeMovement = 3f;

	public List<GameObject> DummyPosition;

	public bool MakeLevelUp;

	public bool DontMove;

	private bool _makeLevelUp;

	private bool _dontMoveLocal;

	private Vector3 _startPosition = Vector3.zero;

	private int _indexPoint;

	private float _delta;

	private PhaseDragonIntro _phase = PhaseDragonIntro.WAIT;

	private Quaternion _endRotation = Quaternion.identity;

	private bool _isGoUp = true;

	private GameObject _player;

	private int _numberJumps;

	private Animator _animator;

	private void Start()
	{
		_startPosition = base.transform.position;
		_player = GameObject.FindGameObjectWithTag("Player");
	}

	public void InstantiateExclamation()
	{
		ChangeState(PhaseDragonIntro.ROTATING);
		GameObject obj = Object.Instantiate(Resources.Load("Exclamation"), base.transform.position + Vector3.up * 2f, Quaternion.identity) as GameObject;
		Object.Destroy(obj, 2f);
	}

	public void ActivateKinematic()
	{
		base.transform.position += Vector3.up * 0.25f;
		ChangeState(PhaseDragonIntro.MOVE_PING_PONG);
		GameObject gameObject = Object.Instantiate(Resources.Load("CageDragon_GUI"), base.transform.position - Vector3.up * 0.25f, Quaternion.identity) as GameObject;
		gameObject.transform.SetParent(base.transform.parent);
		Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position, Quaternion.identity);
	}

	public void ChangeState(PhaseDragonIntro phase)
	{
		_phase = phase;
		_delta = 0f;
		if (_animator != null)
		{
			_animator.SetFloat("Speed", 0f);
			_animator.speed = 1f;
		}
		_startPosition = base.transform.position;
	}

	private void UpdateRoamPosition()
	{
		_delta += Time.deltaTime;
		if (_delta >= kTimeMovement)
		{
			_startPosition = base.transform.position;
			_phase = PhaseDragonIntro.WAIT;
			_delta = 0f;
			if (_animator != null)
			{
				_animator.SetFloat("Speed", 0f);
				_animator.speed = 1f;
			}
			if (MakeLevelUp && !_makeLevelUp)
			{
				_makeLevelUp = true;
				if (_animator != null)
				{
					_animator.SetTrigger("LevelUp");
					_animator.speed = 1f;
				}
			}
			if (DontMove)
			{
				_dontMoveLocal = true;
			}
		}
		else
		{
			base.transform.position = Vector3.Lerp(_startPosition, DummyPosition[_indexPoint % DummyPosition.Count].transform.position, _delta / kTimeMovement);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, _endRotation, 0.1f);
		}
	}

	private void UpdatePingPong()
	{
		_delta += Time.deltaTime;
		if (_delta >= 0.25f)
		{
			_isGoUp = !_isGoUp;
			_delta = 0f;
			if (_isGoUp)
			{
				_numberJumps++;
			}
			if (_numberJumps >= 3)
			{
				_phase = PhaseDragonIntro.NONE;
			}
			base.transform.position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up, (!_isGoUp) ? 1f : 0f);
		}
		else if (_numberJumps < 3)
		{
			base.transform.position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up, (!_isGoUp) ? (1f - _delta / 0.25f) : (_delta / 0.25f));
		}
	}

	private void UpdateRotating()
	{
		_delta += Time.deltaTime;
		Quaternion b = Quaternion.LookRotation(_player.transform.position - base.transform.position);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, 0.1f);
		if (_delta >= 0.5f)
		{
			_phase = PhaseDragonIntro.WAIT_BEFORE_BOSS;
			_delta = 0f;
			_isGoUp = true;
		}
	}

	private void UpdateWait()
	{
		_delta += Time.deltaTime;
		if (_delta >= kTimeDelay && !_dontMoveLocal && (bool)_animator)
		{
			_indexPoint++;
			_phase = PhaseDragonIntro.MOVE;
			_endRotation = Quaternion.LookRotation((DummyPosition[_indexPoint % DummyPosition.Count].transform.position - base.transform.position).normalized);
			_delta = 0f;
			_animator.SetFloat("Speed", 5f);
			_animator.speed *= 2f;
		}
	}

	private void UpdateWaitBeforeBoss()
	{
		_delta += Time.deltaTime;
		if (_delta >= 0.125f)
		{
			_isGoUp = !_isGoUp;
			_delta = 0f;
			if (_isGoUp)
			{
				_phase = PhaseDragonIntro.NONE;
			}
			base.transform.position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up * 0.5f, (!_isGoUp) ? 1f : 0f);
		}
		else
		{
			base.transform.position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up * 0.5f, (!_isGoUp) ? (1f - _delta / 0.125f) : (_delta / 0.125f));
		}
	}

	private void UpdateState()
	{
		switch (_phase)
		{
		case PhaseDragonIntro.MOVE:
			UpdateRoamPosition();
			break;
		case PhaseDragonIntro.MOVE_PING_PONG:
			UpdatePingPong();
			break;
		case PhaseDragonIntro.ROTATING:
			UpdateRotating();
			break;
		case PhaseDragonIntro.WAIT:
			UpdateWait();
			break;
		case PhaseDragonIntro.WAIT_BEFORE_BOSS:
			UpdateWaitBeforeBoss();
			break;
		}
	}

	private void Update()
	{
		if (!_animator)
		{
			_animator = base.transform.GetComponentInChildren<Animator>();
		}
		UpdateState();
	}
}
