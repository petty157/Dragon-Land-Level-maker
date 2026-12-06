using System;
using UnityEngine;

public class AlphaAnimation : MonoBehaviour
{
	private const float kTime = 0.5f;

	public Action CallbackEnd;

	public bool isReverse;

	private float _deltaTime;

	private UIWidget _widget;

	private bool _end;

	private void Start()
	{
		_widget = GetComponent<UIWidget>();
		if (isReverse)
		{
			_widget.alpha = 0f;
		}
		else
		{
			_widget.alpha = 1f;
		}
	}

	private void Update()
	{
		if (_end)
		{
			return;
		}
		if (!_widget)
		{
			if (CallbackEnd != null)
			{
				CallbackEnd();
			}
			_end = true;
			UnityEngine.Object.Destroy(this);
			return;
		}
		_deltaTime += Time.deltaTime;
		_widget.alpha = Mathf.Lerp(0f, 1f, (!isReverse) ? (_deltaTime / 0.5f) : (1f - _deltaTime / 0.5f));
		if (_deltaTime >= 0.5f)
		{
			_end = true;
			if (CallbackEnd != null)
			{
				CallbackEnd();
			}
			UnityEngine.Object.Destroy(this);
		}
	}
}
