using System;
using System.Collections;
using SocialPoint.Login;
using UnityEngine;

public class NodeMapPopUpController : MonoBehaviour
{
	public enum PopupOpen
	{
		ANY = 0,
		PLAY = 1,
		GATE = 2,
		SHOP = 3,
		SHOP_GOLD = 4,
		SHOP_GEMS = 5,
		NOT_ENOUGHT_COINS = 6,
		NOT_ENOUGHT_GEMS = 7,
		NOT_ENOUGHT_LIVES = 8,
		NOT_ENOUGHT_ENERGY = 9,
		NOT_ENOUGHT_BLUE_CRYSTALS = 10,
		NOT_ENOUGHT_RED_CRYSTALS = 11,
		STORAGE = 12,
		DRAGON_BOOK = 13,
		DRAGON_SELECT = 14,
		DRAGON_UPGRADE = 15,
		DRAGON_UPGRADE_SKIN = 16,
		MULTIPLAYER_LOBBY = 17
	}

	public bool ExitButton;

	public Camera CameraTutorial;

	public PopupOpen notEnoughType;

	public bool FirstTimeEnter = true;

	private bool _popUpClicked;

	public bool PopUpClicked
	{
		get
		{
			return _popUpClicked;
		}
		set
		{
			_popUpClicked = value;
		}
	}

	private void Awake()
	{
		NodeMapPopUpController[] array = UnityEngine.Object.FindObjectsOfType<NodeMapPopUpController>();
		if (array.Length == 1)
		{
			SharedDataDragon.Instance.nodeMapPopUpController = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			Debug.LogError("NodeMapPopUpController instance already exists");
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void ShowPopUpPlayAfterEvent(int levelId)
	{
		if (!ExitButton)
		{
			if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
			{
				ShowPopUpNoLives();
			}
			else
			{
				ShowPopUpPlay(levelId);
			}
		}
		ExitButton = false;
		OpenPlay(levelId);
	}

	public void OpenPlay(int levelId)
	{
		if (UIController.Instance.ViewControllerExists(POPUP_TYPE.PLAY))
		{
			return;
		}
		if (GameData.Instance.UseDefeatBossFeature())
		{
			if (!UIController.Instance.ViewControllerExists(POPUP_TYPE.DEFEAT_BOSS))
			{
				CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
				if (!currentCampaign.BossUnlocked)
				{
					LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(GameData.Instance.GameMode, levelId);
					if (NodeMapHelper.IsBossNode(GAMEMODE.EPISODE, levelId) && !levelUserStateById.IsComplete)
					{
						PopUpEffectDefeatBoss popUpEffectDefeatBoss = (PopUpEffectDefeatBoss)UIController.Instance.Push(POPUP_TYPE.DEFEAT_BOSS);
						popUpEffectDefeatBoss.Initialize(levelId);
						return;
					}
				}
			}
			else
			{
				UIController.Instance.PopUntil(POPUP_TYPE.BASE);
			}
		}
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			ShowPopUpNoLives();
		}
		else
		{
			ShowPopUpPlay(levelId);
		}
	}

	public bool CheckWalkDragonInNodeMap()
	{
		return false;
	}

	public void ShowRatePopup()
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP);
		popupRateController.SetMode(PopupRateController.Mode.HavingFun);
	}

	public void ShowUpgradeLevelPopup()
	{
#if !UNITY_EDITOR && !UNITY_STANDALONE
		PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE);
		if (popupForceUpgrade != null)
		{
			popupForceUpgrade.SetUpgradeLevel();
		}
#endif
	}

	public void ShowUpgradePopup()
	{
#if !UNITY_EDITOR && !UNITY_STANDALONE
		PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE);
		if (popupForceUpgrade != null)
		{
			popupForceUpgrade.SetUpgrade(false, HttpConnectionManager.Instance.UserId.ToString());
		}
#endif
	}

	public void ShowInbox()
	{
		PopUpEffectInboxMessageCenter popUpEffectInboxMessageCenter = (PopUpEffectInboxMessageCenter)UIController.Instance.Push(POPUP_TYPE.INBOX_MESSAGE_CENTER);
		popUpEffectInboxMessageCenter.CloseResultCallback = (Action<PopUpEffectInboxMessageCenter.CloseResult>)Delegate.Combine(popUpEffectInboxMessageCenter.CloseResultCallback, new Action<PopUpEffectInboxMessageCenter.CloseResult>(OnClosedInboxPopup));
	}

	private void OnClosedInboxPopup(PopUpEffectInboxMessageCenter.CloseResult r)
	{
		if (r == PopUpEffectInboxMessageCenter.CloseResult.LobbyProgressiveInvite)
		{
			NodemapScenesController.GoBackAndClaimProgressiveInvite();
		}
	}

	public void ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation typeLocalInformation)
	{
		PopUpEffectInformation popUpEffectInformation = UIController.Instance.Push(POPUP_TYPE.INFORMATION) as PopUpEffectInformation;
		popUpEffectInformation.SetInformation(typeLocalInformation);
	}

	private bool IsFirstLevel()
	{
		return UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value) == 1;
	}

	public void ShowExternalPlatormPopup(LinkConfirmType type)
	{
		if (GameController.instance != null && !IsFirstLevel() && !UIController.Instance.ViewControllerExists(POPUP_TYPE.PAUSE) && GameController.instance.LevelStarted)
		{
			GameController.instance.GuiMain.PauseGameWithPopup(true, true, POPUP_TYPE.PAUSE);
		}
		if (NetworkGameController.instance != null && !NetworkGameController.instance.GUISceneController.GUIScene.pausePopup.activeSelf)
		{
			NetworkGameController.instance.GUISceneController.GUIScene.Pause();
		}
		ShowPlatformServicePopup(type);
	}

	public void ShowPlatformServicePopup(LinkConfirmType type)
	{
		PopUpEffectGameCenter popUpEffectGameCenter = UIController.Instance.Push(POPUP_TYPE.EXTERNAL_PLATFORM) as PopUpEffectGameCenter;
		if (popUpEffectGameCenter != null)
		{
			switch (type)
			{
			case LinkConfirmType.LinkedToLinked:
				popUpEffectGameCenter.SetExternalPlatformMessage("tid_popup_google_play_load_link_account");
				break;
			case LinkConfirmType.LinkedToLoose:
				popUpEffectGameCenter.SetExternalPlatformMessage("tid_google_play_linked_to_loose");
				break;
			case LinkConfirmType.LooseToLinked:
				popUpEffectGameCenter.SetExternalPlatformMessage("tid_popup_google_play_load_link_account");
				break;
			}
		}
	}

	public void ShowPopupExternalPlatformAlreadyLinkedAccount()
	{
		UIController.Instance.Push(POPUP_TYPE.EXTERNAL_PLATFORM_ALREADY_LINKED);
	}

	public void ShowPopUpNoLives(Action BackButtonAction = null)
	{
		PopUpEffectNoLives popUpEffectNoLives = (PopUpEffectNoLives)UIController.Instance.Push(POPUP_TYPE.NO_LIVES);
		if (BackButtonAction != null)
		{
			popUpEffectNoLives.BackButtonAction = BackButtonAction;
		}
	}

	public PopupEffectNoLivesWatchVideoAd ShowPopUpNoLivesWatchVideo()
	{
		return (PopupEffectNoLivesWatchVideoAd)UIController.Instance.Push(POPUP_TYPE.NO_LIVES_WATCH_VIDEO);
	}

	public void ShopPopUpMoreLives()
	{
		UIController.Instance.Push(POPUP_TYPE.POPUP_MORE_LIVES);
	}

	public void ShowPopUpPlay(int levelId)
	{
		if (PrototypeHelper.IsPopUpPlayReady(levelId))
		{
			UIController.Instance.Push(POPUP_TYPE.PLAY);
		}
	}

	public void ShowPopUpNotEnoughItems(OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		PopUpEffectNotEnoughItems popUpEffectNotEnoughItems = (PopUpEffectNotEnoughItems)UIController.Instance.Push(POPUP_TYPE.NOT_ENOUGH);
		popUpEffectNotEnoughItems.Trigger = triggeredBy;
		popUpEffectNotEnoughItems.ResourcesMissing = resourcesNeeded - UserState.Instance.Gems;
	}

	public void clickNoMoreLives(Action BackButtonAction = null)
	{
		if (!_popUpClicked)
		{
			_popUpClicked = true;
			StartCoroutine(clickOpenNoMoreLives(BackButtonAction));
		}
	}

	public void ClickMoreLives()
	{
		if (!_popUpClicked)
		{
			_popUpClicked = true;
			StartCoroutine(ClickOpenMoreLives());
		}
	}

	public void clickNotEnoughItems(OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		if (!_popUpClicked)
		{
			_popUpClicked = true;
			StartCoroutine(clickOpenNotEnoughItems(triggeredBy, resourcesNeeded));
		}
	}

	private IEnumerator clickOpenNotEnoughItems(OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.nodeClicked = null;
		}
		ShowPopUpNotEnoughItems(triggeredBy, resourcesNeeded);
		yield return new WaitForSeconds(0.5f);
		_popUpClicked = false;
	}

	private IEnumerator clickOpenNoMoreLives(Action BackButtonAction = null)
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.nodeClicked = null;
		}
		ShowPopUpNoLives(BackButtonAction);
		yield return new WaitForSeconds(0.5f);
		_popUpClicked = false;
	}

	private IEnumerator ClickOpenMoreLives()
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.nodeClicked = null;
		}
		ShopPopUpMoreLives();
		yield return new WaitForSeconds(0.5f);
		_popUpClicked = false;
	}

	public void clickInbox()
	{
		if (!_popUpClicked)
		{
			_popUpClicked = true;
			StartCoroutine(clickOpenInbox());
		}
	}

	public void clickLoadNodeLevel(int levelId)
	{
		if (!_popUpClicked)
		{
			_popUpClicked = true;
			OpenPlay(levelId);
			StartCoroutine(DisablePopUpClicked());
		}
	}

	private IEnumerator DisablePopUpClicked()
	{
		yield return new WaitForSeconds(0.5f);
		_popUpClicked = false;
	}

	private IEnumerator clickOpenInbox()
	{
		yield return new WaitForSeconds(0.2f);
		SharedDataDragon.Instance.nodeMapPopUpController.ShowInbox();
		_popUpClicked = false;
	}

	public void EnableTouchesNoPopup(bool enabled, GameObject parent, bool forceDisable = true)
	{
		PrototypeHelper.UpdateCollidersVisibility(enabled, parent, forceDisable);
	}
}
