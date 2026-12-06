using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : StackableElement
{
	public enum TypeBox
	{
		Blocked = 0,
		Dynamic = 1,
		Explosive = 2
	}

	protected float timeRebount = 0.2f;

	protected float OffsetRebount = 0.7f;

	public BoxDestruction typeDestruction;

	[HideInInspector]
	public TypeBox IdBox;

	protected bool _hit;

	protected float _deltaTimeRebount;

	protected int _sign = 1;

	protected Vector3 _startPosition;

	protected bool _IsOnBox;

	protected bool _destroyed;

	protected bool _isPhysicAttack = true;

	protected SpawnObjects.CallbackSpawnObject _callbackDestroyed;

	private bool _canMoveOver;

	protected bool _canInstantiateCollider;

	private GameObject _collider;

	private Transform ObjectToRebount;

	public List<EventDelegate> OnBoxHit;

	protected void Init()
	{
		if (!_isPhysicAttack)
		{
			return;
		}
		Transform transform = ((!(base.transform.parent != null) || (!base.transform.parent.GetComponent<BoxParameters>() && !base.transform.parent.name.Contains("Box"))) ? base.transform : base.transform.parent);
		MeshRenderer[] componentsInChildren = transform.GetComponentsInChildren<MeshRenderer>();
		MeshRenderer[] array = componentsInChildren;
		foreach (MeshRenderer meshRenderer in array)
		{
			if (meshRenderer.gameObject.name.Contains("Wood"))
			{
				ObjectToRebount = meshRenderer.transform;
				break;
			}
		}
		if (ObjectToRebount == null && transform.name.Contains("Gift"))
		{
			ObjectToRebount = transform;
		}
		if (ObjectToRebount == null)
		{
			ObjectToRebount = base.transform;
		}
		_startPosition = ObjectToRebount.position;
		if (!_collider && _canInstantiateCollider)
		{
			_collider = UnityEngine.Object.Instantiate(Resources.Load("ColliderBoxes"), _startPosition + Vector3.up * 0.01f, ObjectToRebount.transform.rotation) as GameObject;
		}
	}

	protected virtual void OnFinishActionMovementBox()
	{
	}

	protected virtual void OnHit()
	{
		EventDelegate.Execute(OnBoxHit);
	}

	protected virtual void OnMovementBox()
	{
	}

	private void Start()
	{
		InitBox();
	}

	protected void InitBox()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddBox(this);
		}
	}

	private void OnEnable()
	{
		InitBox();
	}

	private void OnDisable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveBox(this);
		}
	}

	private void OnHitInstant()
	{
		_hit = false;
		_sign *= -1;
		_deltaTimeRebount = 0f;
		if (ObjectToRebount != null)
		{
			ObjectToRebount.transform.position = _startPosition;
		}
		OnFinishActionMovementBox();
	}

	protected void UpdatePhysicMovement()
	{
		if (!_hit)
		{
			return;
		}
		if (!_isPhysicAttack)
		{
			OnHitInstant();
			OnFinishActionMovementBox();
		}
		_deltaTimeRebount += Time.fixedDeltaTime;
		if (_deltaTimeRebount >= timeRebount / 2f)
		{
			if (_sign == 1)
			{
				_sign *= -1;
				_deltaTimeRebount = 0f;
			}
			else
			{
				OnHitInstant();
				OnFinishActionMovementBox();
			}
		}
		if (_sign == 1 && ObjectToRebount != null)
		{
			ObjectToRebount.transform.position = Vector3.Lerp(_startPosition, _startPosition + base.transform.up * OffsetRebount, _deltaTimeRebount / (timeRebount * 0.5f));
		}
		else if (ObjectToRebount != null)
		{
			ObjectToRebount.transform.position = Vector3.Lerp(_startPosition, _startPosition + base.transform.up * OffsetRebount, 1f - _deltaTimeRebount / (timeRebount * 0.5f));
		}
	}

	private void OnDestroy()
	{
		if (_collider != null)
		{
			UnityEngine.Object.Destroy(_collider);
		}
	}

	private IEnumerator HitInBox(bool isPhysicAttack)
	{
		yield return new WaitForSeconds(0.05f);
		if (IdBox == TypeBox.Explosive)
		{
			GetComponent<ExplosiveBox>().SetTNTBoxState(ExplosiveBox.TNTState.ActiveHot);
		}
		else
		{
			OnHitPlayer(isPhysicAttack);
		}
		if (IdBox == TypeBox.Dynamic && !ScreenResolution.Instance.IsLowResolution)
		{
			UnityEngine.Object.Instantiate(Resources.Load("Particle box explosion"), base.transform.parent.position, Quaternion.identity);
		}
		EventDelegate.Execute(OnBoxHit);
	}

	public bool IsHit()
	{
		return _hit;
	}

	public void SetCallbackHit(SpawnObjects.CallbackSpawnObject callback)
	{
		_callbackDestroyed = (SpawnObjects.CallbackSpawnObject)Delegate.Combine(_callbackDestroyed, callback);
	}

	public void OnHitInBox(bool isPhysicAttack = true)
	{
		StartCoroutine(HitInBox(isPhysicAttack));
	}

	public bool IsDestroyed()
	{
		return _destroyed;
	}

	public override StackableElementType GetStackElement()
	{
		return StackableElementType.BOX;
	}

	public virtual void OnHitPlayer(bool isPhysicAttack = true)
	{
	}

	public virtual void InstantlyDestroy()
	{
		EventDelegate.Execute(OnBoxHit);
	}

	public void EnableCanMoveOver(bool enable)
	{
		_canMoveOver = enable;
	}

	public bool CanMoveOver()
	{
		return _canMoveOver;
	}
}
