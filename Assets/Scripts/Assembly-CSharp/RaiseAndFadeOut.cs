using UnityEngine;

public class RaiseAndFadeOut : MonoBehaviour
{
	private const float kAnimTime = 2f;

	public float WaitTime = 0.5f;

	private Vector3 _startPosition;

	private UILabel _label;

	private void Start()
	{
		_startPosition = base.transform.position;
	}

	private void OnEnable()
	{
		if (_label == null)
		{
			_label = GetComponent<UILabel>();
		}
		_label.alpha = 0f;
		Invoke("RaiseTextAndFadeOut", WaitTime);
	}

	private void RaiseTextAndFadeOut()
	{
		base.transform.position = _startPosition;
		iTween.MoveTo(base.gameObject, iTween.Hash("position", _startPosition + Vector3.up * 0.00075f * PrototypeHelper.GetUIRoot(base.transform).manualHeight, "time", 2f, "easetype", "easeOutCubic", "oncomplete", "OnDisable", "oncompletetarget", base.gameObject));
		TweenAlpha.Begin(base.gameObject, 2f, 0f).from = 1f;
	}

	private void OnDisable()
	{
		base.gameObject.SetActive(false);
	}
}
