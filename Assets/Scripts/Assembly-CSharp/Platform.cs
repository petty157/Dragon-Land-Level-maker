using System.Collections.Generic;
using UnityEngine;

public class Platform : ActivationItem
{
	public float time = 2f;

	public float Delay;

	public Transform parentPath;

	public bool PlayerCanPositioned = true;

	protected bool _canMove;

	protected Vector3 _startPosition;

	protected Vector3 _lastPosition;

	protected List<ProxyPlayer> _player = new List<ProxyPlayer>();

	protected List<IEnemy> _enemies = new List<IEnemy>();

	protected float _fixedDeltaTime;

	protected int _indexCurrentPath;

	private Vector3 _endPosition;

	private bool _IsOnPlatform;

	protected override void OnStartAfterActivation()
	{
		_canMove = true;
	}

	protected virtual bool OnFinishActionLoop()
	{
		return false;
	}

	protected virtual void OnEndPoint()
	{
	}

	protected virtual bool CanApplyDifferentStartTime()
	{
		return false;
	}

	protected virtual void ResetDifferentStartTime()
	{
	}

	protected virtual void OnEnablePlatform()
	{
		_startPosition = base.transform.parent.position;
		_lastPosition = _startPosition;
		if (HaveTriggerAsigned && !base.Activation)
		{
			_canMove = false;
		}
		else
		{
			_canMove = true;
		}
	}

	protected void UpdateTime()
	{
		if (!_canMove || !(parentPath != null))
		{
			return;
		}
		float num = time;
		if (CanApplyDifferentStartTime())
		{
			num /= 2f;
		}
		if (_fixedDeltaTime >= num + 0.1f)
		{
			if (CanApplyDifferentStartTime())
			{
				ResetDifferentStartTime();
			}
			if (_indexCurrentPath % parentPath.childCount == parentPath.childCount - 1)
			{
				OnFinishActionLoop();
			}
			OnEndPoint();
		}
	}

	protected void OnMovementPlatform()
	{
		if (!_canMove)
		{
			return;
		}
		for (int i = 0; i < _player.Count; i++)
		{
			if (_player == null || _player[i].GetDragon() == null)
			{
				_player.RemoveAt(i);
				i--;
			}
		}
		_fixedDeltaTime += Time.deltaTime;
		if (Delay > _fixedDeltaTime)
		{
			return;
		}
		if (Delay != 0f && _fixedDeltaTime > Delay)
		{
			_fixedDeltaTime -= Delay;
			Delay = 0f;
		}
		int pathIndex = 0;
		if (parentPath != null)
		{
			pathIndex = _indexCurrentPath % parentPath.childCount;
		}
		float num = time;
		if (CanApplyDifferentStartTime())
		{
			num /= 2f;
		}
		_endPosition = GetMoveNewPosition(pathIndex, num);
		base.transform.parent.GetComponent<Rigidbody>().MovePosition(_endPosition);
		float offsetRay = 0.7f;
		Vector3 motion = _endPosition - _lastPosition;
		for (int j = 0; j < _player.Count; j++)
		{
			CharacterController component = _player[j].GetDragon().GetComponent<CharacterController>();
			DragonCharacterController dragon = _player[j].GetDragon();
			component.Move(motion);
			Vector3 hitPos = Vector3.zero;
			_IsOnPlatform = _player[j] != null && PhysicsHelper.IsCollisionInPlatform(_player[j].GetDragon().transform, offsetRay, ref hitPos);
			if (_IsOnPlatform && dragon.DragonMovementController.GetYSpeed() <= 0f)
			{
				Vector3 motion2 = Vector3.up * (hitPos.y - _player[j].GetDragon().transform.position.y) + Vector3.up * 0.025f;
				component.Move(motion2);
			}
		}
		for (int k = 0; k < _enemies.Count; k++)
		{
			if (_enemies[k] != null)
			{
				Vector3 vector = new Vector3(motion.x, motion.y, motion.z);
				Vector3 hitPos2 = Vector3.zero;
				if (PhysicsHelper.IsCollisionInPlatform(_enemies[k].transform, offsetRay, ref hitPos2))
				{
					vector += Vector3.up * (hitPos2.y - _enemies[k].transform.position.y) + Vector3.up * 0.025f;
				}
				if (!_enemies[k].IsDead())
				{
					_enemies[k].AddExternalMovement(vector);
				}
				else
				{
					_enemies[k].GetComponent<Rigidbody>().MovePosition(_enemies[k].transform.position + vector);
				}
			}
			else
			{
				_enemies.RemoveAt(k);
				k--;
			}
		}
		_lastPosition = _endPosition;
	}

	protected virtual Vector3 GetMoveNewPosition(int pathIndex, float DeltaStartTime)
	{
		if (parentPath != null)
		{
			return Vector3.Lerp(_startPosition, parentPath.GetChild(pathIndex).position, _fixedDeltaTime / DeltaStartTime);
		}
		return base.transform.position;
	}

	protected void OnDrawGizmosPlatform()
	{
		if ((bool)parentPath && parentPath.childCount > 1)
		{
			bool flag = true;
			Transform transform = null;
			foreach (Transform item in parentPath)
			{
				if (flag)
				{
					transform = item;
					flag = false;
					continue;
				}
				Gizmos.color = Color.blue;
				if (transform != null && item != null)
				{
					Gizmos.color = Color.blue;
					Gizmos.DrawLine(transform.transform.position, item.position);
					transform = item;
				}
			}
		}
		if (parentPath != null && parentPath.childCount >= 3)
		{
			Gizmos.color = Color.red;
			Transform child = parentPath.GetChild(parentPath.childCount - 1);
			Gizmos.DrawLine(child.position, parentPath.GetChild(0).position);
		}
	}

	protected void OnTriggerEnterPlatform(bool isEnter, Collider other)
	{
		if (!other.GetComponent<DragonCharacterController>() || !IGameController.IGCInstance)
		{
			return;
		}
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
		if (isEnter)
		{
			if (proxyPlayer != null && !_player.Contains(proxyPlayer))
			{
				_player.Add(proxyPlayer);
			}
		}
		else if (proxyPlayer != null && _player.Contains(proxyPlayer))
		{
			_player.Remove(proxyPlayer);
		}
	}

	protected void OnEnemyTriggerPlatform(bool enter, IEnemy ie)
	{
		if (enter)
		{
			if (!_enemies.Contains(ie))
			{
				_enemies.Add(ie);
			}
		}
		else if (_enemies.Contains(ie))
		{
			_enemies.Remove(ie);
		}
	}

	public int GetCurrentIndexPath()
	{
		return _indexCurrentPath;
	}

	public bool CanMove()
	{
		return _canMove;
	}
}
