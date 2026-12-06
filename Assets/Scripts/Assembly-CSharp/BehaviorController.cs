using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BehaviorController : MonoBehaviour
{
	public enum BehaviorState
	{
		None = 0,
		Passive = 1,
		Active = 2,
		Stun = 3
	}

	public EnemyBehavior PassiveBehavior;

	public EnemyBehavior ActiveBehavior;

	public EnemyBehavior StunnedBehavior;

	[HideInInspector]
	public GameObject enVisual;

	private BehaviorState _currentState;

	private EnemyBehavior _currentBehavior;

	[HideInInspector]
	public bool CanActivate = true;

	[HideInInspector]
	public bool BlockAllStates;

	private Animator _animator;

	[HideInInspector]
	public bool CanFall { get; private set; }

	private void Start()
	{
		ReloadFall();
		_animator = GetComponentInChildren<Animator>();
	}

	private void ReloadFall()
	{
	}

	public Vector3 GetFrameMovement()
	{
		if ((bool)_currentBehavior)
		{
			return _currentBehavior.GetFrameMovement();
		}
		return Vector3.zero;
	}

	public Vector3 GetFrameOrientation()
	{
		if ((bool)_currentBehavior)
		{
			return _currentBehavior.GetFrameOrientation();
		}
		return Vector3.zero;
	}

	public float GetSpeed()
	{
		if ((bool)_currentBehavior)
		{
			return _currentBehavior.GetSpeed();
		}
		return 0f;
	}

	public bool CanBeHit()
	{
		if ((bool)_currentBehavior)
		{
			return _currentBehavior.CanBeHit();
		}
		return true;
	}

	public BehaviorState GetBehaviorState()
	{
		return _currentState;
	}

	public EnemyBehavior GetCurrentBehavior()
	{
		return _currentBehavior;
	}

	public EnemyBehavior GetBehaviorForState(BehaviorState state)
	{
		switch (state)
		{
		case BehaviorState.None:
			return null;
		case BehaviorState.Passive:
			return PassiveBehavior;
		case BehaviorState.Active:
			return ActiveBehavior;
		case BehaviorState.Stun:
			return StunnedBehavior;
		default:
			return null;
		}
	}

	public void SetBehavior(BehaviorState behavior)
	{
		if (BlockAllStates)
		{
			return;
		}
		switch (behavior)
		{
		case BehaviorState.None:
			DisableAllBehaviors();
			_currentState = behavior;
			break;
		case BehaviorState.Passive:
			if ((bool)PassiveBehavior)
			{
				DisableAllBehaviors();
				PassiveBehavior.Init(this, GetComponent<IEnemy>().GetPlayer());
				PassiveBehavior.enabled = true;
				CanFall = PassiveBehavior.CanFall;
				_currentBehavior = PassiveBehavior;
				_currentState = behavior;
			}
			break;
		case BehaviorState.Active:
			if ((bool)ActiveBehavior && CanActivate)
			{
				DisableAllBehaviors();
				ActiveBehavior.Init(this, GetComponent<IEnemy>().GetPlayer());
				ActiveBehavior.enabled = true;
				_currentBehavior = ActiveBehavior;
				_currentState = behavior;
				CanFall = ActiveBehavior.CanFall;
				InstantiateExclamation();
			}
			break;
		case BehaviorState.Stun:
			if ((bool)StunnedBehavior)
			{
				DisableAllBehaviors();
				StunnedBehavior.Init(this, GetComponent<IEnemy>().GetPlayer());
				StunnedBehavior.enabled = true;
				_currentBehavior = StunnedBehavior;
				_currentState = behavior;
				CanFall = StunnedBehavior.CanFall;
			}
			break;
		}
		ReloadFall();
	}

	private void DisableAllBehaviors()
	{
		if ((bool)_currentBehavior)
		{
			_currentState = BehaviorState.None;
			_currentBehavior.StopAllCoroutines();
			_currentBehavior = null;
		}
		if ((bool)PassiveBehavior)
		{
			PassiveBehavior.enabled = false;
		}
		if ((bool)ActiveBehavior)
		{
			ActiveBehavior.enabled = false;
		}
		if ((bool)StunnedBehavior)
		{
			StunnedBehavior.enabled = false;
		}
	}

	private void InstantiateExclamation()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("Exclamation"), base.transform.position + Vector3.up * 1.5f * base.transform.localScale.y, base.transform.rotation) as GameObject;
		gameObject.transform.parent = base.transform;
		Object.Destroy(gameObject, 1f);
	}

	public void SetTriggerAnimator(string name)
	{
		if (_animator != null)
		{
			_animator.SetTrigger(name);
			return;
		}
		_animator = GetComponentInChildren<Animator>();
		if (_animator != null)
		{
			_animator.SetTrigger(name);
		}
	}

	public void SetSpeedAnimator(float speed)
	{
		if (_animator != null)
		{
			_animator.speed = speed;
			return;
		}
		_animator = GetComponentInChildren<Animator>();
		if (_animator != null)
		{
			_animator.speed = speed;
		}
	}

	public void SetBoolAnimator(string name, bool value)
	{
		if (_animator != null)
		{
			_animator.SetBool(name, value);
			return;
		}
		_animator = GetComponentInChildren<Animator>();
		if (_animator != null)
		{
			_animator.SetBool(name, value);
		}
	}

	public void ResetTriggerAnimator(string name)
	{
		if (_animator != null)
		{
			_animator.ResetTrigger(name);
			return;
		}
		_animator = GetComponentInChildren<Animator>();
		if (_animator != null)
		{
			_animator.ResetTrigger(name);
		}
	}

	public void SetFloatAnimator(string name, float value)
	{
		if (_animator != null)
		{
			_animator.SetFloat(name, value);
			return;
		}
		_animator = GetComponentInChildren<Animator>();
		if (_animator != null)
		{
			_animator.SetFloat(name, value);
		}
	}
}
