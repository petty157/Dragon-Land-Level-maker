using System.Collections;
using UnityEngine;

public class ConnectivityIconController : MonoBehaviour
{
	private enum IconState
	{
		Not_shown = 0,
		Off_shown = 1,
		On_shown = 2,
		Disappearing = 3
	}

	private const string wifiOnText = "ic-wifiOn";

	private const string wifiOffText = "ic-wifiOff";

	public UISprite wifiIcon;

	private float appearTime = 0.3f;

	private float waitToDisappear = 3f;

	private IconState state;

	public void WifiOn()
	{
		if (state != IconState.On_shown && state != IconState.Disappearing && state != IconState.Not_shown)
		{
			state = IconState.On_shown;
			wifiIcon.spriteName = "ic-wifiOn";
			StartCoroutine(WaitAndDisappearRight());
		}
	}

	private IEnumerator WaitAndDisappearRight()
	{
		yield return new WaitForSeconds(waitToDisappear);
		TweenPosition.Begin(wifiIcon.gameObject, appearTime, new Vector3(wifiIcon.transform.localPosition.x - 130f, wifiIcon.transform.localPosition.y, 0f));
		state = IconState.Not_shown;
	}

	public void WifiOff()
	{
		if (state != IconState.Off_shown)
		{
			wifiIcon.spriteName = "ic-wifiOff";
			if (state == IconState.Not_shown)
			{
				TweenPosition.Begin(wifiIcon.gameObject, appearTime, new Vector3(wifiIcon.transform.localPosition.x + 130f, wifiIcon.transform.localPosition.y, 0f));
			}
			state = IconState.Off_shown;
		}
	}
}
