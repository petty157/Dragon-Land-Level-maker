using System;
using UnityEngine;

public class PopUpEffectInformation : ViewController
{
	public enum TypeInformation
	{
		None = 0,
		NoConnection = 1,
		NoConnectionToServer = 2,
		NoConnectionClockChange = 3,
		NoConnectionMultiplayer = 4,
		DisconnectFromLobby = 5,
		MultiplayerInfo = 6,
		MessageCenterNews = 7,
		MultiplayerRoomIsFull = 8,
		MultiplayerMasterHasDisconnected = 9,
		TournamentFinished = 10,
		ServerMaitenance = 11,
		CustomerSupportFailed = 12,
		ShopFailed = 13,
		NotEnoughDiskSpace = 14,
		NoConnectionVideoAd = 15,
		RankingCampaign = 16,
		DeactivateRanking = 17,
		DeactivateMultiplayer = 18,
		VideoAdShopInfo = 19,
		VideoAdLevelMaxHearts = 20,
		VideoAdLevelNotCompleted = 21,
		VideoAdNotAvailable = 22,
		InAppDebugFail = 23,
		OfferWall = 24
	}

	public GameObject containerInformationLittle;

	public GameObject containerInformation;

	public UILabel informationLittle;

	public UILabel information;

	public UILabel textTitle;

	public GameObject closeButton;

	public GameObject retryButton;

	private TypeInformation _typeInformation;

	private Action _buttonCallback;

	private Action _closeCallback;

	public static PopUpEffectInformation Create()
	{
		GameObject original = Resources.Load("Popups/PopupInformation") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopUpEffectInformation component = gameObject.GetComponent<PopUpEffectInformation>();
		component.Init();
		return component;
	}

	public override bool CanBeClosed()
	{
		return closeButton.activeSelf;
	}

	public void SetInformation(TypeInformation info)
	{
		GameObject gameObject = containerInformation;
		UILabel uILabel = information;
		_typeInformation = info;
		TypeInformation typeInformation = _typeInformation;
		if (typeInformation == TypeInformation.NoConnection)
		{
			gameObject = containerInformationLittle;
			uILabel = informationLittle;
		}
		gameObject.SetActive(true);
		switch (_typeInformation)
		{
		case TypeInformation.NoConnection:
			textTitle.SetKey("NoConnectionTitle");
			uILabel.SetKey("NoConnection");
			closeButton.SetActive(false);
			retryButton.SetActive(true);
			break;
		case TypeInformation.NoConnectionMultiplayer:
		case TypeInformation.DisconnectFromLobby:
			UIController.Instance.HideSpin();
			textTitle.SetKey("tid_popupinformation_help");
			uILabel.SetKey("NoConnectionMultiplayer");
			break;
		case TypeInformation.NoConnectionToServer:
			Time.timeScale = 0f;
			textTitle.SetKey("tid_popup_sync_error_title");
			uILabel.SetKey("CannotConnectToServer");
			break;
		case TypeInformation.NoConnectionClockChange:
			Time.timeScale = 0f;
			textTitle.SetKey("tid_popup_sync_error_clock_change_title");
			uILabel.SetKey("tid_popup_sync_error_clock_change_desc");
			break;
		case TypeInformation.MultiplayerInfo:
			textTitle.SetKey("tid_popupinformation_help");
			uILabel.SetKey("tid_popupinformation_multiplayer_info");
			break;
		case TypeInformation.MessageCenterNews:
			textTitle.SetText(InboxMessageCenter.Instance.NewsMessage.element.newsSubjectExt);
			uILabel.SetText(InboxMessageCenter.Instance.NewsMessage.element.newsBodyExt);
			break;
		case TypeInformation.MultiplayerRoomIsFull:
			textTitle.SetKey("tid_information_title_room_is_full");
			uILabel.SetKey("tid_information_description_room_is_full");
			break;
		case TypeInformation.MultiplayerMasterHasDisconnected:
			textTitle.SetKey("tid_information_title_master_has_disconnected");
			uILabel.SetKey("tid_information_description_master_has_disconnected");
			break;
		case TypeInformation.TournamentFinished:
			textTitle.SetKey("tid_information_title_tournament_finished");
			uILabel.SetKey("tid_information_description_tournament_finished");
			break;
		case TypeInformation.ShopFailed:
			textTitle.SetKey("tid_information_title_shop_fail");
			uILabel.SetKey("tid_information_description_shop_fail");
			break;
		case TypeInformation.CustomerSupportFailed:
			textTitle.SetKey("tid_info_cannot_open_faq_title");
			uILabel.SetKey("tid_info_cannot_open_faq_description");
			break;
		case TypeInformation.ServerMaitenance:
			textTitle.SetKey("tid_information_title_server_maitenance");
			uILabel.SetKey("tid_information_description_server_maitenance");
			closeButton.SetActive(false);
			break;
		case TypeInformation.NotEnoughDiskSpace:
			textTitle.SetKey("tid_information_title_space_device");
			uILabel.SetKey("tid_information_description_space_device");
			break;
		case TypeInformation.NoConnectionVideoAd:
			textTitle.SetKey("tid_information_title_error_video_ad");
			uILabel.SetKey("tid_information_description_error_video_ad");
			break;
		case TypeInformation.RankingCampaign:
			textTitle.SetKey("tid_information_title_ranking_campaign");
			uILabel.SetKey("tid_information_description_ranking_campaign");
			break;
		case TypeInformation.DeactivateMultiplayer:
			textTitle.SetKey("tid_popup_info_deactivate_title");
			uILabel.SetKey("tid_popup_info_deactivate_mp_desc");
			break;
		case TypeInformation.DeactivateRanking:
			textTitle.SetKey("tid_popup_info_deactivate_title");
			uILabel.SetKey("tid_popup_info_deactivate_ranking_desc");
			break;
		case TypeInformation.VideoAdShopInfo:
			textTitle.SetKey("tid_popup_info_video_ad_shop_title");
			uILabel.SetKey("tid_popup_info_video_ad_shop_desc");
			break;
		case TypeInformation.VideoAdLevelMaxHearts:
			textTitle.SetKey("tid_info_message_videoad_all_hearts_title");
			uILabel.SetKey("tid_info_message_videoad_all_hearts_desc");
			break;
		case TypeInformation.VideoAdLevelNotCompleted:
			textTitle.SetKey("tid_info_message_videoad_nolevel_title");
			uILabel.SetKey("tid_info_message_videoad_nolevel_desc");
			break;
		case TypeInformation.VideoAdNotAvailable:
			textTitle.SetKey("tid_info_message_videoad_notavailable_title");
			uILabel.SetKey("tid_info_message_videoad_notavailable_desc");
			break;
		case TypeInformation.InAppDebugFail:
			textTitle.SetText("IN APP PURCHASE ERROR");
			uILabel.SetText("This is a popup just for DEBUG builds.\nThe in app purchase could not be completed due to Backend verification. It's a known problem that can happen when buying with Sandbox accounts. You can choose either to continue (with the inapp failing) closing the app or press Retry, which will complete without the backend verification.");
			break;
		case TypeInformation.OfferWall:
			textTitle.SetKey("tid_popupinfo_offerwall_title");
			uILabel.SetKey("tid_popupinfo_offerwall_desc");
			break;
		default:
			textTitle.SetKey("UnlockedShopTitle");
			uILabel.SetKey("UnlockedShop");
			break;
		}
	}

	public void SetButtonCallback(Action callback)
	{
		retryButton.SetActive(true);
		_buttonCallback = callback;
	}

	public void SetCloseCallback(Action callback)
	{
		_closeCallback = callback;
	}

	public override void OnClose()
	{
		if (_closeCallback != null)
		{
			_closeCallback();
		}
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	public override void Close()
	{
		EventLaterShowPopUpInformation(_typeInformation);
		base.Close();
	}

	public void EventLaterShowPopUpInformation(TypeInformation typeInformationLocal)
	{
		switch (typeInformationLocal)
		{
		case TypeInformation.NoConnectionMultiplayer:
			ServiceLocator.Instance.LoadInitScreen();
			break;
		case TypeInformation.NoConnectionToServer:
			Time.timeScale = 1f;
			ExternalPlatformPopupManager.Instance.CommandErrorConnection(false);
			break;
		case TypeInformation.NoConnectionClockChange:
			Time.timeScale = 1f;
			ExternalPlatformPopupManager.Instance.CommandErrorConnection(false);
			break;
		case TypeInformation.MultiplayerRoomIsFull:
			ServiceLocator.Instance.LoadInitScreen();
			break;
		case TypeInformation.MultiplayerMasterHasDisconnected:
			ServiceLocator.Instance.LoadInitScreen();
			break;
		case TypeInformation.ServerMaitenance:
			ServiceLocator.Instance.RestartApp();
			break;
		case TypeInformation.DisconnectFromLobby:
			GameData.Instance.GameMode = GAMEMODE.NONE;
			ServiceLocator.Instance.LoadInitScreen();
			break;
		case TypeInformation.MultiplayerInfo:
		case TypeInformation.MessageCenterNews:
		case TypeInformation.TournamentFinished:
			break;
		}
	}

	public void RetryConnection()
	{
		if (_typeInformation == TypeInformation.NoConnection && !HttpConnectionManager.Instance.IsLoggedIn)
		{
			HttpConnectionManager.Instance.Login();
		}
		else if (_buttonCallback != null)
		{
			_buttonCallback();
			base.OnClose();
		}
	}
}
