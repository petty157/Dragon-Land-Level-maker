using System.Collections.Generic;
using UnityEngine;

public class PopupWatchVideoAdOrOfferWall : ViewController
{
	public GameObject ButtonVideoOn;

	public GameObject ButtonVideoOff;

	public GameObject ButtonOfferWall;

	public GameObject GridVideoAds;

	public GameObject GiftVideoAdsPrefab;

	public GameObject VideoAdsLoadingObj;

	public GameObject OfferWallLoadingObj;

	public UILabel LabelVideoOff;

	private int _maxSizeGrid = 200;

	private LevelData _levelCompleteVideos;

	public string Source { get; set; }

	public static PopupWatchVideoAdOrOfferWall Create()
	{
		GameObject original = Resources.Load("Popups/PopupWatchVideoAdOrOfferWall") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupWatchVideoAdOrOfferWall component = gameObject.GetComponent<PopupWatchVideoAdOrOfferWall>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (videoAdsData != null)
		{
			int minLevelIdResourceRequired = videoAdsData.MinLevelIdResourceRequired;
			_levelCompleteVideos = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, minLevelIdResourceRequired);
		}
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(UnlockElementVideoAd);
		ServiceLocator.Instance.VideoAdMgr.RegisterOnOfferWallFinished(UnlockElementOfferWall);
		ShowVideoAdButton();
		ShowVideoAdRewards();
	}

	private void ShowVideoAdRewards()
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

	private void ShowVideoAdButton()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsEnabled() && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)
		{
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				ButtonVideoOn.SetActive(true);
				ButtonVideoOff.SetActive(false);
				return;
			}
			ButtonVideoOn.SetActive(false);
			ButtonVideoOff.SetActive(true);
			LabelVideoOff.SetKey("tid_gatcha_cooldown_free__gift", false, PrototypeHelper.FormatTimeHourMinSec(ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft()));
		}
		else
		{
			ButtonVideoOn.SetActive(false);
			ButtonVideoOff.SetActive(true);
			LabelVideoOff.SetKey("tid_popup_not_enought_complete", false, _levelCompleteVideos.lvlworld.ToString(), _levelCompleteVideos.NodeId.ToString());
		}
	}

	public void OnVideoAdPressed()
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

	public void OnWallOfferPressed()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsOfferWallAvailable())
		{
			ShowOfferWall();
		}
		else
		{
			ShowPrepareOfferWall();
		}
	}

	public void CloseButton()
	{
		EventTrackerHelper.FreeGemsPopupClose("Close_popup", Source);
		OnClose();
	}

	public override void OnClose()
	{
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnOfferWallAvailable(ShowOfferWall);
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(UnlockElementVideoAd);
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnOfferWallFinished(UnlockElementOfferWall);
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	public void ShowInfo()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.OfferWall);
	}

	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		EventTrackerHelper.FreeGemsPopupClose("VideoAds", Source);
		OnClose();
	}

	private void ShowPrepareVideoAd()
	{
		UnlockElementVideoAd(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	private void ShowOfferWall()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowOfferWall("NodemapIcon");
		EventTrackerHelper.FreeGemsPopupClose("OfferWall", Source);
		OnClose();
	}

	private void ShowPrepareOfferWall()
	{
		UnlockElementOfferWall(false);
		ServiceLocator.Instance.VideoAdMgr.RequestOfferWall();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnOfferWallAvailable(ShowOfferWall);
	}

	private void UnlockElementVideoAd(bool enabled = true)
	{
		updateColliders(enabled, ButtonVideoOn.transform);
		VideoAdsLoadingObj.SetActive(!enabled);
	}

	private void UnlockElementOfferWall(bool enabled = true)
	{
		updateColliders(enabled, ButtonOfferWall.transform);
		OfferWallLoadingObj.SetActive(!enabled);
	}

	private void LateUpdate()
	{
		ShowVideoAdButton();
	}
}
