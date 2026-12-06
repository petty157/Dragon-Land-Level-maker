using UnityEngine;

public class PopUpEffectNotEnoughItems : ViewController
{
	public GameObject ButtonVideoOn;

	public GameObject ButtonVideoOff;

	public GameObject ButtonGiftOn;

	public GameObject ButtonGiftOff;

	public GameObject ButtonFastOn;

	public GameObject ButtonFastOff;

	public GameObject VideoAdsLoadingObj;

	public UILabel LabelVideo;

	public UILabel LabelVideoOn;

	public UILabel LabelVideoOff;

	public UILabel LabelGiftOff;

	public UILabel LabelFastOff;

	public GameObject ShopIcon;

	public GameObject ShopIconWithBadge;

	private LevelData _levelCompleteGifts;

	private LevelData _levelCompleteVideos;

	private GameModeUserState _gameModeUserState;

	private bool _isOfferWallActivated;

	public OfferData.TransactionType Trigger { get; set; }

	public int ResourcesMissing { get; set; }

	public static PopUpEffectNotEnoughItems Create()
	{
		GameObject original = Resources.Load("Popups/PopupNotEnough") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectNotEnoughItems component = gameObject.GetComponent<PopUpEffectNotEnoughItems>();
		component.Init();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpNotEnoughItem);
		return component;
	}

	public override void Init()
	{
		base.Init();
		ShopIcon.SetActive(!GameData.Instance.IsGemsIAPOfferActive());
		ShopIconWithBadge.SetActive(GameData.Instance.IsGemsIAPOfferActive());
		int asInt = GameData.Instance.GetGlobalGachaByKey("level_to_unlock_free_gacha").AsInt;
		_levelCompleteGifts = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, asInt);
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (videoAdsData != null)
		{
			int minLevelIdResourceRequired = videoAdsData.MinLevelIdResourceRequired;
			_levelCompleteVideos = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, minLevelIdResourceRequired);
		}
		_isOfferWallActivated = GameData.Instance.IsOfferWallEnabled();
		_gameModeUserState = UserState.Instance.GetGameModeUserState(GAMEMODE.MICRO_SERIES);
		ShowGachaButton();
		ShowVideoButton();
		ShowFastButton();
		ShowShopBadge();
	}

	private void ShowShopBadge()
	{
		ShopIcon.SetActive(!GameData.Instance.IsGemsIAPOfferActive());
		ShopIconWithBadge.SetActive(GameData.Instance.IsGemsIAPOfferActive());
	}

	private void ShowGachaButton()
	{
		if (UserState.Instance.FreeGachaIsUnlocked)
		{
			if (UserState.Instance.FreeGachaAvailable)
			{
				ButtonGiftOn.SetActive(true);
				ButtonGiftOff.SetActive(false);
				return;
			}
			ButtonGiftOn.SetActive(false);
			ButtonGiftOff.SetActive(true);
			LabelGiftOff.SetKey("tid_gatcha_cooldown_free__gift", false, PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.FreeGachaAvailableTimeLeft));
		}
		else
		{
			ButtonGiftOn.SetActive(false);
			ButtonGiftOff.SetActive(true);
			LabelGiftOff.SetKey("tid_popup_not_enought_complete", false, _levelCompleteGifts.lvlworld.ToString(), _levelCompleteGifts.NodeId.ToString());
		}
	}

	private void ShowVideoButton()
	{
		if (_isOfferWallActivated)
		{
			ButtonVideoOn.SetActive(true);
			ButtonVideoOff.SetActive(false);
			LabelVideo.SetKey("tid_popup_wall_offer_title");
			LabelVideoOn.SetKey("tid_videoadcard_offerwall_button");
		}
		else if (ServiceLocator.Instance.VideoAdMgr.IsEnabled() && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)
		{
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				ButtonVideoOn.SetActive(true);
				ButtonVideoOff.SetActive(false);
				LabelVideo.SetKey("tid_nodemap_videoads");
				LabelVideoOn.SetKey("tid_nodemap_videoads");
			}
			else
			{
				ButtonVideoOn.SetActive(false);
				ButtonVideoOff.SetActive(true);
				LabelVideoOff.SetKey("tid_gatcha_cooldown_free__gift", false, PrototypeHelper.FormatTimeHourMinSec(ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft()));
			}
		}
		else
		{
			ButtonVideoOn.SetActive(false);
			ButtonVideoOff.SetActive(true);
			LabelVideoOff.SetKey("tid_popup_not_enought_complete", false, _levelCompleteVideos.lvlworld.ToString(), _levelCompleteVideos.NodeId.ToString());
		}
	}

	private void ShowFastButton()
	{
		if (_gameModeUserState.IsUnlocked && UserState.Instance.Lives > 0)
		{
			ButtonFastOn.SetActive(true);
			ButtonFastOff.SetActive(false);
			return;
		}
		ButtonFastOn.SetActive(false);
		ButtonFastOff.SetActive(true);
		if (!_gameModeUserState.IsUnlocked)
		{
			LabelFastOff.SetKey("tid_popup_not_enought_complete", false, _levelCompleteVideos.lvlworld.ToString(), _levelCompleteVideos.NodeId.ToString());
		}
		else
		{
			LabelFastOff.SetKey("tid_initScreen_title_MP_MICRO_SERIES", false, _levelCompleteVideos.lvlworld.ToString(), _levelCompleteVideos.NodeId.ToString());
		}
	}

	public void OpenShop()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("Store", Trigger.ToString(), ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenShopGems();
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
	}

	public void OpenGacha()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("Gacha", Trigger.ToString(), ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenGachaMain("not_enough_gems_popup");
	}

	public void OpenFastTrack()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("QuickPlay", Trigger.ToString(), ResourcesMissing);
		NodemapScenesController.Instance.OpenMode(GAMEMODE.MICRO_SERIES, ButtonFastOn.transform);
	}

	public void OnVideoAdPressed()
	{
		if (_isOfferWallActivated)
		{
			PopupWatchVideoAdOrOfferWall popupWatchVideoAdOrOfferWall = (PopupWatchVideoAdOrOfferWall)UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL);
			popupWatchVideoAdOrOfferWall.Source = "not_enough_gems_popup";
			EventTrackerHelper.NoMoreGemsPopupClose("FreeGems", Trigger.ToString(), ResourcesMissing);
		}
		else if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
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
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		EventTrackerHelper.NoMoreGemsPopupClose("VideoAds", Trigger.ToString(), ResourcesMissing);
		OnClose();
	}

	private void ShowPrepareVideoAd()
	{
		UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	private void UnlockElement(bool enabled)
	{
		updateColliders(enabled, ButtonVideoOn.transform);
		VideoAdsLoadingObj.SetActive(!enabled);
	}

	public void OnPressCloseButton()
	{
		EventTrackerHelper.NoMoreGemsPopupClose("Close_popup", Trigger.ToString(), ResourcesMissing);
		OnClose();
	}

	public override void OnClose()
	{
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	private void LateUpdate()
	{
		ShowGachaButton();
		ShowVideoButton();
		ShowFastButton();
		ShowShopBadge();
	}
}
