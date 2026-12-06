using System;
using UnityEngine;

public class HelperEaseCurves : MonoBehaviour
{
	private const float kFirtsCurve = 0.1f;

	private const float kSecondCurve = 0.3f;

	private const float kOffsetElastic = 1.5f;

	public static float GetLerpEaseOut(float time, float maxTime)
	{
		float num = time / maxTime;
		return Mathf.Sin(num * (float)Math.PI * 0.5f);
	}

	public static float GetLerpEaseOut(float perc)
	{
		return Mathf.Sin(perc * (float)Math.PI * 0.5f);
	}

	public static float NormalizeValue(float value, float min, float max)
	{
		return (value - min) / (max - min);
	}

	public static Vector3 GetLerpEaseInOutElastic(Vector3 startPosition, Vector3 endPosition, float time, float maxTime)
	{
		float num = time / maxTime;
		if (num <= 0.2f)
		{
			return startPosition;
		}
		if (num >= 0.8f)
		{
			return endPosition;
		}
		if (num >= 0.2f && num <= 0.3f)
		{
			num = NormalizeValue(num, 0.2f, 0.3f);
			return Vector3.Lerp(startPosition, startPosition + 0.15f * Vector3.up, GetLerpEaseOut(num));
		}
		if (num >= 0.3f && num <= 0.4f)
		{
			num = NormalizeValue(num, 0.3f, 0.4f);
			return Vector3.Lerp(startPosition + 0.15f * Vector3.up, startPosition - 0.45000002f * Vector3.up, GetLerpEaseInOut(num));
		}
		if (num >= 0.4f && num <= 0.6f)
		{
			num = NormalizeValue(num, 0.4f, 0.6f);
			return Vector3.Lerp(startPosition - 0.45000002f * Vector3.up, endPosition + 0.45000002f * Vector3.up, num);
		}
		if (num >= 0.6f && num <= 0.7f)
		{
			num = NormalizeValue(num, 0.6f, 0.7f);
			return Vector3.Lerp(endPosition + 0.45000002f * Vector3.up, endPosition - 0.15f * Vector3.up, GetLerpEaseInOut(num));
		}
		if (num >= 0.7f && num <= 0.8f)
		{
			num = NormalizeValue(num, 0.6f, 0.7f);
			return Vector3.Lerp(endPosition - 0.15f * Vector3.up, endPosition, GetLerpEaseOut(num));
		}
		return endPosition;
	}

	public static float GetLerpLinear(float time, float maxTime)
	{
		return time / maxTime;
	}

	public static float GetLerpEaseIn(float time, float maxTime)
	{
		float num = time / maxTime;
		return 1f - Mathf.Cos(num * (float)Math.PI * 0.5f);
	}

	public static float GetLerpEaseIn(float perc)
	{
		return 1f - Mathf.Cos(perc * (float)Math.PI * 0.5f);
	}

	public static float GetLerpExponential(float time, float maxTime)
	{
		float num = time / maxTime;
		return num * num;
	}

	public static float GetLerpExponential(float perc)
	{
		return perc * perc;
	}

	public static float GetLerpEaseInOut(float time, float maxTime)
	{
		float num = time / maxTime;
		return num * num * (3f - 2f * num);
	}

	public static float GetLerpEaseInOut(float perc)
	{
		return perc * perc * (3f - 2f * perc);
	}

	public static float GetLerpSmootherInOut(float time, float maxTime)
	{
		float num = time / maxTime;
		return num * num * num * (num * (6f * num - 15f) + 10f);
	}
}
