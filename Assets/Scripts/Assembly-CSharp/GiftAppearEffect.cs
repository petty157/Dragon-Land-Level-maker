using System;
using UnityEngine;

public class GiftAppearEffect : MonoBehaviour
{
	public Vector3 DefaultScale;

	public Action OnFinishAction;

	public float StartRotationSpeed = 1000f;

	public float EndRotationSpeed = 40f;

	public float EffectTime = 1.5f;

	private bool UseOnlyRotating;

	private bool _actionCalled;

	private float _timeCounter;

	private void Awake()
	{
		DefaultScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
	}

	public void FinishAnimationNow()
	{
		UseOnlyRotating = true;
		base.transform.localScale = DefaultScale;
		_timeCounter = float.MaxValue;
	}

	private void Update()
	{
		// Unscaled: reward SM only advances via this callback; must not stall when timeScale is 0.
		float dt = Time.unscaledDeltaTime;
		_timeCounter += dt;
		float num = _timeCounter / EffectTime;
		float num2 = Mathf.Lerp(StartRotationSpeed, EndRotationSpeed, num * num);
		base.transform.Rotate(Vector3.up * num2 * dt);
		if (!UseOnlyRotating)
		{
			base.transform.localScale = Vector3.Lerp(Vector3.zero, DefaultScale, Mathf.Sqrt(num));
		}
		if (_timeCounter >= EffectTime && !_actionCalled)
		{
			if (OnFinishAction != null)
			{
				OnFinishAction();
			}
			_actionCalled = true;
		}
	}
}
