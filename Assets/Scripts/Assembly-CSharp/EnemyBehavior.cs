using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
	public bool CanFall;

	[HideInInspector]
	public bool IsEnemyAngry;

	protected BehaviorController _behaviorController;

	protected IEnemy _baseEnemy;

	protected ProxyPlayer _player;

	protected Vector3 _movement;

	protected virtual void Awake()
	{
		if (_baseEnemy == null)
		{
			_baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		}
	}

	public virtual void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		_player = player;
		_behaviorController = behaviorController;
		if (_baseEnemy == null)
		{
			_baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		}
	}

	public virtual Vector3 GetFrameMovement()
	{
		return _movement;
	}

	public virtual bool CanAttack()
	{
		return _player != null && _player.GetDragon() != null && _player.GetDragon().GetInputController() != null && !_player.GetDragon().GetInputController().IgnoreInput;
	}

	public virtual Vector3 GetFrameOrientation()
	{
		return _movement;
	}

	public virtual float GetSpeed()
	{
		return _movement.magnitude;
	}

	public virtual bool CanBeHit()
	{
		return true;
	}

	public virtual bool CanChangeState()
	{
		return true;
	}

	public virtual bool ShouldPlaySurpriseAnimation()
	{
		return true;
	}

	public virtual void TakesDamage(int damage)
	{
	}

	public virtual void Death()
	{
	}

	public virtual float GetVerticalSpeed()
	{
		return 0f;
	}

	protected void PerformBaseExternalMotion()
	{
		if (_baseEnemy == null)
		{
			_baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		}
		if (_baseEnemy == null) return;
		Vector3 andResetExternalMovement = _baseEnemy.GetAndResetExternalMovement();
		if (andResetExternalMovement != Vector3.zero)
		{
			Rigidbody rb = GetComponent<Rigidbody>();
			if (rb != null)
			{
				rb.MovePosition(rb.position + andResetExternalMovement);
			}
		}
	}

	private bool GamePaused()
	{
		return (TutorialManager.Instance != null && TutorialManager.Instance.IsTutorialActive()) || IGameController.GameTimeScale == 0f;
	}

	protected bool CanMove()
	{
		if (_baseEnemy == null)
		{
			_baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		}
		if (_baseEnemy == null) return false;
		return !_baseEnemy.IsDead() && (!GameController.instance || ((bool)GameController.instance && GameController.instance.LevelStarted)) && !GamePaused() && _baseEnemy.CanAffectWater;
	}
}
