using UnityEngine;

public class IElementPosition : MonoBehaviour
{
	[HideInInspector]
	public int InitialPos;

	[HideInInspector]
	public StackableEnemy _stackableEnemy;

	[HideInInspector]
	public ElementPosition _elementPosition = ElementPosition.NONE;

	[HideInInspector]
	public ElementValues _previous;

	[HideInInspector]
	public ElementValues _current;

	[HideInInspector]
	public ElementValues _next;

	[HideInInspector]
	public RoamBehavior RoamBehaviour;

	[HideInInspector]
	public Vector3 Dest = Vector3.zero;

	[HideInInspector]
	public IEnemy _enemy;

	[HideInInspector]
	public Animator _animator;

	[HideInInspector]
	public Rigidbody _rigidBody;

	protected bool _withLerp;

	protected bool _startFalling;

	protected bool _isOnlyOne;

	protected bool _followBaseOrientation;

	public bool HasToMoveToRoam()
	{
		return Dest != Vector3.zero;
	}

	protected bool GetIsOnlyOne()
	{
		return _current._element._elementPosition == ElementPosition.FIRST && (_next == null || _next._element == null);
	}

	private ElementPosition GetCurrentPosition()
	{
		if (_previous == null || _previous._element == null)
		{
			return ElementPosition.FIRST;
		}
		if (_next == null || _next._element == null)
		{
			return ElementPosition.LAST;
		}
		return ElementPosition.MIDDLE;
	}

	public virtual void Init(StackableEnemy stackableEnemy, ElementValues previous, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		_startFalling = false;
		_stackableEnemy = stackableEnemy;
		_previous = previous;
		_current = current;
		_next = next;
		_followBaseOrientation = followBaseOrientation;
		_elementPosition = GetCurrentPosition();
		_isOnlyOne = GetIsOnlyOne();
		_withLerp = false;
	}

	public virtual void UpdatePrevious(ElementValues next)
	{
		_next = next;
		_elementPosition = GetCurrentPosition();
		_isOnlyOne = GetIsOnlyOne();
		SetValues();
	}

	public virtual void UpdateNext(ElementValues previous, bool withLerp = false)
	{
		_previous = previous;
		_elementPosition = GetCurrentPosition();
		_isOnlyOne = GetIsOnlyOne();
		_withLerp = withLerp;
		SetValues();
	}

	public virtual void UpdateFirst(ElementValues previous, bool withLerp = false)
	{
		_previous = previous;
		_elementPosition = GetCurrentPosition();
		_isOnlyOne = GetIsOnlyOne();
		_withLerp = withLerp;
		SetValues();
	}

	public virtual bool IsWalkable()
	{
		return false;
	}

	public virtual void InitializeFirstPosition()
	{
	}

	public virtual void SetValues()
	{
	}

	public virtual void SetFirstValues()
	{
	}

	public virtual void SetMiddleValues()
	{
	}

	public virtual void SetLastValues()
	{
	}
}
