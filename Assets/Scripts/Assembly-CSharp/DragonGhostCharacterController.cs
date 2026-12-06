using UnityEngine;

public class DragonGhostCharacterController : MonoBehaviour
{
	private Animator _animator;

	private GhostPath.StateGhost _stateGhost;

	private Transform _route;

	private Transform _currentNode;

	private Transform _nextNode;

	private float _time;

	private float _maxTime;

	private int _idNode;

	private void Start()
	{
		LoadAnimator();
	}

	public void Init(Transform route, bool sendTracker)
	{
		_route = route;
		NextPoint();
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventAppearShadowTutorialClimb);
	}

	private void NextPoint()
	{
		_currentNode = _route.GetChild(_idNode % _route.childCount);
		_nextNode = _route.GetChild((_idNode + 1) % _route.childCount);
		_idNode++;
		_maxTime = _currentNode.GetComponent<GhostPath>().time;
		_stateGhost = _currentNode.GetComponent<GhostPath>().State;
		UpdateAnimator();
		base.transform.position = _currentNode.position;
		base.transform.rotation = _currentNode.rotation;
	}

	private void Update()
	{
		if (!(_route == null) && !(_animator == null))
		{
			UpdateTime();
			UpdateState();
		}
	}

	private void UpdateTime()
	{
		_time += Time.deltaTime;
	}

	private void UpdateMovement()
	{
		base.transform.position = Vector3.Lerp(_currentNode.position, _nextNode.position, _time / _maxTime);
	}

	private void UpdateNextPoint()
	{
		if (_time > _maxTime)
		{
			_time = 0f;
			NextPoint();
		}
	}

	private void UpdateStateWait()
	{
		UpdateNextPoint();
	}

	private void UpdateStateWalk()
	{
		UpdateNextPoint();
		UpdateMovement();
	}

	private void UpdateStateJump()
	{
		UpdateNextPoint();
		UpdateMovement();
	}

	private void UpdateStateClimb()
	{
		UpdateNextPoint();
		UpdateMovement();
	}

	private void UpdateStateExitClimb()
	{
		UpdateNextPoint();
		UpdateMovement();
	}

	private void UpdateStateInAir()
	{
		UpdateNextPoint();
		UpdateMovement();
	}

	private void UpdateStateEnd()
	{
		UpdateNextPoint();
	}

	private void UpdateState()
	{
		switch (_stateGhost)
		{
		case GhostPath.StateGhost.WAIT_START:
			UpdateStateWait();
			break;
		case GhostPath.StateGhost.WAIT:
			UpdateWait();
			break;
		case GhostPath.StateGhost.WALK:
			UpdateStateWalk();
			break;
		case GhostPath.StateGhost.JUMP:
			UpdateStateJump();
			break;
		case GhostPath.StateGhost.CLIMB:
			UpdateStateClimb();
			break;
		case GhostPath.StateGhost.EXIT_CLIMB:
			UpdateStateExitClimb();
			break;
		case GhostPath.StateGhost.IN_AIR:
			UpdateStateInAir();
			break;
		case GhostPath.StateGhost.END:
			UpdateStateEnd();
			break;
		}
	}

	private void UpdateWait()
	{
		UpdateNextPoint();
	}

	private void UpdateAnimator()
	{
		switch (_stateGhost)
		{
		case GhostPath.StateGhost.WAIT_START:
			base.transform.localScale = Vector3.one;
			_animator.SetFloat("Speed", 0f);
			break;
		case GhostPath.StateGhost.WALK:
			_animator.SetFloat("Speed", 4f);
			break;
		case GhostPath.StateGhost.JUMP:
			_animator.SetFloat("Speed", 0f);
			_animator.SetTrigger("Jump");
			break;
		case GhostPath.StateGhost.CLIMB:
			_animator.SetFloat("Speed", 4f);
			break;
		case GhostPath.StateGhost.EXIT_CLIMB:
			_animator.SetFloat("Speed", 4f);
			break;
		case GhostPath.StateGhost.IN_AIR:
			break;
		case GhostPath.StateGhost.WAIT:
			_animator.SetFloat("Speed", 0f);
			break;
		case GhostPath.StateGhost.END:
			base.transform.localScale = Vector3.zero;
			_animator.SetFloat("Speed", 0f);
			break;
		}
	}

	private void LoadAnimator()
	{
		_animator = GetComponentInChildren<Animator>();
	}
}
