using System;
using UnityEngine;

public class BaseActionTriggered : MonoBehaviour
{
	protected Action _activateStateButtonCallback;

	public virtual bool ThrowEvent()
	{
		return true;
	}

	public void AddCallbackStateButton(Action callback)
	{
		_activateStateButtonCallback = callback;
	}
}
