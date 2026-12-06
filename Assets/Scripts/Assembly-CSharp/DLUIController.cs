using System;
using System.Collections;
using SocialPoint.AppEvents;
using UnityEngine;

public class DLUIController : UIController
{
	public static int GUILayer1;

	public static int GUILayer2;

	public static int GUILayer3;

	public static int GUILayer4;

	public static int GUILayer5;

	public static int GUILayer6;

	public static int GUILayer7;

	public static int GUILayer8;

	public static int GUILayer9;

	public static int GUILayer2Dynamic;

	public static int GUILayerScreenshot;

	private GameObject _spin;

	private bool _isWaitingToFinishAction;

	private Coroutine timeOutCoroutine;

	private void Awake()
	{
		GUILayer1 = LayerMask.NameToLayer("UI");
		GUILayer2 = LayerMask.NameToLayer("GUILevel2");
		GUILayer3 = LayerMask.NameToLayer("GUILevel3");
		GUILayer4 = LayerMask.NameToLayer("GUILevel4");
		GUILayer5 = LayerMask.NameToLayer("GUILevel5");
		GUILayer6 = LayerMask.NameToLayer("GUILevel6");
		GUILayer7 = LayerMask.NameToLayer("GUILevel7");
		GUILayer8 = LayerMask.NameToLayer("GUILevel8");
		GUILayer9 = LayerMask.NameToLayer("GUILevel9");
		GUILayerScreenshot = LayerMask.NameToLayer("GUIScreenShot");
		GUILayer2Dynamic = LayerMask.NameToLayer("GUILevel2Dynamic");
	}

	protected override ViewController CreateViewController(POPUP_TYPE aType)
	{
		ViewController result = null;
		switch (aType)
		{
		case POPUP_TYPE.EXTERNAL_PLATFORM:
			result = PopUpEffectGameCenter.Create();
			break;
		case POPUP_TYPE.EXTERNAL_PLATFORM_ALREADY_LINKED:
			result = PopUpEffectGameCenterAlreadyLinked.Create();
			break;
		case POPUP_TYPE.PLAY:
			result = PopUpEffectPlay.Create();
			break;
		case POPUP_TYPE.DEFEAT_BOSS:
			result = PopUpEffectDefeatBoss.Create();
			break;
		case POPUP_TYPE.NOT_ENOUGH:
			result = PopUpEffectNotEnoughItems.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_LEVEL:
			result = PopUpDownloading.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_LEVEL_FAILED:
			result = PopupDownloadingFailed.Create();
			break;
		case POPUP_TYPE.INFORMATION:
			result = PopUpEffectInformation.Create();
			break;
		case POPUP_TYPE.PAUSE:
			result = PopUpEffectPause.Create();
			break;
		case POPUP_TYPE.RESTART_CONFIRMATION:
			result = PopUpEffectConfirmation.Create();
			break;
		case POPUP_TYPE.NO_LIVES:
			result = PopUpEffectNoLives.Create();
			break;
		case POPUP_TYPE.NO_LIVES_WATCH_VIDEO:
			result = PopupEffectNoLivesWatchVideoAd.Create();
			break;
		case POPUP_TYPE.POPUP_MORE_LIVES:
			result = PopUpEffectMoreLives.Create();
			break;
		case POPUP_TYPE.RATE_POPUP:
			result = PopupRateController.Create();
			break;
		case POPUP_TYPE.COPPA_POPUP:
			result = PopupCoppaController.Create();
			break;
		case POPUP_TYPE.FORCE_UPGRADE:
			result = PopupForceUpgrade.Create();
			break;
		case POPUP_TYPE.SETTINGS:
			result = PopUpEffectSettings.Create();
			break;
		case POPUP_TYPE.INBOX_MESSAGE_CENTER:
			result = PopUpEffectInboxMessageCenter.Create();
			break;
		case POPUP_TYPE.ADD_FRIENDS:
			result = PopupAddFriend.Create();
			break;
		case POPUP_TYPE.CHANGE_NAME:
			result = PopUpChangeName.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_DRAGON:
			result = PopupDragonDownloading.Create();
			break;
		case POPUP_TYPE.DOWNLOADING_DRAGON_FAILED:
			result = PopupDragonDownloadingFailed.Create();
			break;
		case POPUP_TYPE.GACHA_REWARD_LIST:
			result = PopUpGachaRewardList.Create();
			break;
		case POPUP_TYPE.UPGRADE_YOUR_DRAGON:
			result = PopupUpgradeYourDragon.Create();
			break;
		case POPUP_TYPE.TOURNAMENT_INFO:
			result = PopupMPTournamentInfoController.Create();
			break;
		case POPUP_TYPE.NOT_ENOUGH_GOLD:
			result = PopUpEffectNotEnoughGold.Create();
			break;
		case POPUP_TYPE.GO_BUY_DRAGON:
			result = PopupGoBuyDragon.Create();
			break;
		case POPUP_TYPE.CAP_DRAGON:
			result = PopUpEffectDragonCap.Create();
			break;
		case POPUP_TYPE.FORCE_CUSTOMER_SUPPORT:
			result = PopUpEffectCustomerSupport.Create();
			break;
		case POPUP_TYPE.BACKEND_INFO:
			result = PopUpEffectCustomerSupport.Create();
			break;
		case POPUP_TYPE.POPUP_LOADING:
			result = PopupLoading.Create();
			break;
		case POPUP_TYPE.BOOST_STAT:
			result = PopupBoostStats.Create();
			break;
		case POPUP_TYPE.CROSS_PROMO:
			result = DLPopupCrossPromoController.Create();
			break;
		case POPUP_TYPE.FACEBOOK_GIFT:
			result = PopupFacebookGiftController.Create();
			break;
		case POPUP_TYPE.INGAME_SHOP:
			result = PopupInGameShopController.Create();
			break;
		case POPUP_TYPE.VIDEO_AD_REWARD:
			result = PopupVideoAdReward.Create();
			break;
		case POPUP_TYPE.POPUP_REVIVE:
			result = PopupRevive.Create();
			break;
		case POPUP_TYPE.CLOSE_APP:
			result = PopupCloseGame.Create();
			break;
		case POPUP_TYPE.FLASH_OFFER:
			result = PopupFlashOffer.Create();
			break;
		case POPUP_TYPE.PREMIUM_EPISODES:
			result = PopUpUnlockEpisode.Create();
			break;
		case POPUP_TYPE.WELCOME_BACK_PACK:
			result = PopUpWelComeBackPack.Create();
			break;
		case POPUP_TYPE.DAILY_BONUS:
			result = PopUpDailyBonus.Create();
			break;
		case POPUP_TYPE.VIDEOAD_OFFERWALL:
			result = PopupWatchVideoAdOrOfferWall.Create();
			break;
		case POPUP_TYPE.PROGRESSIVE_INVITE:
			result = PopupProgressiveInviteController.Create();
			break;
		}
		return result;
	}

	public override bool ShowSpin(string text, int timeout = 0, Action timeoutAction = null)
	{
		if (_isWaitingToFinishAction)
		{
			return false;
		}
		StartCoroutine(OnEnableLoading(text));
		_isWaitingToFinishAction = true;
		if (timeout != 0)
		{
			timeOutCoroutine = StartCoroutine(OnTimeOut(timeout, timeoutAction));
		}
		return true;
	}

	private IEnumerator OnTimeOut(int timeout, Action timeoutAction)
	{
		yield return new WaitForSeconds(timeout);
		if (timeoutAction != null)
		{
			timeoutAction();
		}
	}

	private IEnumerator OnEnableLoading(string text)
	{
		_spin = UnityEngine.Object.Instantiate(Resources.Load("PanelSpin"), Vector3.zero, Quaternion.identity) as GameObject;
		_spin.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text);
		yield return null;
	}

	public override void HideSpin()
	{
		_isWaitingToFinishAction = false;
		if ((bool)_spin)
		{
			if (timeOutCoroutine != null)
			{
				StopCoroutine(timeOutCoroutine);
				timeOutCoroutine = null;
			}
			UnityEngine.Object.Destroy(_spin);
			_spin = null;
		}
	}

	public override void CloseCurrentScreenController()
	{
		if (!(TutorialManager.Instance != null) || TutorialManager.Instance.IsTutorialActive())
		{
			return;
		}
		if (_createdViews.Count > 0)
		{
			if (_createdViews.ContainsKey(_viewStack.Count))
			{
				ViewController viewController = _createdViews[_viewStack.Count];
				if (viewController != null && viewController.CanBeClosed())
				{
					viewController.OnClose();
				}
			}
		}
		else if (_currentScreenController != null)
		{
			if (_currentScreenController.CanBeClosed())
			{
				_currentScreenController.OnBack();
			}
		}
		else if (GameData.Instance.GameMode == GAMEMODE.NONE)
		{
			LockBackButton();
			ServiceLocator.Instance.AppEvents.QuitGame();
		}
	}

	public override void CheckPopupPriorities(Action callback)
	{
		if (IsTopViewController(POPUP_TYPE.DAILY_BONUS))
		{
			ViewController viewController = _createdViews[_createdViews.Count];
			if (viewController != null)
			{
				viewController.ThrowTutorialOnClose = callback;
				return;
			}
		}
		if (callback != null)
		{
			callback();
		}
	}
}
