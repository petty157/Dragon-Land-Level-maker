using System;
using UnityEngine;

public class CountController : MonoBehaviour
{
	public UILabel label;

	public float timeToCount = 0.4f;

	private float startTime;

	private int maxValue;

	private bool initialized;

	private float shownValue;

	private int fromValue;

	private string keyToLocalize = string.Empty;

	private ResourceData resource;

	private Action callback;

	private float step = 1f;

	private bool withPercent;

	public void Reset()
	{
		initialized = false;
	}

	public void Init(int initValue, int toValue, Action aCallback)
	{
		initialized = true;
		fromValue = initValue;
		startTime = Time.time;
		maxValue = toValue;
		callback = aCallback;
	}

	public void Init(int initValue, int toValue, string key, ResourceData res, Action aCallback)
	{
		initialized = true;
		fromValue = initValue;
		startTime = Time.time;
		maxValue = toValue;
		keyToLocalize = key;
		resource = res;
		callback = aCallback;
	}

	public void Init(float initValue, float toValue, float stepFloat, bool withPerc, Action aCallback)
	{
		initialized = true;
		step = stepFloat;
		withPercent = withPerc;
		fromValue = Mathf.CeilToInt(initValue / step);
		startTime = Time.time;
		maxValue = Mathf.CeilToInt(toValue / step);
		callback = aCallback;
	}

	public void Init(int toValue, Action aCallback)
	{
		Init(0, toValue, aCallback);
	}

	private void Update()
	{
		if (!initialized)
		{
			return;
		}
		float t = (Time.time - startTime) / timeToCount;
		shownValue = Mathf.Lerp(fromValue, maxValue, t);
		if (step == 1f)
		{
			shownValue = Mathf.CeilToInt(shownValue);
		}
		if (shownValue == (float)maxValue)
		{
			initialized = false;
			if (callback != null)
			{
				callback();
			}
		}
		shownValue *= step;
		if (resource != null && !string.IsNullOrEmpty(keyToLocalize))
		{
			label.SetKey(keyToLocalize, false, GameResourcesManager.GetResourceNameNotLocalized(resource, (int)shownValue), PrototypeHelper.FormatValueWithPoints(shownValue));
		}
		else
		{
			label.SetText(PrototypeHelper.FormatValueWithPoints(shownValue) + ((!withPercent) ? string.Empty : "%"));
		}
	}
}
