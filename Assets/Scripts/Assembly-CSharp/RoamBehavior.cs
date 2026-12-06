using System;
using UnityEngine;

public class RoamBehavior : EnemyBehavior
{
	public BehaviourRoamType BehaviourRoamType = BehaviourRoamType.LOOP;

	private bool _goUpPingPong = true;

	public Transform RoamPositions;

	public bool RandomPath;

	public bool IsFlying;

	public float RoamSpeed = 1.5f;

	public float WaitTime = 1f;

	public GameObject RoamArround;

	public float RoamRadius = 3f;

	public GameObject _goToFollow;

	[HideInInspector]
	public bool ShowRoamRandomBehaviour = true;

	private bool _waiting;

	private float _waitCounter;

	private bool _isFollowing;

	private bool _randomRoam;

	private int _currentRoamDest = -1;

	private BehaviourRoamState _state;

	public bool IsFollowing
	{
		get
		{
			return _isFollowing;
		}
		set
		{
			_isFollowing = value;
		}
	}

	public int CurrentRoamDest
	{
		get
		{
			return _currentRoamDest;
		}
		set
		{
			_currentRoamDest = value;
		}
	}

	public BehaviourRoamState State
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
		}
	}

	public event EventHandler<RoamRandomPos> EventNewRandomPos;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		RefreshRoamLogic();
	}

	public void RefreshRoamLogic()
	{
		_state = BehaviourRoamState.START;
		_randomRoam = false;
		if (RoamPositions == null)
		{
			RoamPositions = new GameObject("Route").transform;
		}
		if (RoamPositions.childCount == 0)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.position = RoamPositions.transform.position;
			gameObject.transform.rotation = RoamPositions.transform.rotation;
			gameObject.transform.parent = RoamPositions.transform.parent;
			gameObject.transform.name = RoamPositions.transform.name + "_" + base.gameObject.name;
			RoamPositions = gameObject.transform;
			_randomRoam = true;
			if ((bool)RoamArround)
			{
				GameObject gameObject2 = new GameObject();
				gameObject2.transform.position = RoamArround.transform.position;
				RoamArround = gameObject2;
				RoamArround.transform.SetParent(RoamPositions.transform);
			}
			else
			{
				GameObject gameObject3 = new GameObject("Roam Position");
				if (base.transform.parent != null)
				{
					gameObject3.transform.parent = base.transform.parent;
				}
				gameObject3.transform.position = base.transform.position;
				gameObject3.transform.SetParent(RoamPositions);
			}
		}
		if (RoamPositions.childCount == 1 && RoamArround == null)
		{
			RoamPositions.transform.GetChild(0).position = base.transform.position;
		}
		else if (!IsFlying && !(RoamPositions == null) && RoamPositions.childCount != 0)
		{
		}
	}

	private void Start()
	{
		if (!IsFlying)
		{
			PlaceElementsOnFloor();
		}
	}

	private void OnEnable()
	{
		_waiting = false;
	}

	private void FixedUpdate()
	{
		if (_baseEnemy == null)
		{
			_baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		}
		Vector3 andResetExternalMovement = (_baseEnemy != null) ? _baseEnemy.GetAndResetExternalMovement() : Vector3.zero;
		if (CanMove())
		{
			_movement = Vector3.zero;
			if (!_waiting)
			{
				if (!_goToFollow)
				{
					GetRoamPointToFollow();
				}
				if ((bool)_goToFollow)
				{
					andResetExternalMovement += GoToNextPosition();
					_state = BehaviourRoamState.MOVING;
					CheckDestination();
				}
			}
			else
			{
				_waitCounter += Time.fixedDeltaTime;
				if (_waitCounter >= WaitTime)
				{
					_waitCounter = 0f;
					_waiting = false;
				}
				else
				{
					_state = BehaviourRoamState.WAITING;
				}
			}
		}
		if (andResetExternalMovement != Vector3.zero)
		{
			GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + andResetExternalMovement);
		}
	}

	protected virtual Vector3 GoToNextPosition()
	{
		if ((bool)_goToFollow)
		{
			Vector3 vector = _goToFollow.transform.position - base.transform.position;
			vector.Normalize();
			_movement = vector * RoamSpeed;
			if (!IsFlying)
			{
				_movement.y = 0f;
			}
			float num = ((!(_baseEnemy != null)) ? 1f : _baseEnemy.GetSpeedModifierFactor());
			return _movement * Time.deltaTime * num;
		}
		return Vector3.zero;
	}

	protected virtual void CheckDestination()
	{
		if (Vector3.SqrMagnitude(base.transform.position - _goToFollow.transform.position) < 0.5f)
		{
			if (_randomRoam || RoamPositions.childCount == 1)
			{
				UnityEngine.Object.Destroy(_goToFollow);
			}
			_goToFollow = null;
			_waiting = true;
			_waitCounter = 0f;
		}
	}

	private bool IsFirstRoamNode()
	{
		return _currentRoamDest <= 0;
	}

	private bool IsLastRoamNode()
	{
		return _currentRoamDest >= RoamPositions.childCount;
	}

	protected virtual void GetRandomNode()
	{
		if (_goToFollow != null)
		{
			UnityEngine.Object.Destroy(_goToFollow);
		}
		_goToFollow = new GameObject("Roam Position");
		Vector3 position = RoamPositions.GetChild(0).position;
		position.x += UnityEngine.Random.Range(0f - RoamRadius, RoamRadius);
		if (!IGameController.IGCInstance.Is2DLevel)
		{
			position.z += UnityEngine.Random.Range(0f - RoamRadius, RoamRadius);
		}
		_goToFollow.transform.position = position;
		_goToFollow.transform.parent = RoamPositions.transform;
	}

	private void NextNodePingPong()
	{
		if (_goUpPingPong)
		{
			_currentRoamDest++;
		}
		else
		{
			_currentRoamDest--;
		}
	}

	private void GetRoamPointToFollow()
	{
		if (_randomRoam || RoamPositions.childCount == 1)
		{
			GetRandomNode();
		}
		else if (RoamPositions.childCount > 1)
		{
			if (!RandomPath)
			{
				if (BehaviourRoamType == BehaviourRoamType.PINGPONG)
				{
					NextNodePingPong();
					if (IsLastRoamNode())
					{
						_goUpPingPong = false;
					}
					else if (IsFirstRoamNode())
					{
						_goUpPingPong = true;
					}
				}
				else
				{
					_currentRoamDest++;
					if (BehaviourRoamType == BehaviourRoamType.FINISH && IsLastRoamNode())
					{
						GetRandomNode();
						return;
					}
				}
				_goToFollow = RoamPositions.GetChild(_currentRoamDest % RoamPositions.childCount).gameObject;
			}
			else
			{
				_goToFollow = RoamPositions.GetChild(UnityEngine.Random.Range(0, RoamPositions.childCount)).gameObject;
			}
			if (_baseEnemy != null && _baseEnemy.IsStackEnemy())
			{
				_baseEnemy.StackableEnemy.CurrentRoamDest = _currentRoamDest;
				_baseEnemy.StackableEnemy.Roam_goToFollow = _goToFollow;
			}
		}
		else
		{
			Debug.LogError("Couldn't get a ROAM path to follow");
			if (RoamPositions.childCount == 1)
			{
				UnityEngine.Object.Destroy(_goToFollow);
			}
			_goToFollow = null;
			if (_baseEnemy != null && _baseEnemy.IsStackEnemy())
			{
				_baseEnemy.StackableEnemy.Roam_goToFollow = _goToFollow;
			}
		}
		if ((bool)_goToFollow && this.EventNewRandomPos != null)
		{
			this.EventNewRandomPos(this, new RoamRandomPos(_goToFollow.transform.position));
		}
	}

	public void SetRoamPointToFollow(Vector3 roamPos)
	{
		_goToFollow = new GameObject("Roam Position");
		_goToFollow.transform.position = roamPos;
		_waiting = false;
	}

	private void PlaceElementsOnFloor()
	{
		if (!(RoamPositions == null))
		{
			PrototypeHelper.PlaceElementOnFloor(base.gameObject);
			for (int i = 0; i < RoamPositions.childCount; i++)
			{
				PrototypeHelper.PlaceElementOnFloor(RoamPositions.GetChild(i).gameObject);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
	}
}
