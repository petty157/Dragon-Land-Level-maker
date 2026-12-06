using UnityEngine;

public class PopUpEffectNotEnoughGold : ViewController
{
	public GameObject ButtonVideoOn;

	public GameObject ButtonVideoOff;

	public GameObject ButtonGiftOn;

	public GameObject ButtonGiftOff;

	public GameObject ButtonFastOn;

	public GameObject ButtonFastOff;

	public GameObject VideoAdsLoadingObj;

	public UILabel LabelVideoOff;

	public UILabel LabelGiftOff;

	public UILabel LabelFastOff;

	public GameObject ShopIcon;

	public GameObject ShopIconWithBadge;

	private LevelData _levelCompleteGifts;

	private LevelData _levelCompleteVideos;

	private GameModeUserState _gameModeUserState;

	public OfferData.TransactionType Trigger { get; set; }

	public int ResourcesMissing { get; set; }

	public static PopUpEffectNotEnoughGold Create()
	{
		GameObject original = Resources.Load("Popups/PopupNotEnoughGold") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectNotEnoughGold component = gameObject.GetComponent<PopUpEffectNotEnoughGold>();
		component.Init();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpNoCoins);
		return component;
	}

	public override void Init()
	{
		base.Init();
		int asInt = GameData.Instance.GetGlobalGachaByKey("level_to_unlock_free_gacha").AsInt;
		_levelCompleteGifts = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, asInt);
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (videoAdsData != null)
		{
			int minLevelIdResourceRequired = videoAdsData.MinLevelIdResourceRequired;
			_levelCompleteVideos = GameData.Instance.GetAnyLevelById(GAMEMODE.EPISODE, minLevelIdResourceRequired);
		}
		_gameModeUserState = UserState.Instance.GetGameModeUserState(GAMEMODE.MICRO_SERIES);
		ShowGachaButton();
		ShowVideoButton();
		ShowFastButton();
		ShowShopBadge();
	}

	private void ShowShopBadge()
	{
		ShopIcon.SetActive(!GameData.Instance.IsGoldIAPOfferActive());
		ShopIconWithBadge.SetActive(GameData.Instance.IsGoldIAPOfferActive());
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

	private void ShowVideoButton()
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

	public void OpenShop()
	{
		EventTrackerHelper.NoMoreGoldPopupClose("Store", Trigger.ToString(), ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenShopGold();
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
	}

	public void OpenGacha()
	{
		EventTrackerHelper.NoMoreGoldPopupClose("Gacha", Trigger.ToString(), ResourcesMissing);
		NodemapScenesController.Instance.commonElementsObj.OpenGachaMain("not_enough_gold_popup");
	}

	public void OpenFastTrack()
	{
		EventTrackerHelper.NoMoreGoldPopupClose("QuickPlay", Trigger.ToString(), ResourcesMissing);
		NodemapScenesController.Instance.OpenMode(GAMEMODE.MICRO_SERIES, ButtonFastOn.transform);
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

	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		EventTrackerHelper.NoMoreGoldPopupClose("VideoAds", Trigger.ToString(), ResourcesMissing);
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
		EventTrackerHelper.NoMoreGoldPopupClose("Close_popup", Trigger.ToString(), ResourcesMissing);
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
