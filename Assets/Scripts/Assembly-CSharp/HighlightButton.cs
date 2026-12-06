using System.Collections;
using UnityEngine;

public class HighlightButton : MonoBehaviour
{
	private bool _highlighting;

	private Vector3 _baseScale;

	private int _highlightingIndex;

	private void Start()
	{
		_baseScale = base.transform.localScale;
	}

	public void HighLight()
	{
		base.transform.localScale = _baseScale;
		_highlighting = true;
		StartCoroutine(HighlightRoutine(0.5f));
	}

	public void HightLightGlide()
	{
		base.transform.localScale = _baseScale;
		_highlighting = true;
		StartCoroutine(HighlightRoutineGlide(0.5f));
	}

	public void StopHighLight()
	{
		base.transform.localScale = _baseScale;
		_highlighting = false;
	}

	private IEnumerator HighlightRoutine(float delay)
	{
		int index = ++_highlightingIndex;
		yield return new WaitForSeconds(delay);
		if (index == _highlightingIndex && _highlighting)
		{
			iTween.Stop(base.gameObject);
			iTween.ScaleBy(base.gameObject, iTween.Hash("name", "FakeJoystickUp", "amount", Vector3.one * 1.5f, "time", 0.3f));
			iTween.ScaleBy(base.gameObject, iTween.Hash("name", "FakeJoystickDown", "amount", Vector3.one * (2f / 3f), "time", 0.3f, "delay", 0.3f));
			StartCoroutine(HighlightRoutine(0.8f));
		}
	}

	private IEnumerator HighlightRoutineGlide(float delay)
	{
		yield return new WaitForSeconds(delay);
		iTween.Stop(base.gameObject);
		iTween.ScaleBy(base.gameObject, iTween.Hash("name", "FakeJoystickUp", "amount", Vector3.one * 1.5f, "time", 0.3f, "oncomplete", "RestoreScale", "oncompletetarget", base.gameObject));
	}

	private void RestoreScale()
	{
		iTween.Stop(base.gameObject);
		iTween.ScaleBy(base.gameObject, iTween.Hash("name", "FakeJoystickDown", "amount", Vector3.one * (2f / 3f), "time", 0.3f, "delay", 2f, "oncomplete", "Scale", "oncompletetarget", base.gameObject, "ignoretimescale", true));
	}

	private void Scale()
	{
		iTween.Stop(base.gameObject);
		if (_highlighting)
		{
			iTween.ScaleBy(base.gameObject, iTween.Hash("name", "FakeJoystickUp", "amount", Vector3.one * 1.5f, "time", 0.3f, "delay", 1f, "oncomplete", "RestoreScale", "oncompletetarget", base.gameObject, "ignoretimescale", true));
		}
		else
		{
			base.transform.localScale = _baseScale;
		}
	}
}
