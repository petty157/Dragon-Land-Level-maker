using System;
using System.Collections;
using UnityEngine;

public static class DLTweenHelper
{
	public static IEnumerator ChangeAlphaFromTo(UIWidget uiWidget, float duration, float alphaFrom, float alphaTo, Action onComplete = null)
	{
		uiWidget.alpha = alphaFrom;
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.alpha = Mathf.Lerp(alphaFrom, alphaTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
	}

	public static IEnumerator ChangeColorTo(UIWidget uiWidget, float duration, Color colorTo, Action onComplete = null)
	{
		Color colorFrom = uiWidget.color;
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.color = Color.Lerp(colorFrom, colorTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
	}

	public static IEnumerator ChangeColorFromTo(UIWidget uiWidget, float duration, Color colorFrom, Color colorTo, Action onComplete = null)
	{
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.color = Color.Lerp(colorFrom, colorTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
	}

	public static IEnumerator ChangeScaleTo(UIWidget uiWidget, float duration, Vector3 scaleTo, Action onComplete = null)
	{
		Vector3 scaleFrom = uiWidget.transform.localScale;
		float fTimer = 0f;
		while (fTimer < duration)
		{
			fTimer += Time.deltaTime;
			uiWidget.transform.localScale = Vector3.Lerp(scaleFrom, scaleTo, fTimer / duration);
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
	}

	public static IEnumerator ChangeScaleFromTo(UIWidget uiWidget, float scaleTime, Vector3 scaleFrom, Vector3 scaleTo, Action onComplete = null)
	{
		float fTimer = 0f;
		float midTime = scaleTime * 0.5f;
		bool canScale = true;
		while (canScale)
		{
			fTimer += Time.deltaTime;
			if (fTimer < midTime)
			{
				uiWidget.transform.localScale = Vector3.Lerp(scaleFrom, scaleTo, fTimer / scaleTime);
			}
			else if (fTimer > midTime && fTimer < scaleTime)
			{
				uiWidget.transform.localScale = Vector3.Lerp(scaleTo, scaleFrom, fTimer / scaleTime);
			}
			else if (fTimer > scaleTime)
			{
				fTimer = 0f;
				canScale = false;
			}
			yield return null;
		}
		if (onComplete != null)
		{
			onComplete();
		}
	}
}
