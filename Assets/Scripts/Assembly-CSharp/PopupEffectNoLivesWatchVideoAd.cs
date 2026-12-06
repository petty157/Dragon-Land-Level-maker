using UnityEngine;

public class PopupEffectNoLivesWatchVideoAd : ViewController
{
	public delegate void OnCloseDelegate(bool openedVideo);

	public UIButton watchVideo;

	public GameObject loadingSprite;

	private OnCloseDelegate _onCloseDelegate;

	public bool _openedVideo;

	public static PopupEffectNoLivesWatchVideoAd Create()
	{
		GameObject original = Resources.Load("Popups/PopupNoLivesWatchVideoAd") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupEffectNoLivesWatchVideoAd component = gameObject.GetComponent<PopupEffectNoLivesWatchVideoAd>();
		component.Init();
		return component;
	}

	public void SetOnCloseDelegate(OnCloseDelegate closeDelegate)
	{
		_onCloseDelegate = closeDelegate;
	}

	public void OnOpenVideoAd()
	{
		_openedVideo = true;
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			ShowVideoAd();
		}
		else
		{
			ShowPrepareVideoAd();
		}
	}

	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("LivesPlus");
		OnClose();
	}

	private void ShowPrepareVideoAd()
	{
		if (loadingSprite != null)
		{
			loadingSprite.SetActive(true);
		}
		if (watchVideo != null)
		{
			watchVideo.isEnabled = false;
		}
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	public override void OnClose()
	{
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
		base.OnClose();
		if (_onCloseDelegate != null)
		{
			_onCloseDelegate(_openedVideo);
		}
	}
}
