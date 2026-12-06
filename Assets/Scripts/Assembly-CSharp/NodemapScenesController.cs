using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

public class NodemapScenesController : MonoBehaviour
{
	public class PopupShowData
	{
		public delegate bool CanShowDelegate(OnEvent onEvent);

		public delegate void DoShowDelegate();

		public CanShowDelegate canShow;

		public DoShowDelegate doShow;

		public POPUP_TYPE popupType;

		public PopupShowData(POPUP_TYPE popupType, CanShowDelegate canShow, DoShowDelegate doShow)
		{
			this.popupType = popupType;
			this.canShow = canShow;
			this.doShow = doShow;
		}
	}

	public class OnEvent
	{
		public enum Type
		{
			AfterPlayWin = 0,
			AfterPlayLose = 1
		}

		private Type _type;

		public OnEvent(Type t)
		{
			_type = t;
		}

		public Type getType()
		{
			return _type;
		}
	}

	private const string renderSettingsProfile = "Menu";

	private const string firstEpisodeIdKey = "first_session_tutorial";

	private static NodemapScenesController instance;

	public InitScreenUIController InitScreenUI;

	public NodeMapGUIController _nodeMapGUI;

	private MultiplayerTournamentController _multiPlayerRankingUI;

	private FullScreenShop _shopFullScreenUI;

	private FullScreenDragonUpgrade _dragonUpgradeScreenUI;

	private PopUpEffectGacha _gachaFullScreenUI;

	private FullScreenRanking _rankingFullScreenUI;

	[HideInInspector]
	public GachaScene Gachascene;

	public Camera staticCamera;

	public Camera dynamicCamera;

	private Stack<TYPE_UI_SCREEN> uiHistory = new Stack<TYPE_UI_SCREEN>();

	public static TYPE_UI_SCREEN currentScreen = TYPE_UI_SCREEN.COUNT;

	public GameObject Loading;

	public InitCommonUIElementsController commonElementsObj;

	private List<PopupShowData> PriorityPopups;

	public string OpenGachaFrom = string.Empty;

	private bool _canOpenPopups = true;

	public static OnEvent pendingEvent;

	private bool _autoShownPopup;

	public static NodemapScenesController Instance
	{
		get
		{
			if (instance == null)
			{
				instance = UnityEngine.Object.FindObjectOfType<NodemapScenesController>();
			}
			return instance;
		}
	}

	public NodeMapGUIController NodeMapGUI
	{
		get
		{
			if (_nodeMapGUI == null)
			{
				_nodeMapGUI = InitializeObj("NodeMapGUI") as NodeMapGUIController;
			}
			return _nodeMapGUI;
		}
	}

	public bool MultiplayerIsValid
	{
		get
		{
			return _multiPlayerRankingUI != null;
		}
	}

	public MultiplayerTournamentController MultiPlayerRankingUI
	{
		get
		{
			if (_multiPlayerRankingUI == null)
			{
				_multiPlayerRankingUI = InitializeObj("MultiplayerTournamentUI") as MultiplayerTournamentController;
			}
			return _multiPlayerRankingUI;
		}
	}

	public bool ShopIsValid
	{
		get
		{
			return _shopFullScreenUI != null;
		}
	}

	public FullScreenShop ShopFullScreenUI
	{
		get
		{
			if (_shopFullScreenUI == null)
			{
				_shopFullScreenUI = InitializeObj("FullScreenShop") as FullScreenShop;
			}
			return _shopFullScreenUI;
		}
	}

	public bool DragonUpgradeIsValid
	{
		get
		{
			return _dragonUpgradeScreenUI != null;
		}
	}

	public FullScreenDragonUpgrade DragonUpgradeScreenUI
	{
		get
		{
			if (_dragonUpgradeScreenUI == null)
			{
				_dragonUpgradeScreenUI = InitializeObj("FullScreenDragonUpgrade") as FullScreenDragonUpgrade;
			}
			return _dragonUpgradeScreenUI;
		}
	}

	public bool GachaIsValid
	{
		get
		{
			return _gachaFullScreenUI != null;
		}
	}

	public PopUpEffectGacha GachaFullScreenUI
	{
		get
		{
			if (_gachaFullScreenUI == null)
			{
				_gachaFullScreenUI = InitializeObj("FullScreenGacha") as PopUpEffectGacha;
			}
			return _gachaFullScreenUI;
		}
	}

	public bool RankingIsValid
	{
		get
		{
			return _rankingFullScreenUI != null;
		}
	}

	public FullScreenRanking RankingFullScreenUI
	{
		get
		{
			if (_rankingFullScreenUI == null)
			{
				_rankingFullScreenUI = InitializeObj("FullScreenRanking") as FullScreenRanking;
			}
			return _rankingFullScreenUI;
		}
	}

	public bool AutoShownPopup
	{
		get
		{
			return _autoShownPopup;
		}
		private set
		{
			_autoShownPopup = value;
		}
	}

	private ScreenController InitializeObj(string id)
	{
		UnityEngine.Object res = Resources.Load(id);
		if (res == null)
		{
			res = Resources.Load(id, typeof(GameObject));
		}
		GameObject prefabGo = null;
		if (res is GameObject)
		{
			prefabGo = (GameObject)res;
		}
		else if (res is Component)
		{
			prefabGo = ((Component)res).gameObject;
		}
		if (prefabGo == null)
		{
			Debug.LogError("[NodemapScenesController] InitializeObj could not find prefab for: " + id);
			return null;
		}
		GameObject inst = NGUITools.AddChild(base.gameObject, prefabGo);
		inst.SetActive(false);
		return inst.GetComponent<ScreenController>();
	}

	private void Awake()
	{
		EventTrackerHelper.LoginStep("1005");
		EventTrackerHelper.ClearLoginStepSessionUID();
		RenderData.ProcessConfigQualitySettings();
	}

	private bool PriorityPopup_CrossPromo_CanShow(OnEvent onEvent)
	{
		return ServiceLocator.Instance.CrossPromotion.CanOpenPopup();
	}

	private void PriorityPopup_CrossPromo_DoShow()
	{
		ServiceLocator.Instance.CrossPromotion.StartCrossPromo();
	}

	private bool PriorityPopup_Rate_CanShow(OnEvent onEvent)
	{
		return SharedDataDragon.Instance.CanRateApp();
	}

	private void PriorityPopup_Rate_DoShow()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowRatePopup();
	}

	private bool PriorityPopup_FacebookGift_CanShow(OnEvent onEvent)
	{
		bool flag = SharedDataDragon.Instance.CanRecommendFacebookConnect();
		bool flag2 = GameData.Instance.GameMode != GAMEMODE.EPISODE || (onEvent != null && onEvent.getType() == OnEvent.Type.AfterPlayLose);
		return flag && flag2 && UserState.Instance.HasNoLives;
	}

	private void PriorityPopup_FacebookGift_DoShow()
	{
		UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
	}

	private bool PriorityPopup_Coppa_CanShow(OnEvent onEvent)
	{
		bool flag = IsFirstSessionTutorial();
		return ServiceLocator.Instance.UserAgreementService.CanShowPopup && !flag;
	}

	private void PriorityPopup_Coppa_DoShow()
	{
		ServiceLocator.Instance.UserAgreementService.ShowPriorityPopup();
	}

	private void Start()
	{
		if (PriorityPopups == null)
		{
			PriorityPopups = new List<PopupShowData>();
			PriorityPopups.Add(new PopupShowData(POPUP_TYPE.CROSS_PROMO, PriorityPopup_CrossPromo_CanShow, PriorityPopup_CrossPromo_DoShow));
			PriorityPopups.Add(new PopupShowData(POPUP_TYPE.RATE_POPUP, PriorityPopup_Rate_CanShow, PriorityPopup_Rate_DoShow));
			PriorityPopups.Add(new PopupShowData(POPUP_TYPE.FACEBOOK_GIFT, PriorityPopup_FacebookGift_CanShow, PriorityPopup_FacebookGift_DoShow));
			PriorityPopups.Add(new PopupShowData(POPUP_TYPE.COPPA_POPUP, PriorityPopup_Coppa_CanShow, PriorityPopup_Coppa_DoShow));
		}
		if (!NodeMapGUI.gameObject.activeSelf)
		{
		}
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			UIController.Instance.HideTopBlockScreen();
		}
		if (UserState.Instance.FirstSession && NodeMapHelper.IsFirstSessionEpisodes() && !IsFirstSessionTutorial())
		{
			_canOpenPopups = false;
			string asString = GameData.Instance.GetGlobalByKey("first_session_tutorial").AsString;
			GameData.Instance.GameMode = GAMEMODE.EPISODE;
			GameData.Instance.CurrentEpisodeId = asString;
			OpenCampaign(GameData.Instance.GameMode, asString);
		}
		else if (ServiceLocator.Instance != null && ServiceLocator.Instance.FirstTimeLoadedLobby && GameData.Instance != null && GameData.Instance.GameMode == GAMEMODE.NONE && ServiceLocator.Instance.HttpManager != null && ServiceLocator.Instance.HttpManager.DailyRewards != null && ServiceLocator.Instance.HttpManager.DailyRewards.Count > 0 && TutorialManager.Instance != null && !TutorialManager.Instance.IsTutorialActive())
		{
			_canOpenPopups = false;
			UIController.Instance.Push(POPUP_TYPE.DAILY_BONUS);
			OpenMode(GameData.Instance.GameMode);
		}
		else if (ServiceLocator.Instance.FirstTimeLoadedLobby && GameData.Instance.GameMode == GAMEMODE.NONE && GameData.Instance.GetGlobalGachaByKey("autoopen_free_gacha").AsBool && UserState.Instance.FreeGachaIsUnlocked && UserState.Instance.FreeGachaAvailable)
		{
			_canOpenPopups = false;
			OpenGachaScene("auto");
		}
		else if (GameData.Instance.GameMode == GAMEMODE.EPISODE && !string.IsNullOrEmpty(GameData.Instance.CurrentEpisodeId))
		{
			OpenCampaign(GameData.Instance.GameMode, GameData.Instance.CurrentEpisodeId);
		}
		else if (GameData.Instance.GameMode == GAMEMODE.MULTIPLAYER)
		{
			OpenMultiplayer(GameData.Instance.GameMode);
		}
		else
		{
			if (IsFirstSessionTutorial())
			{
				UIController.Instance.ShowTopBlockScreen();
			}
			OpenMode(GameData.Instance.GameMode);
		}
		if (SharedDataDragon.Instance.ShouldOpenShop && (GameData.Instance.GameMode != GAMEMODE.EPISODE || string.IsNullOrEmpty(GameData.Instance.CurrentEpisodeId)))
		{
			SharedDataDragon.Instance.ShouldOpenShop = false;
			OpenShop();
		}
		SendTournamentFinishedCommand(false, false, null, null);
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.ForceGetMessagesFromServer();
		}
		RenderData.ApplySettings(GameData.Instance.GetRenderSettings(), "Menu");
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.UI);
		PopupShowData popupShowData = CanShowPopup(pendingEvent);
		if (popupShowData != null)
		{
			popupShowData.doShow();
			AutoShownPopup = true;
		}
		pendingEvent = null;
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.Clear();
		}
		EnableMusic();
		ServiceLocator.Instance.FirstTimeLoadedLobby = false;
		InboxMessageCenter.Instance.CanShowNotifications = true;
	}

	public bool TryShowPopup(POPUP_TYPE popupType, OnEvent onEvent)
	{
		if (!_canOpenPopups)
		{
			return false;
		}
		for (int i = 0; i < PriorityPopups.Count; i++)
		{
			PopupShowData popupShowData = PriorityPopups[i];
			if (popupShowData.popupType == popupType && popupShowData.canShow(onEvent))
			{
				popupShowData.doShow();
				return true;
			}
		}
		return false;
	}

	public PopupShowData CanShowPopup(OnEvent onEvent = null)
	{
		if (!_canOpenPopups)
		{
			return null;
		}
		for (int i = 0; i < PriorityPopups.Count; i++)
		{
			PopupShowData popupShowData = PriorityPopups[i];
			if (popupShowData.canShow(onEvent))
			{
				return popupShowData;
			}
		}
		return null;
	}

	private void EnableMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadePlaylistToVolume(1f, 0.2f);
		MasterAudio.StartPlaylist("NodeMapPlaylist");
	}

	public void SendTournamentFinishedCommand(bool join, bool send, Action<Error, AttrDic> okAction, Action errorAction)
	{
		if (UserState.Instance.MultiplayerIsUnlocked())
		{
			CommandHelper.SendTournamentFinished(HttpConnectionManager.Instance.UserId, join, send, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID), okAction, errorAction);
		}
	}

	private bool IsFirstSessionTutorial()
	{
		int num = 1;
		return UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial) && UserState.Instance.FirstSession && num == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
	}

	public void DestroyGachaScene()
	{
		if (Gachascene != null)
		{
			UnityEngine.Object.Destroy(Gachascene.rootGO);
			Gachascene.rootGO = null;
			UnityEngine.Object.Destroy(Gachascene);
			Gachascene = null;
			LightmapSettings.lightmaps = new LightmapData[0];
			Resources.UnloadUnusedAssets();
			ServiceLocator.Instance.LoadingManager.LoadLevelBc("Init Screen");
			ServiceLocator.Instance.LoadingManager.LoadedLevelBc("Init Screen");
		}
	}

	public void EnterNodemap(string id)
	{
		GameData.Instance.SelectLevelContainerForCurrentGameMode(id);
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(id);
		string imageName = DownloadManager.Instance.GetDefinititionImage(campaign.Image);
		string imageBundle = DownloadManager.Instance.AddBundleSuffix(imageName);
		TextureReferenceController.Instance.DownloadTexture(imageName, delegate
		{
			if (DownloadManager.Instance.IsAssetCached(imageBundle))
			{
				ShowLoading(true);
			}
			else
			{
				PopUpDownloading popUpDownloading = UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL) as PopUpDownloading;
				popUpDownloading.SetAssetDownloaded(imageName);
			}
		}, delegate
		{
			EnterNodemap();
			ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(id);
			ShowLoading(false);
		});
	}

	private void EnterNodemap()
	{
		staticCamera.gameObject.SetActive(false);
		dynamicCamera.gameObject.SetActive(true);
		uiHistory.Push(TYPE_UI_SCREEN.NODEMAP);
		currentScreen = TYPE_UI_SCREEN.NODEMAP;
		commonElementsObj.SetElementsGivenType();
		UIController.Instance.PushScreen(NodeMapGUI);
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			if (SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame)
			{
				SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = false;
				OpenUpgradeDragonFromInGame();
			}
			if (SharedDataDragon.Instance.ShouldOpenShop)
			{
				SharedDataDragon.Instance.ShouldOpenShop = false;
				OpenShopFromInGame();
			}
		}
	}

	private TYPE_UI_SCREEN GetScreen(GAMEMODE mode)
	{
		TYPE_UI_SCREEN tYPE_UI_SCREEN = TYPE_UI_SCREEN.LOBBY;
		switch (mode)
		{
		case GAMEMODE.EPISODE:
			return TYPE_UI_SCREEN.EPISODE;
		case GAMEMODE.MULTIPLAYER:
			return TYPE_UI_SCREEN.MULTIPLAYER;
		case GAMEMODE.RANKING:
			return TYPE_UI_SCREEN.RANKING;
		default:
			return TYPE_UI_SCREEN.LOBBY;
		}
	}

	public void SetScreenGivenType(TYPE_UI_SCREEN aType, TYPE_UI_SCREEN previousType)
	{
		// APK keeps staticCamera on for GACHA_MAIN (layer-5 rewards). Depth clear preserves altar.
		staticCamera.gameObject.SetActive(aType != TYPE_UI_SCREEN.NODEMAP);
		if (staticCamera != null)
		{
			staticCamera.clearFlags = (aType == TYPE_UI_SCREEN.GACHA_MAIN) ? CameraClearFlags.Depth : CameraClearFlags.SolidColor;
		}
		dynamicCamera.gameObject.SetActive(aType == TYPE_UI_SCREEN.NODEMAP);
		commonElementsObj.gameObject.SetActive(true);
		commonElementsObj.SetElementsGivenType();
		switch (aType)
		{
		case TYPE_UI_SCREEN.LOBBY:
			GameData.Instance.GameMode = GAMEMODE.NONE;
			UIController.Instance.PushScreen(InitScreenUI);
			SetMode(GameData.Instance.GameMode);
			break;
		case TYPE_UI_SCREEN.EPISODE:
		case TYPE_UI_SCREEN.PLAY_SET:
		case TYPE_UI_SCREEN.LEGENDARY:
			UIController.Instance.PushScreen(InitScreenUI);
			SetMode(GameData.Instance.GameMode);
			break;
		case TYPE_UI_SCREEN.MULTIPLAYER:
		case TYPE_UI_SCREEN.MP_TOURNAMENT:
			UIController.Instance.PushScreen(MultiPlayerRankingUI);
			break;
		case TYPE_UI_SCREEN.SHOP:
			UIController.Instance.PushScreen(ShopFullScreenUI);
			break;
		case TYPE_UI_SCREEN.NODEMAP:
			UIController.Instance.PushScreen(NodeMapGUI);
			break;
		case TYPE_UI_SCREEN.UPGRADE_DRAGON:
			UIController.Instance.PushScreen(DragonUpgradeScreenUI);
			break;
		case TYPE_UI_SCREEN.GACHA_MAIN:
			UIController.Instance.PushScreen(GachaFullScreenUI);
			break;
		case TYPE_UI_SCREEN.RANKING:
			EventTrackerHelper.OpenRanking();
			UIController.Instance.PushScreen(RankingFullScreenUI);
			break;
		}
	}

	private IEnumerator StartMicroSeries(Transform finalHeartPosition)
	{
		if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			if (UserState.Instance.HasNoLives)
			{
				UIController.Instance.HideTopBlockScreen();
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives();
				yield break;
			}
			UserState.Instance.LifeLost("QuickPlay");
			if (!GameData.Instance.HeartSpentOnFail)
			{
				commonElementsObj.StartLoseHeartAnimation(finalHeartPosition);
				yield return new WaitForSeconds(1f);
			}
			UIController.Instance.HideTopBlockScreen();
			ServiceLocator.Instance.LoadingManager.LoadLevel("GUIMicroSeriesScene");
		}
		else
		{
			UIController.Instance.HideTopBlockScreen();
			ServiceLocator.Instance.LoadingManager.LoadLevel("GUIMicroSeriesScene");
		}
	}

	public void OnBack(Action callback = null)
	{
		if (commonElementsObj != null && commonElementsObj.settings != null && commonElementsObj.settings.isActive)
		{
			commonElementsObj.settings.Toogle(false, callback);
			return;
		}
		if (currentScreen != TYPE_UI_SCREEN.LOBBY)
		{
			Instance.RetrieveFromBack(callback);
			return;
		}
		UIController.Instance.LockBackButton();
		ServiceLocator.Instance.AppEvents.QuitGame();
	}

	public void RetrieveFromBack(Action callback)
	{
		if (uiHistory.Count != 0)
		{
			TYPE_UI_SCREEN tYPE_UI_SCREEN = uiHistory.Pop();
			TYPE_UI_SCREEN tYPE_UI_SCREEN2 = tYPE_UI_SCREEN;
			if (tYPE_UI_SCREEN2 == TYPE_UI_SCREEN.GACHA_MAIN)
			{
				Instance.DestroyGachaScene();
			}
			if (uiHistory.Count == 0)
			{
				uiHistory.Push(TYPE_UI_SCREEN.LOBBY);
			}
			TYPE_UI_SCREEN tYPE_UI_SCREEN3 = (currentScreen = uiHistory.Peek());
			SetScreenGivenType(tYPE_UI_SCREEN3, tYPE_UI_SCREEN);
			if (callback != null)
			{
				callback();
			}
			else if (SharedDataDragon.Instance.OpenPopupPlayOnBack && tYPE_UI_SCREEN3 == TYPE_UI_SCREEN.NODEMAP)
			{
				SharedDataDragon.Instance.OpenPopupPlayOnBack = false;
				UIController.Instance.Push(POPUP_TYPE.PLAY);
			}
		}
	}

	public static void GoBackAndClaimProgressiveInvite()
	{
		GameData.Instance.ProgressiveInviteManager.PendingToClaimCardNodes = true;
		Instance.GoBackLobby(true);
	}

	public void GoBackLobby(bool reload = false, Action callback = null)
	{
		if (currentScreen != TYPE_UI_SCREEN.LOBBY)
		{
			OnBack(delegate
			{
				GoBackLobby(false, callback);
			});
			return;
		}
		if (reload)
		{
			InitScreenUI.ReloadInitScreen();
		}
		if (callback != null)
		{
			callback();
		}
	}

	public void SetMode(GAMEMODE mode)
	{
		if (mode == GAMEMODE.NONE || mode == GAMEMODE.EPISODE || mode == GAMEMODE.MULTIPLAYER)
		{
			InitScreenUI.SetContentGivenType(GetScreen(mode));
		}
	}

	public void OpenMode(GAMEMODE mode, Transform finalHeartPosition = null)
	{
		TYPE_UI_SCREEN screen = GetScreen(mode);
		TYPE_UI_SCREEN previousType = TYPE_UI_SCREEN.LOBBY;
		switch (mode)
		{
		case GAMEMODE.MICRO_SERIES:
			if (UserState.Instance.GetTimeToResetMicroSerie() <= 0)
			{
				UserState.Instance.RefreshMicroSerieData();
			}
			SharedDataDragon.Instance.OpenPopupPlayOnBack = false;
			ProxyPadController.Instance.PadNavigation.DisableFocus();
			ServiceLocator.Instance.SocialPictureReference.ClearTextures();
			StartCoroutine(StartMicroSeries(finalHeartPosition));
			return;
		case GAMEMODE.CROSS_PROMO:
			ServiceLocator.Instance.CrossPromotion.CreatePopupCrossPromo();
			return;
		case GAMEMODE.FACEBOOK:
			EventTrackerHelper.LinkExternalPlatform("lobby_screen", "facebook");
			ServiceLocator.Instance.HttpManager.FacebookLogin(null);
			return;
		case GAMEMODE.FLASH_OFFER:
			ShowLoading(true);
			GameData.Instance.OfferManager.BuyOffer();
			return;
		case GAMEMODE.SHOP_OFFER_GEMS:
			commonElementsObj.OpenShopGems();
			return;
		case GAMEMODE.SHOP_OFFER_GOLD:
			commonElementsObj.OpenShopGold();
			return;
		case GAMEMODE.RANKING:
			if (GameData.Instance.RankingDeactivated())
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateRanking);
				return;
			}
			break;
		case GAMEMODE.MULTIPLAYER:
			if (GameData.Instance.MultiplayerDeactivated())
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DeactivateMultiplayer);
				return;
			}
			break;
		}
		if (currentScreen != screen)
		{
			if (uiHistory.Count > 0)
			{
				previousType = uiHistory.Peek();
			}
			uiHistory.Push(screen);
		}
		currentScreen = screen;
		GameData.Instance.GameMode = mode;
		SetScreenGivenType(screen, previousType);
	}

	public void OpenCampaign(GAMEMODE mode, string campaignID)
	{
		commonElementsObj.SetElementsGivenType();
		TYPE_UI_SCREEN screen = GetScreen(mode);
		uiHistory.Push(TYPE_UI_SCREEN.LOBBY);
		uiHistory.Push(screen);
		EnterNodemap(campaignID);
	}

	public void OpenMultiplayer(GAMEMODE mode)
	{
		TYPE_UI_SCREEN screen = GetScreen(mode);
		TYPE_UI_SCREEN previousType = TYPE_UI_SCREEN.LOBBY;
		uiHistory.Push(TYPE_UI_SCREEN.LOBBY);
		uiHistory.Push(screen);
		currentScreen = screen;
		GameData.Instance.GameMode = mode;
		SetScreenGivenType(screen, previousType);
	}

	public void OpenShop()
	{
		EventTrackerHelper.OpenShop("icon_tap", string.Empty);
		TYPE_UI_SCREEN tYPE_UI_SCREEN = TYPE_UI_SCREEN.SHOP;
		if (currentScreen != tYPE_UI_SCREEN)
		{
			uiHistory.Push(tYPE_UI_SCREEN);
		}
		currentScreen = tYPE_UI_SCREEN;
		SetScreenGivenType(tYPE_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	public void OpenGachaScene(string from)
	{
		OpenGachaFrom = from;
		UIController.Instance.ShowTopBlockScreen();
		StartCoroutine(LoadGachaScene());
	}

	private IEnumerator LoadGachaScene()
	{
		ServiceLocator.Instance.LoadingManager.LoadLevelBc("gatcha_scene_02");
		ResourceRequest rR = Resources.LoadAsync("GATCHA");
		while (!rR.isDone)
		{
			yield return null;
		}
		UnityEngine.Object.Instantiate(rR.asset);
	}

	public void LoadGachaUI()
	{
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		TYPE_UI_SCREEN tYPE_UI_SCREEN = TYPE_UI_SCREEN.GACHA_MAIN;
		if (currentScreen != tYPE_UI_SCREEN)
		{
			uiHistory.Push(tYPE_UI_SCREEN);
		}
		currentScreen = tYPE_UI_SCREEN;
		SetScreenGivenType(tYPE_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	public void OpenUpgradeDragonFromInGame()
	{
		TYPE_UI_SCREEN tYPE_UI_SCREEN = TYPE_UI_SCREEN.UPGRADE_DRAGON;
		if (currentScreen != tYPE_UI_SCREEN)
		{
			uiHistory.Push(tYPE_UI_SCREEN);
		}
		currentScreen = tYPE_UI_SCREEN;
		SetScreenGivenType(tYPE_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	public void OpenShopFromInGame()
	{
		TYPE_UI_SCREEN tYPE_UI_SCREEN = TYPE_UI_SCREEN.SHOP;
		if (currentScreen != tYPE_UI_SCREEN)
		{
			uiHistory.Push(tYPE_UI_SCREEN);
		}
		currentScreen = tYPE_UI_SCREEN;
		SetScreenGivenType(tYPE_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	private void OnDestroy()
	{
		if (TextureReferenceController.IsValid)
		{
			TextureReferenceController.Instance.RemoveCallbacks();
		}
	}

	public void OpenUpgradeDragon()
	{
		TYPE_UI_SCREEN tYPE_UI_SCREEN = TYPE_UI_SCREEN.UPGRADE_DRAGON;
		if (currentScreen != tYPE_UI_SCREEN)
		{
			uiHistory.Push(tYPE_UI_SCREEN);
		}
		currentScreen = tYPE_UI_SCREEN;
		SetScreenGivenType(tYPE_UI_SCREEN, TYPE_UI_SCREEN.LOBBY);
	}

	public void GiftButtonClick()
	{
	}

	public void GiftEffectFinish()
	{
	}

	public void ShowTopBar(bool show)
	{
		commonElementsObj.ShowTopBar(show);
	}

	public void ShowLoading(bool enable)
	{
		if (Loading != null)
		{
			Loading.SetActive(enable);
		}
	}
}
