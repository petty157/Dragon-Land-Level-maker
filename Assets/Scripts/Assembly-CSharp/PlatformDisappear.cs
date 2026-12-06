using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PlatformDisappear : Platform
{
	private enum TypePhaseDisappear
	{
		None = 0,
		BehivePlatform = 1,
		ShakePlatform = 2,
		DisappearPlatform = 3
	}

	private TypePhaseDisappear typePhaseDisappear;

	public BoxCollider PlatformCollider;

	public Vector3 shakePosition;

	public float timeWaitingBeforeDisappearPlatform;

	public float timeShaking;

	public float DelayTimeAppear = 2f;

	private Animator _brokenPlatformAnimator;

	private Action _callback;

	private float _maxTimeWait;

	private float _deltaTime = -1f;

	private void Start()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddPlatform(this);
		}
		PlatformDisappearParameters componentInParent = base.transform.GetComponentInParent<PlatformDisappearParameters>();
		if ((bool)componentInParent)
		{
			HaveTriggerAsigned = componentInParent.HaveTriggerAsigned;
			time = componentInParent.time;
			parentPath = componentInParent.parentPath;
			PlayerCanPositioned = componentInParent.PlayerCanPositioned;
			PlatformCollider = componentInParent.PlatformCollider;
			shakePosition = componentInParent.shakePosition;
			timeWaitingBeforeDisappearPlatform = componentInParent.timeWaitingBeforeDisappearPlatform;
			timeShaking = componentInParent.timeShaking;
			DelayTimeAppear = componentInParent.DelayTimeAppear;
		}
		_brokenPlatformAnimator = GetComponentInChildren<Animator>();
		_startPosition = base.transform.parent.position;
		ForceAppear();
	}

	private void Update()
	{
		CheckWaiting();
		UpdateTime();
	}

	private void OnEnable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddPlatform(this);
		}
		ForceAppear();
	}

	private void OnDisable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemovePlatform(this);
		}
	}

	private void ForceAppear()
	{
		if (PlatformCollider != null && !PlatformCollider.enabled)
		{
			Reappear();
		}
	}

	private void Reappear()
	{
		_brokenPlatformAnimator.SetTrigger("Recover");
		PlatformCollider.enabled = true;
		typePhaseDisappear = TypePhaseDisappear.None;
	}

	private void DisableColliderIn(float seconds)
	{
		_deltaTime = 0f;
		_maxTimeWait = seconds;
		_callback = delegate
		{
			PlatformCollider.enabled = false;
			OnTimeAppear();
		};
	}

	private void CheckWaiting()
	{
		if (!(_deltaTime >= 0f))
		{
			return;
		}
		_deltaTime += Time.deltaTime;
		if (_deltaTime > _maxTimeWait)
		{
			_deltaTime = -1f;
			if (_callback != null)
			{
				_callback();
			}
		}
	}

	private void OnTimeAppear()
	{
		_deltaTime = 0f;
		_maxTimeWait = DelayTimeAppear;
		_callback = delegate
		{
			Reappear();
		};
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((other.tag.Contains("Player") || other.tag == "Enemy") && typePhaseDisappear == TypePhaseDisappear.None)
		{
			ActivatePlatform();
		}
	}

	public void ActivatePlatform()
	{
		_deltaTime = 0f;
		typePhaseDisappear = TypePhaseDisappear.BehivePlatform;
		_brokenPlatformAnimator.SetTrigger("Shake");
		OnShakePlatform();
	}

	private void OnDownPlatform()
	{
		typePhaseDisappear = TypePhaseDisappear.DisappearPlatform;
		_brokenPlatformAnimator.SetTrigger("Break");
		DisableColliderIn(0.2f);
	}

	private void OnShakePlatform()
	{
		if (typePhaseDisappear != TypePhaseDisappear.None)
		{
			typePhaseDisappear = TypePhaseDisappear.ShakePlatform;
			OnStartShake();
		}
		MasterAudio.PlaySound3DAtVector3AndForget("GPElementFallingPlatform", base.transform.position);
		_maxTimeWait = timeShaking;
		_callback = OnDownPlatform;
	}

	private void OnStartShake()
	{
		iTween.ShakePosition(PlatformCollider.gameObject, iTween.Hash("amount", shakePosition, "time", timeShaking, "oncompletetarget", base.gameObject, "easetype", "linear"));
	}

	public override bool IsSafe()
	{
		return PlatformCollider.enabled;
	}
}
