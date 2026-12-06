using System.Collections.Generic;
using UnityEngine;

public class DebugMainPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	private DebugVersionLegacyPanel _versionLegacyPanel;

	private DebugInfoPanel _infoPanel;

	private DebugStatsPanel _statsPanel;

	private DebugSnapShotPanel _snapShotPanel;

	private DebugLogPanel _logPanel;

	private DebugOnlinePanel _onlinePanel;

	private DebugLevelDesignPanel _levelDesignPanel;

	private DebugTournamentPanel _tournamentPanel;

	private DebugFacebookPanel _facebookPanel;

	private DebugResourcesPanel _resourcesPanel;

	private DebugCheatPanel _cheatPanel;

	private DebugDragonPanel _debugDragonPanel;

	private DebugJoystickPanel _joystickPanel;

	private DebugDevelopPanel _developPanel;

	private DebugUnityPanel _unityPanel;

	private DebugGFXPanel _gfxPanel;

	private DebugPerformancePanel _performancePanel;

	private DebugEnemyPanel _enemyPanel;

	private DebugMultiplayerCheatPanel _mpCheatPanel;

	private DebugLocalizePanel _localizePanel;

	private DebugVideoAdsPanel _videoAdsPanel;

	private DebugAchievementsPanel _achievementsPanel;

	public DebugMainPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Info", Color.white, ShowInfo));
		_buttons.Add(new DebugButtonInfo("Show COPPA/GDPR Popup", Color.white, ShowCoppaPopup));
		_buttons.Add(new DebugButtonInfo("TEST FOR UNITY QA", Color.white, UnlockForUnityQA));
		_buttons.Add(new DebugButtonInfo("Log", Color.white, ShowLog));
		_buttons.Add(new DebugButtonInfo("BackEnd", Color.white, ShowOnline));
		_buttons.Add(new DebugButtonInfo("Show Coordinates", Color.white, ToggleCoordsHud));
		_buttons.Add(new DebugButtonInfo("LEVEL DESIGN", Color.white, ShowLevelDesign));
		_buttons.Add(new DebugButtonInfo("Resources", Color.white, ShowResources));
		_buttons.Add(new DebugButtonInfo("Cheats", Color.white, ShowCheats));
		_buttons.Add(new DebugButtonInfo("Unity", Color.white, ShowUnity));
		_buttons.Add(new DebugButtonInfo("GFX Toolbox", Color.white, ShowGFXToolbox));
		_buttons.Add(new DebugButtonInfo("Device Stats", Color.white, ShowStats));
		_buttons.Add(new DebugButtonInfo("Take SnapShot memory", Color.white, TakeSnapShot));
		_buttons.Add(new DebugButtonInfo("Performance Info", Color.white, ShowPerformace));
		_buttons.Add(new DebugButtonInfo("Localization", Color.white, ShowLocalization));
		_buttons.Add(new DebugButtonInfo("Develop Tests", Color.white, ShowDevelop));
		_buttons.Add(new DebugButtonInfo("Dragons", Color.white, ShowDragonPanel));
		_buttons.Add(new DebugButtonInfo("Enemies", Color.white, ShowEnemyPanel));
		_buttons.Add(new DebugButtonInfo("Joystick", Color.white, ShowJoystick));
		_buttons.Add(new DebugButtonInfo("Multiplayer Cheats", Color.white, ShowMPCheats));
		_buttons.Add(new DebugButtonInfo("Tournament", Color.white, ShowTournament));
		_buttons.Add(new DebugButtonInfo("Facebook", Color.white, ShowFacebook));
		_buttons.Add(new DebugButtonInfo("Video Ads", Color.white, ShowVideoAds));
		_buttons.Add(new DebugButtonInfo("Achievements", Color.white, ShowAchievements));
		_buttons.Add(new DebugButtonInfo("Reset Rate Popup", Color.white, ResetRatePopup));
		_buttons.Add(new DebugButtonInfo("Show Having Fun Popup", Color.white, ShowHavingFunPopup));
		_buttons.Add(new DebugButtonInfo("Show Recommend Facebook", Color.white, ShowRecommendFacebookPopup));
		_buttons.Add(new DebugButtonInfo("Reset Recommend Facebook", Color.white, ResetRecommendFacebook));
		_buttons.Add(new DebugButtonInfo("Prog-Invite: inbox invite", Color.white, ProgressiveInviteAddFriendRequest));
		_buttons.Add(new DebugButtonInfo("Prog-Invite: claim node", Color.white, ProgressiveInviteIncrementClaimed));
		_buttons.Add(new DebugButtonInfo("Hide FPS Counter", Color.white, HideFPSCounter));
		_buttons.Add(new DebugButtonInfo("Hide Admin Panel", Color.white, HideAdminPanel));
		_buttons.Add(new DebugButtonInfo("Close Admin Panel", Color.white, DisableAdminPanel));
		_infoPanel = new DebugInfoPanel(_rootPanel, this);
		_infoPanel.Start();
		_versionLegacyPanel = new DebugVersionLegacyPanel(_rootPanel, this);
		_versionLegacyPanel.Start();
		_statsPanel = new DebugStatsPanel(_rootPanel, this);
		_statsPanel.Start();
		_snapShotPanel = new DebugSnapShotPanel(_rootPanel, this);
		_snapShotPanel.Start();
		_logPanel = new DebugLogPanel(_rootPanel, this);
		_logPanel.Start();
		_onlinePanel = new DebugOnlinePanel(_rootPanel, this);
		_onlinePanel.Start();
		_levelDesignPanel = new DebugLevelDesignPanel(_rootPanel, this);
		_levelDesignPanel.Start();
		_tournamentPanel = new DebugTournamentPanel(_rootPanel, this);
		_tournamentPanel.Start();
		_facebookPanel = new DebugFacebookPanel(_rootPanel, this);
		_facebookPanel.Start();
		_enemyPanel = new DebugEnemyPanel(_rootPanel, this);
		_enemyPanel.Start();
		_cheatPanel = new DebugCheatPanel(_rootPanel, this);
		_cheatPanel.Start();
		_resourcesPanel = new DebugResourcesPanel(_rootPanel, this);
		_resourcesPanel.Start();
		_debugDragonPanel = new DebugDragonPanel(_rootPanel, this);
		_debugDragonPanel.Start();
		_joystickPanel = new DebugJoystickPanel(_rootPanel, this);
		_joystickPanel.Start();
		_developPanel = new DebugDevelopPanel(_rootPanel, this);
		_developPanel.Start();
		_unityPanel = new DebugUnityPanel(_rootPanel, this);
		_unityPanel.Start();
		_gfxPanel = new DebugGFXPanel(_rootPanel, this);
		_gfxPanel.Start();
		_performancePanel = new DebugPerformancePanel(_rootPanel, this);
		_performancePanel.Start();
		_mpCheatPanel = new DebugMultiplayerCheatPanel(_rootPanel, this);
		_mpCheatPanel.Start();
		_localizePanel = new DebugLocalizePanel(_rootPanel, this);
		_localizePanel.Start();
		_videoAdsPanel = new DebugVideoAdsPanel(_rootPanel, this);
		_videoAdsPanel.Start();
		_achievementsPanel = new DebugAchievementsPanel(_rootPanel, this);
		_achievementsPanel.Start();
	}

	public override void OnDestroy()
	{
		if (_statsPanel != null)
		{
			_statsPanel.OnDestroy();
		}
		if (_logPanel != null)
		{
			_logPanel.OnDestroy();
		}
		if (_snapShotPanel != null)
		{
			_snapShotPanel.OnDestroy();
		}
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
		if (_snapShotPanel != null)
		{
			_snapShotPanel.OnDisable();
		}
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, null, null);
	}

	private void UnlockForUnityQA(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveCoins();
		UserState.Instance.AdminGiveGems();
		if ((bool)UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial);
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FAST_TRACK).IdRootTutorial);
		UserState.Instance.EndTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE).IdRootTutorial);
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.ForceCompleteLevel(GAMEMODE.EPISODE, "episode_6", 110, true);
		UIController.Instance.HideTopBlockScreen();
		UserState.Instance.SaveState(true);
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void ShowInfo(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_infoPanel);
	}

	private void ShowVersionLegacy(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_versionLegacyPanel);
	}

	private void ShowStats(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_statsPanel);
	}

	private void ResetRatePopup(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.DebugResetRatePopup();
	}

	private void ShowHavingFunPopup(DebugButtonInfo info)
	{
		PopupRateController popupRateController = (PopupRateController)UIController.Instance.Push(POPUP_TYPE.RATE_POPUP);
		popupRateController.SetMode(PopupRateController.Mode.HavingFun);
	}

	private void ShowCoppaPopup(DebugButtonInfo info)
	{
		PopupCoppaController popupCoppaController = (PopupCoppaController)UIController.Instance.Push(POPUP_TYPE.COPPA_POPUP);
		popupCoppaController.setSkippable(false);
	}

	private void ShowRecommendFacebookPopup(DebugButtonInfo info)
	{
		UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
	}

	private void ResetRecommendFacebook(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.LastTimeRecommendedFacebookConnect = 0;
		UserState.Instance.GivenFacebookGift = false;
	}

	private void ProgressiveInviteAddFriendRequest(DebugButtonInfo buttonInfo)
	{
	}

	private void ProgressiveInviteIncrementClaimed(DebugButtonInfo buttonInfo)
	{
		GameData.Instance.ProgressiveInviteManager.ClaimFriend();
		CommandHelper.ProgressiveInviteIncrementClaimed();
	}

	private void TakeSnapShot(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_snapShotPanel);
	}

	private void ShowMPCheats(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_mpCheatPanel);
	}

	private void ShowLog(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_logPanel);
	}

	private void ShowOnline(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_onlinePanel);
	}

	private void ShowLevelDesign(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_levelDesignPanel);
	}

	private void ShowTournament(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_tournamentPanel);
	}

	private void ShowEnemyPanel(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_enemyPanel);
	}

	private void ShowFacebook(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_facebookPanel);
	}

	private void ShowCheats(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_cheatPanel);
	}

	private void ShowJoystick(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_joystickPanel);
	}

	private void ShowDevelop(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_developPanel);
	}

	private void ShowDragonPanel(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_debugDragonPanel);
	}

	private void ShowUnity(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_unityPanel);
	}

	private void ShowGFXToolbox(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_gfxPanel);
	}

	private void ShowLocalization(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_localizePanel);
	}

	private void ShowPerformace(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_performancePanel);
	}

	private void ShowResources(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_resourcesPanel);
	}

	private void ShowVideoAds(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_videoAdsPanel);
	}

	private void HideFPSCounter(DebugButtonInfo buttonInfo)
	{
		PrototypeHelper.RemovePerformanceInfo();
	}

	private void HideAdminPanel(DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = GameObject.Find("AdminPanel");
		if ((bool)gameObject)
		{
			gameObject.SetActive(false);
		}
	}

	private void DisableAdminPanel(DebugButtonInfo buttonInfo)
	{
		_rootPanel.AdminButtonPressed();
	}

	private void ShowAchievements(DebugButtonInfo buttonInfo)
	{
		_rootPanel.SetCurrentPanel(_achievementsPanel);
	}

	public void OnLevelWasLoaded()
	{
		_gfxPanel.OnLevelWasLoaded();
	}

	private void ToggleCoordsHud(DebugButtonInfo P_0)
	{
		CoordsHudOverlay.Toggle();
	}
}
