using System.Collections.Generic;
using UnityEngine;

public class PopupVideoAdReward : ViewController
{
	public UILabel AmountLabel;

	public GameObject LiveReward;

	public GameObject GemsReward;

	public GameObject GoldReward;

	public GameObject ClaimReward;

	public GameObject ClaimRewardAndWatch;

	public GameObject LoadingSprite;

	public UIButton WatchNextVideo;

	public GameObject RewardResourcesRoot;

	public GameObject GridVideoAds;

	public GameObject GiftVideoAdsPrefab;

	private int _maxSizeGrid = 200;

	private ResourceData _reward;

	private DLVideoAdManager.VideoAdSource _source;

	public static PopupVideoAdReward Create()
	{
		GameObject original = Resources.Load("Popups/PopupVideoAdReward") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupVideoAdReward component = gameObject.GetComponent<PopupVideoAdReward>();
		component.Init();
		return component;
	}

	public void SetReward(DLVideoAdManager.VideoAdSource source, ResourceData reward)
	{
		_reward = reward;
		_source = source;
		switch (source)
		{
		case DLVideoAdManager.VideoAdSource.RewardLive:
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives + 1))
			{
				ClaimRewardAndWatch.SetActive(true);
			}
			else
			{
				ClaimReward.SetActive(true);
			}
			break;
		case DLVideoAdManager.VideoAdSource.RewardResource:
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				ClaimRewardAndWatch.SetActive(true);
			}
			else
			{
				ClaimReward.SetActive(true);
			}
			break;
		}
		switch (_reward.TypeResource)
		{
		case GameResourcesManager.ResourceType.LIVES:
			LiveReward.SetActive(true);
			break;
		case GameResourcesManager.ResourceType.GEMS:
			GemsReward.SetActive(true);
			break;
		case GameResourcesManager.ResourceType.GOLD:
			GoldReward.SetActive(true);
			break;
		}
		if (AmountLabel != null)
		{
			AmountLabel.SetText("x" + PrototypeHelper.FormatValueWithPoints(_reward.Value));
		}
		if (source == DLVideoAdManager.VideoAdSource.RewardResource)
		{
			List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
			int indexRewardResource = UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
			for (int i = 0; i < rewardResources.Count; i++)
			{
				GameObject gameObject = NGUITools.AddChild(GridVideoAds, GiftVideoAdsPrefab);
				gameObject.SetActive(true);
				gameObject.GetComponent<VideoAdsGiftItemController>().Init(rewardResources[i], indexRewardResource > i, indexRewardResource == i);
			}
			int num = Mathf.Max(1, rewardResources.Count - 1);
			int num2 = _maxSizeGrid / num;
			UIGrid component = GridVideoAds.GetComponent<UIGrid>();
			component.cellWidth = num2;
			component.Reposition();
		}
		else
		{
			RewardResourcesRoot.SetActive(false);
		}
	}

	public override void OnClose()
	{
		DeliverReward();
		base.OnClose();
	}

	private void DeliverReward()
	{
		EventTrackerHelper.VideoAdRewardEarning(_reward.TypeResource, _reward.Value);
		UserState.Instance.AddResource(_reward, "VideoAds", string.Empty, true, true);
	}

	public void ClaimAndWatchNext()
	{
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
		switch (_source)
		{
		case DLVideoAdManager.VideoAdSource.RewardLive:
			ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("ClaimAndWatchLive");
			break;
		case DLVideoAdManager.VideoAdSource.RewardResource:
			ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("ClaimAndWatchResources");
			break;
		}
		OnClose();
	}

	private void ShowPrepareVideoAd()
	{
		if (LoadingSprite != null)
		{
			LoadingSprite.SetActive(true);
		}
		if (WatchNextVideo != null)
		{
			WatchNextVideo.isEnabled = false;
		}
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}
}
