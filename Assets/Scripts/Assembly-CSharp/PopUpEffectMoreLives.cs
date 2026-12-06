using UnityEngine;

public class PopUpEffectMoreLives : ViewController
{
	public UILabel LabelHearth;

	public UILabel buttonSendLiveFacebook;

	public UIButton watchVideo;

	public GameObject loadingSprite;

	public AddMoreLivesController addMoreLives;

	private bool _canAskFriends;

	public GameObject facebookButton;

	public static PopUpEffectMoreLives Create()
	{
		GameObject original = Resources.Load("Popups/PopupMoreLives") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectMoreLives component = gameObject.GetComponent<PopUpEffectMoreLives>();
		component.Init();
		return component;
	}

	private void Start()
	{
		if (UserState.Instance.GivenFacebookGift)
		{
			_canAskFriends = true;
		}
	}

	private void OnEnable()
	{
		SetupFacebookLabel(buttonSendLiveFacebook);
		facebookButton.SetActive(ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled);
	}

	private static void SetupFacebookLabel(UILabel label)
	{
		if (!(label == null))
		{
			if (!HttpConnectionManager.Instance.FacebookIsConnected())
			{
				label.SetKey("tid_popup_connect_facebook");
			}
			else
			{
				label.SetKey("tid_popup_no_lives_ask_upper");
			}
		}
	}

	private void Update()
	{
		LabelHearth.SetText("x" + UserState.Instance.Lives);
	}

	public void OnOpenFacebook()
	{
		bool facebookIsConnected = HttpConnectionManager.Instance.FacebookIsConnected();
		string text = ((!facebookIsConnected) ? "tid_fb_facebook_login" : "tid_fb_asking_lives");
		if (UIController.Instance.ShowSpin(text, GameData.Instance.GetGlobalByKey("facebook_block_timeout").AsInt, delegate
		{
			if (facebookIsConnected)
			{
				OnCancelSend();
			}
			else
			{
				OnLoginError();
			}
		}))
		{
			if (facebookIsConnected)
			{
				OnOpenFacebookPopUp();
				return;
			}
			EventTrackerHelper.LinkExternalPlatform("more_lives_popup", "facebook");
			HttpConnectionManager.Instance.FacebookLogin(onOpenFacebookPopUpSuccessLogin);
		}
	}

	private void onOpenFacebookPopUpSuccessLogin()
	{
		if (!(this == null))
		{
			if (HttpConnectionManager.Instance.FacebookIsConnected())
			{
				OnLoginSuccess();
				OnOpenFacebookPopUp();
			}
			else
			{
				OnLoginError();
			}
		}
	}

	private void OnOpenFacebookPopUp()
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			buttonSendLiveFacebook.SetKey("tid_popup_no_lives_ask_upper");
		}
		if (_canAskFriends)
		{
			UIController.Instance.ShowTopBlockScreen();
			HttpConnectionManager.Instance.OpenPopUpFacebookAskLives(OnSuccessSend, OnCancelSend);
		}
		else if (UserState.Instance.GivenFacebookGift)
		{
			_canAskFriends = true;
		}
	}

	public void OnOpenVideoAd()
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
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	private void OnSuccessSend()
	{
		CreateParticle("tid_particle_request_sent");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		OnClose();
	}

	private void OnCancelSend()
	{
		CreateParticle("tid_facebook_popup_cancel");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		OnClose();
	}

	private void OnLoginError()
	{
		CreateParticle("tid_login_fb_canceled");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	private void OnLoginSuccess()
	{
		addMoreLives.Initialize();
		CreateParticle("tid_login_fb_success");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	private void CreateParticle(string text)
	{
		if (this == null)
		{
			return;
		}
		GameObject gameObject = Object.Instantiate(Resources.Load("PanelParticleText"), base.transform.position, Quaternion.identity) as GameObject;
		if (gameObject != null && gameObject.transform.childCount > 0)
		{
			UILabel componentInChildren = gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>();
			if ((bool)componentInChildren)
			{
				componentInChildren.SetKey(text);
			}
		}
	}

	public override void OnClose()
	{
		HttpConnectionManager.Instance.UnregisterSocialEvent(OnSuccessSend, OnCancelSend);
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
		base.OnClose();
	}

	public void ShowVideoAddMessage()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsEnabled())
		{
			VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
			if (!UserState.Instance.LevelHasBeenCompleted(videoAdsData.MinLevelIdLivesRequired))
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelNotCompleted);
			}
			else if (UserState.Instance.Lives >= videoAdsData.MinLiveRequired)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdLevelMaxHearts);
			}
			else
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdNotAvailable);
			}
		}
		else
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdNotAvailable);
		}
	}
}
