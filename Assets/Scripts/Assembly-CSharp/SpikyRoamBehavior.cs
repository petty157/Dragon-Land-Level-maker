using System.Collections;
using UnityEngine;

public class SpikyRoamBehavior : EnemyBehavior
{
	public Transform RoamPositions;

	public bool RandomPath;

	public float RoamSpeed = 1.5f;

	public float WaitTime = 1f;

	public GameObject RoamArround;

	public float RoamDistance = 3f;

	private bool _waiting;

	private bool _spikesOn;

	private int _currentRoamDest;

	private GameObject _goToFollow;

	private Animator _animator;

	private bool _randomRoam;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_animator = GetComponentInChildren<Animator>();
		if (RoamPositions == null)
		{
			RoamPositions = new GameObject("Route").transform;
		}
		if (RoamPositions.childCount != 0)
		{
			return;
		}
		GameObject gameObject = new GameObject();
		gameObject.transform.position = RoamPositions.transform.position;
		gameObject.transform.rotation = RoamPositions.transform.rotation;
		gameObject.transform.parent = RoamPositions.transform.parent;
		gameObject.transform.name = RoamPositions.transform.name + "_" + base.gameObject.name;
		RoamPositions = gameObject.transform;
		_randomRoam = true;
		if ((bool)RoamArround)
		{
			RoamArround.transform.SetParent(RoamPositions.transform);
			return;
		}
		GameObject gameObject2 = new GameObject("Roam Position");
		if (behaviorController.transform.parent != null)
		{
			gameObject2.transform.parent = behaviorController.transform.parent;
		}
		gameObject2.transform.position = base.transform.position;
		gameObject2.transform.SetParent(RoamPositions);
	}

	public override bool CanBeHit()
	{
		return !_spikesOn;
	}

	private void OnEnable()
	{
		_waiting = false;
		if (!_animator)
		{
			_animator = GetComponentInChildren<Animator>();
		}
		if ((bool)_animator)
		{
			_animator.SetTrigger("Spikes_OUT");
		}
		_spikesOn = true;
	}

	private void FixedUpdate()
	{
		if (_baseEnemy == null) _baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		Vector3 andResetExternalMovement = (_baseEnemy != null) ? _baseEnemy.GetAndResetExternalMovement() : Vector3.zero;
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
				CheckDestination();
			}
		}
		if (andResetExternalMovement != Vector3.zero)
		{
			GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + andResetExternalMovement);
		}
	}

	private Vector3 GoToNextPosition()
	{
		if ((bool)_goToFollow)
		{
			Vector3 vector = _goToFollow.transform.position - base.transform.position;
			vector.y = 0f;
			vector.Normalize();
			_movement = vector * RoamSpeed;
			return _movement * Time.fixedDeltaTime * _baseEnemy.GetSpeedModifierFactor();
		}
		return Vector3.zero;
	}

	private void CheckDestination()
	{
		if ((double)Vector3.SqrMagnitude(base.transform.position - _goToFollow.transform.position) < 0.1)
		{
			StartCoroutine(WaitAndGetNextPoint(WaitTime));
		}
	}

	private IEnumerator WaitAndGetNextPoint(float seconds)
	{
		_waiting = true;
		_animator.SetTrigger("Spikes_IN");
		yield return new WaitForSeconds(0.5f);
		_spikesOn = false;
		yield return new WaitForSeconds(seconds);
		_animator.SetTrigger("Spikes_OUT");
		yield return new WaitForSeconds(0.5f);
		_spikesOn = true;
		GetRoamPointToFollow();
		_waiting = false;
	}

	private void GetRandomNode()
	{
		if (_goToFollow != null)
		{
			Object.Destroy(_goToFollow);
		}
		_goToFollow = new GameObject("Roam Position");
		Vector3 position = RoamPositions.GetChild(0).position;
		position.x += Random.Range(0f - RoamDistance, RoamDistance);
		if (!IGameController.IGCInstance.Is2DLevel)
		{
			position.z += Random.Range(0f - RoamDistance, RoamDistance);
		}
		_goToFollow.transform.position = position;
		_goToFollow.transform.parent = RoamPositions.transform;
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
				_goToFollow = RoamPositions.GetChild(_currentRoamDest++ % RoamPositions.childCount).gameObject;
			}
			else
			{
				_goToFollow = RoamPositions.GetChild(Random.Range(0, RoamPositions.childCount)).gameObject;
			}
		}
		else
		{
			Debug.LogError("Couldn't get a ROAM path to follow");
			_goToFollow = null;
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (RoamPositions == null)
		{
			return;
		}
		if (RoamPositions.childCount == 0)
		{
			Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
			Gizmos.DrawSphere(base.transform.position, RoamDistance);
		}
		else if (RoamPositions.childCount >= 2)
		{
			Gizmos.color = Color.blue;
			for (int i = 0; i < RoamPositions.childCount - 1; i++)
			{
				if ((bool)RoamPositions.GetChild(i) && (bool)RoamPositions.GetChild(i + 1))
				{
					Gizmos.DrawLine(RoamPositions.GetChild(i).transform.position, RoamPositions.GetChild(i + 1).transform.position);
				}
			}
		}
		if (_goToFollow != null)
		{
			Gizmos.color = Color.black;
			Gizmos.DrawSphere(_goToFollow.transform.position, 0.5f);
		}
	}
}
