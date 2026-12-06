using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TweenPosition))]
public class TweenRelativePosition : MonoBehaviour
{
	[HideInInspector]
	public UIWidget from;

	[HideInInspector]
	public UIWidget to;

	[HideInInspector]
	public UITweener.Style style;

	[HideInInspector]
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	[HideInInspector]
	public float duration = 0.2f;

	[HideInInspector]
	public float delay;

	[HideInInspector]
	public int tweenGroup;

	[HideInInspector]
	public bool ignoreTimeScale = true;

	[HideInInspector]
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	private TweenPosition twp;

	private void Start()
	{
		SetInfo();
	}

	private void OnEnable()
	{
		SetInfo();
	}

	public void SetInfo()
	{
		twp = base.gameObject.GetComponent<TweenPosition>();
		if (from != null)
		{
			twp.from = from.transform.localPosition;
		}
		if (to != null)
		{
			twp.to = to.transform.localPosition;
		}
		twp.animationCurve = animationCurve;
		twp.style = style;
		twp.ignoreTimeScale = ignoreTimeScale;
		twp.tweenGroup = tweenGroup;
		twp.duration = duration;
		twp.delay = delay;
		twp.onFinished = onFinished;
	}
}
