using UnityEngine;

public class PlatformDynamic : Platform
{
	public bool DestroyPlatform;

	public float waitingTime = 1f;

	public bool FirstTime = true;

	public float InitialDelay;

	private WaitForSecondsUpdate _wfSU;

	private void Start()
	{
		PlatformDynamicParameters componentInParent = base.transform.GetComponentInParent<PlatformDynamicParameters>();
		if ((bool)componentInParent)
		{
			HaveTriggerAsigned = componentInParent.HaveTriggerAsigner;
			time = componentInParent.time;
			parentPath = componentInParent.ParentPath;
			PlayerCanPositioned = componentInParent.PlayerCanPositioned;
			DestroyPlatform = componentInParent.DestroyPlatform;
			waitingTime = componentInParent.WaitingTime;
			FirstTime = componentInParent.FirstTime;
			InitialDelay = componentInParent.InitialDelay;
		}
		if (InitialDelay > 0f)
		{
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.Callback = OnEnablePlatform;
			waitForSecondsUpdate.MaxTime = InitialDelay;
		}
		else
		{
			OnEnablePlatform();
		}
		_wfSU = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		_wfSU.PauseStart();
	}

	protected override bool CanApplyDifferentStartTime()
	{
		return FirstTime;
	}

	protected override void ResetDifferentStartTime()
	{
		FirstTime = false;
	}

	protected override bool OnFinishActionLoop()
	{
		if (DestroyPlatform)
		{
			Object.Destroy(base.transform.parent.gameObject);
			return true;
		}
		return false;
	}

	protected override void OnEndPoint()
	{
		OnStartAfterDelay();
	}

	private void OnStartAfterDelay()
	{
		_canMove = false;
		_indexCurrentPath++;
		int index = _indexCurrentPath % parentPath.childCount;
		float num = parentPath.GetChild(index).GetComponent<PlatformPathNode>().WaitingTime;
		if (num != -1f)
		{
			waitingTime = num;
		}
		float num2 = parentPath.GetChild(index).GetComponent<PlatformPathNode>().Time;
		if (num2 != -1f)
		{
			time = num2;
		}
		_wfSU.Callback = delegate
		{
			_canMove = true;
			_fixedDeltaTime = 0f;
			_startPosition = base.transform.parent.position;
		};
		_wfSU.MaxTime = waitingTime;
		_wfSU.Restart();
	}

	private void OnEnable()
	{
	}

	private void FixedUpdate()
	{
		UpdateTime();
		OnMovementPlatform();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnTriggerEnterPlatform(true, other);
			return;
		}
		IEnemy component = other.GetComponent<IEnemy>();
		if ((bool)component && component.CanStayOnPlatforms())
		{
			OnEnemyTriggerPlatform(true, component);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnTriggerEnterPlatform(false, other);
			return;
		}
		IEnemy component = other.GetComponent<IEnemy>();
		if ((bool)component && component.CanStayOnPlatforms())
		{
			OnEnemyTriggerPlatform(false, component);
		}
	}

	private void OnDrawGizmos()
	{
		OnDrawGizmosPlatform();
	}
}
