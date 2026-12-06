using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Login;
using UnityEngine;

public class DebugShowPopups : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugShowPopups(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Customer support Popup", Color.white, PushCustommerSupport));
		_buttons.Add(new DebugButtonInfo("Rate Popup", Color.white, PushPopupRate));
		_buttons.Add(new DebugButtonInfo("Upgrade Popup", Color.white, PushPopupUpgrade));
		_buttons.Add(new DebugButtonInfo("ForceUpgrade Popup", Color.white, PushPopupForceUpgrade));
		_buttons.Add(new DebugButtonInfo("No Connection Popup", Color.white, PushNoConnection));
		_buttons.Add(new DebugButtonInfo("No Connection Multiplayer Popup", Color.white, PushNoConnectionMultiplayer));
		_buttons.Add(new DebugButtonInfo("No Connection To Server Popup", Color.white, PushNoConnectionToServer));
		_buttons.Add(new DebugButtonInfo("No Connection Clock Change Popup", Color.white, PushNoConnectionClockChange));
		_buttons.Add(new DebugButtonInfo("Multiplayer Room Is Full Popup", Color.white, PushMultiplayerRoomIsFull));
		_buttons.Add(new DebugButtonInfo("Multiplayer Master Has Disconnected Popup", Color.white, PushMultiplayerMasterHasDisconnected));
		_buttons.Add(new DebugButtonInfo("Tournament Finished Popup", Color.white, PushTournamentFinished));
		_buttons.Add(new DebugButtonInfo("Shop Failed Popup", Color.white, PushShopFailed));
		_buttons.Add(new DebugButtonInfo("Server Maitenance Popup", Color.white, PushServerMaitenance));
		_buttons.Add(new DebugButtonInfo("Not Enough Disk Space Popup", Color.white, PushNotEnoughDiskSpace));
		_buttons.Add(new DebugButtonInfo("No Connection VideoAd Popup", Color.white, PushNoConnectionVideoAd));
		_buttons.Add(new DebugButtonInfo("RankingCampaign Popup", Color.white, PushRankingCampaign));
		_buttons.Add(new DebugButtonInfo("Deactivate Multiplayer Popup", Color.white, PushDeactivateMultiplayer));
		_buttons.Add(new DebugButtonInfo("Deactivate Ranking Popup", Color.white, PushDeactivateRanking));
		_buttons.Add(new DebugButtonInfo("Video Ad Shop Info Popup", Color.white, PushVideoAdInfo));
		_buttons.Add(new DebugButtonInfo("Customer Support Failed Popup", Color.white, PushCustomerSupportFailed));
		_buttons.Add(new DebugButtonInfo("GC/GPS 1", Color.white, PushServices1));
		_buttons.Add(new DebugButtonInfo("GC/GPS 2", Color.white, PushServices2));
		_buttons.Add(new DebugButtonInfo("GC/GPS 3", Color.white, PushServices3));
		_buttons.Add(new DebugButtonInfo("GC/GPS Already Linked", Color.white, PushServices4));
		_buttons.Add(new DebugButtonInfo("Android close game", Color.white, PushAndroidClose));
		_buttons.Add(new DebugButtonInfo("Downloading dragon", Color.white, PushDownloadingDragon));
		_buttons.Add(new DebugButtonInfo("Downloading dragon failed", Color.white, PushDownloadingDragonFailed));
		_buttons.Add(new DebugButtonInfo("Downloading level", Color.white, PushDownloadingLevel));
		_buttons.Add(new DebugButtonInfo("Downloading level failed", Color.white, PushDownloadingDLevelFailed));
		_buttons.Add(new DebugButtonInfo("No Lives Watch VideoAd", Color.white, PushNoLivesWatchVideoAd));
		_buttons.Add(new DebugButtonInfo("No Level to watch videos", Color.white, PushNoLevelVideoAd));
		_buttons.Add(new DebugButtonInfo("Too much lives to watch videos", Color.white, PushTooLivesVideoAd));
		_buttons.Add(new DebugButtonInfo("Videos not available", Color.white, PushNotAvailableVideoAd));
		_buttons.Add(new DebugButtonInfo("Welcome Back popup", Color.white, PushWelcomeBack));
		_buttons.Add(new DebugButtonInfo("VideoAdOfferWall popup", Color.white, PushVideoAdOfferWall));
		_buttons.Add(new DebugButtonInfo("Daily Bonus popup", Color.white, PushDailyBonus));
		_buttons.Add(new DebugButtonInfo("Close Top popup", Color.white, CloseTopPopup));
	}

	public override void OnDestroy()
	{
	}

	public override void Start()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private void PushServices1(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPlatformServicePopup(LinkConfirmType.LinkedToLinked);
	}

	private void PushServices2(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPlatformServicePopup(LinkConfirmType.LinkedToLoose);
	}

	private void PushServices3(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPlatformServicePopup(LinkConfirmType.LooseToLinked);
	}

	private void PushServices4(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPopupExternalPlatformAlreadyLinkedAccount();
	}

	private void PushAndroidClose(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.CLOSE_APP);
	}

	private void PushDownloadingDragon(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON);
	}

	private void PushDownloadingDragonFailed(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED);
	}

	private void PushDownloadingLevel(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL);
	}

	private void PushDownloadingDLevelFailed(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED);
	}

	private void PushNoConnection(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnection);
	}

	private void PushNoConnectionMultiplayer(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer);
	}

	private void PushNoConnectionToServer(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionToServer);
	}

	private void PushCustomerSupportFailed(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.CustomerSupportFailed);
	}

	private void PushNoConnectionClockChange(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionClockChange);
	}

	private void PushMultiplayerRoomIsFull(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MultiplayerRoomIsFull);
	}

	private void PushMultiplayerMasterHasDisconnected(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MultiplayerMasterHasDisconnected);
	}

	private void PushTournamentFinished(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.TournamentFinished);
	}

	private void PushShopFailed(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ShopFailed);
	}

	private void PushServerMaitenance(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.ServerMaitenance);
	}

	private void PushNotEnoughDiskSpace(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NotEnoughDiskSpace);
	}

	private void PushNoConnectionVideoAd(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionVideoAd);
	}

	private void PushRankingCampaign(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.RankingCampaign);
	}

	private void PushDeactivateMultiplayer(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateMultiplayer);
	}

	private void PushDeactivateRanking(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateRanking);
	}

	private void PushVideoAdInfo(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdShopInfo);
	}

	private void PushCustommerSupport(DebugButtonInfo buttonInfo)
	{
		if (UIController.Instance != null)
		{
			PopUpEffectCustomerSupport popUpEffectCustomerSupport = (PopUpEffectCustomerSupport)UIController.Instance.Push(POPUP_TYPE.FORCE_CUSTOMER_SUPPORT);
			if (popUpEffectCustomerSupport != null)
			{
				popUpEffectCustomerSupport.SetInfo(HttpConnectionManager.Instance.UserId.ToString(), false);
			}
		}
	}

	private void PushPopupRate(DebugButtonInfo buttonInfo)
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP);
		popupRateController.SetMode(PopupRateController.Mode.Normal);
	}

	private void PushPopupForceUpgrade(DebugButtonInfo buttonInfo)
	{
		if (UIController.Instance != null)
		{
			PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE);
			if (popupForceUpgrade != null)
			{
				AttrDic attrDic = new AttrDic();
				attrDic.SetValue("c", 5);
				AttrDic attrDic2 = new AttrDic();
				attrDic2.Set("reward", attrDic);
				AttrDic attrDic3 = new AttrDic();
				attrDic3.Set("user_data", attrDic2);
				popupForceUpgrade.SetUpgrade(true, HttpConnectionManager.Instance.UserId.ToString(), attrDic3);
			}
		}
	}

	private void PushPopupUpgrade(DebugButtonInfo buttonInfo)
	{
		if (UIController.Instance != null)
		{
			PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE);
			if (popupForceUpgrade != null)
			{
				popupForceUpgrade.SetUpgrade(false, HttpConnectionManager.Instance.UserId.ToString());
			}
		}
	}

	private void PushNoLivesWatchVideoAd(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpNoLivesWatchVideo();
	}

	private void PushNoLevelVideoAd(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelNotCompleted);
	}

	private void PushTooLivesVideoAd(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelMaxHearts);
	}

	private void PushNotAvailableVideoAd(DebugButtonInfo buttonInfo)
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdNotAvailable);
	}

	private void PushWelcomeBack(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.WELCOME_BACK_PACK);
	}

	private void PushVideoAdOfferWall(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL);
	}

	private void PushDailyBonus(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.DAILY_BONUS);
	}

	private void CloseTopPopup(DebugButtonInfo buttonInfo)
	{
		if (UIController.IsValid)
		{
			UIController.Instance.Pop();
		}
	}
}
