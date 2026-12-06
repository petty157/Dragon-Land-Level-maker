using UnityEngine;

public class FeedDragonTweenPositionRelative : MonoBehaviour
{
	private void Start()
	{
		Vector3 to = base.transform.localPosition + Vector3.up * 50f;
		TweenPosition tweenPosition = base.gameObject.AddComponent<TweenPosition>();
		tweenPosition.from = base.transform.localPosition;
		tweenPosition.to = to;
		tweenPosition.duration = 0.5f;
		tweenPosition.worldSpace = false;
		tweenPosition.PlayForward();
	}
}
