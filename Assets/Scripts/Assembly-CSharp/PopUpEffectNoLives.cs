using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PopUpEffectNoLives : ViewController
{
	public UIButton buttonGetLives;

	public UILabel timeForNextLive;

	public UILabel ShopLivesButtonText;

	public UILabel LabelHearth;

	public UnityEngine.Object particleUnlock;

	public UILabel buttonSendLiveFacebook;

	public UIButton watchVideo;

	public GameObject loadingSprite;

	public AddMoreLivesController addMoreLives;

	public Action BackButtonAction;

	public GameObject facebookButton;

	private bool _canAskFriends;

	private int _priceForAllLives;

	public static PopUpEffectNoLives Create()
	{
		GameObject original = Resources.Load("Popups/PopupNoLives") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopUpEffectNoLives component = gameObject.GetComponent<PopUpEffectNoLives>();
		component.Init();
		UIController.Instance.RegisterBackButtonToUIController();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpNoLives);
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
		_priceForAllLives = (int)GameData.Instance.GetGlobalSettingsByKey("refill_in_gems");
		ShopLivesButtonText.SetKey("tid_booster_message", false, "GetLives", _priceForAllLives.ToString());
		SetupFacebookLabel(buttonSendLiveFacebook);
		MasterAudio.PlaySoundAndForget("EFErrorMessage");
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
		timeForNextLive.SetText(PrototypeHelper.FormatTimeMinSecWithLetters(UserState.Instance.GetNextLifeTimeLeft()));
	}

	private IEnumerator ShowRefillLives(int lives)
	{
		for (int i = lives + 1; i <= UserState.Instance.MaxLivesToRegenerate; i++)
		{
			yield return new WaitForSeconds(0.1f);
			LabelHearth.SetText("x" + i);
		}
		GameObject particle = UnityEngine.Object.Instantiate(particleUnlock) as GameObject;
		particle.transform.parent = LabelHearth.transform;
		particle.transform.localPosition = new Vector3(0f, 0f, -50f);
		particle.transform.localScale = new Vector3(1f, 1f, 1f);
		particle.transform.localRotation = Quaternion.identity;
		particle.transform.ChangeLayerAndChildrens(LabelHearth.gameObject.layer);
	}

	private static IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
	}

	public void onclickButton()
	{
		if (UserState.Instance.Gems >= _priceForAllLives)
		{
			SetActiveButtons(false);
			int lives = UserState.Instance.Lives;
			StartCoroutine(ShowRefillLives(lives));
			UserState.Instance.GetFullLives(_priceForAllLives, "PopupOpen", "NotEnoughLifes");
			MasterAudio.PlaySoundAndForget("EFBuyGems");
			StartCoroutine(WaitAndDoAction(2.5f, delegate
			{
				OnClose();
			}));
		}
		else if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.LIVES_POPUP))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
			PopupFlashOffer.Instance.GemsMissing = _priceForAllLives - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.LIVES_POPUP;
		}
		else if (NodemapScenesController.Instance == null && InAppPurchaseHelper.IAPLoaded())
		{
			UIController.Instance.Push(POPUP_TYPE.INGAME_SHOP);
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.LIVES_POPUP, _priceForAllLives);
		}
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
			EventTrackerHelper.LinkExternalPlatform("not_enough_lives_popup", "facebook");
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

	private void OnLoginSuccess()
	{
		addMoreLives.Initialize();
		CreateParticle("tid_login_fb_success");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	private void OnLoginError()
	{
		CreateParticle("tid_login_fb_canceled");
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
	}

	private void CreateParticle(string text)
	{
		if (this == null)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelParticleText"), base.transform.position, Quaternion.identity) as GameObject;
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
		UIController.Instance.UnLockBackButton();
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.HideSpin();
		if (BackButtonAction != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(BackButtonAction);
		}
		HttpConnectionManager.Instance.UnregisterSocialEvent(OnSuccessSend, OnCancelSend);
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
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
