using UnityEngine;

public class TutorialArrowToButton : MonoBehaviour
{
	private const float offsetValue = 0.0002f;

	private Vector3 _initialLocalScale;

	public UILabel hold;

	private Vector3 _startPosition;

	private Vector3 _endPosition;

	public GameObject Target;

	private void Start()
	{
		_initialLocalScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
	}

	public void StartAnimations()
	{
		base.transform.localScale = _initialLocalScale;
		_startPosition = ((!Target) ? base.transform.position : Target.transform.position);
		UIRoot uIRoot = PrototypeHelper.GetUIRoot(base.transform);
		_endPosition = _startPosition + (Vector3.up * uIRoot.manualHeight - Vector3.right * uIRoot.manualWidth) * 0.0002f;
		base.transform.position = _startPosition;
		AnimationLoop();
		if ((bool)hold)
		{
			hold.gameObject.SetActive(true);
		}
	}

	public void StopHold()
	{
		if ((bool)hold)
		{
			hold.gameObject.SetActive(false);
		}
	}

	private void AnimationLoop()
	{
		iTween.MoveTo(base.gameObject, iTween.Hash("position", _endPosition, "time", 0.3f, "easetype", "easeOutQuad"));
		iTween.MoveTo(base.gameObject, iTween.Hash("position", _startPosition, "time", 0.3f, "delay", 0.3f, "easetype", "easeInQuad", "oncomplete", "AnimationLoop", "oncompletetarget", base.gameObject));
	}
}
