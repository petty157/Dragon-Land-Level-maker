using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitScreenUIController : ScreenController
{
	private class CenterEffect
	{
		public GameObject target;

		public SpringPanel.OnFinished onFinishCallback;
	}

	public enum AnimationState
	{
		WAIT = 0,
		DURING = 1,
		END = 2,
		INIT = 3
	}

	public delegate void SwapCard(Transform newCard, Transform oldCard);

	private const float kPunchScale = -0.3f;

	private const float kRotation = 5f;

	private const string CARD_NAME_PREFIX = "TypeGameCell_";

	private const string CAMPAIGN_CARD_NAME = "TypeGameCell_1";

	private const string TUTORIAL_FIRST_SESSION = "first_session_tutorial";

	private const string TUTORIAL_FIRST_LEVEL = "first_level_tutorial";

	private const string BUTTON_ENTER_PREFIX = "Button - Enter_";

	private const string FACEBOOK_GIFT_KEY = "show_facebook_gift";

	private const string FACEBOOK_ENABLE_GIFT_KEY = "enable_gift_for_invited_player";

	private const string FACEBOOK_ENABLE_GIFT_KEY_FALSE_PARAM = "false";

	public Transform typeGameCellsParent;

	public GameObject gameTypeContent;

	public GameObject selectWorldContent;

	public Transform worldsCellsParent;

	public GameObject cellWorldPrefab;

	public GameObject cellWorldPrefabPremium;

	public UILabel NumGoalsLabel;

	public UILabel modeLabel;

	public UIWidget fastTrackWidget;

	private List<GameObject> typecellList = new List<GameObject>();

	private List<GameObject> cellList = new List<GameObject>();

	private GameObject cellTypePrefab;

	private GameObject cellCampaignTypePrefab;

	private UIGrid typeGameCellsParentGrid;

	private UIPanel typeGameCellsParentPanel;

	private UICenterOnChild typeGameCellsParentUICenterOnChild;

	private UIScrollView typeGameCellsParentScrollView;

	private UIGrid worldsCellsParentGrid;

	private UIPanel worldsCellsParentPanel;

	private UICenterOnChild worldsCellsParentUICenterOnChild;

	private UIScrollView worldsCellsParentScrollView;

	private int levelReached;

	private int firstLevelTutorial;

	private Coroutine _changeColorCard;

	private Coroutine _changeColorTitle;

	private AnimationState state = AnimationState.INIT;

	private float _startTime;

	private float _timeScroll = 0.2f;

	private float _amountMove = 1500f;

	private float _delayTime = 0.1f;

	private Vector3 _destPos;

	private GameObject _obj;

	private EventDelegate finishEventDelegate;

	private float _startScrollTime;

	private static bool IsCampaignPlayable(string id)
	{
		return GameData.Instance.GetCampaign(id).IsAvailable && !UserState.Instance.GetCampaignInCurrentGameMode(id).IsLocked;
	}

	private void Awake()
	{
		cellTypePrefab = Resources.Load(ResourcesFolderPathHelper.GetFullPath(ResourcesFilesConsts.INITSCREEN_CELL_PREFAB, ResourcesFolderPathHelper.UI)) as GameObject;
		cellCampaignTypePrefab = Resources.Load(ResourcesFolderPathHelper.GetFullPath(ResourcesFilesConsts.INITSCREEN_CAMPAIGN_CELL_PREFAB, ResourcesFolderPathHelper.UI)) as GameObject;
		if (typeGameCellsParent != null)
		{
			typeGameCellsParentGrid = typeGameCellsParent.GetComponent<UIGrid>();
			if (typeGameCellsParent.parent != null)
			{
				typeGameCellsParentPanel = typeGameCellsParent.parent.GetComponent<UIPanel>();
				typeGameCellsParentScrollView = typeGameCellsParent.parent.GetComponent<UIScrollView>();
			}
			typeGameCellsParentUICenterOnChild = typeGameCellsParent.GetComponent<UICenterOnChild>();
		}
		if (worldsCellsParent != null)
		{
			worldsCellsParentGrid = worldsCellsParent.GetComponent<UIGrid>();
			if (worldsCellsParent.parent != null)
			{
				worldsCellsParentPanel = worldsCellsParent.parent.GetComponent<UIPanel>();
				worldsCellsParentScrollView = worldsCellsParent.parent.GetComponent<UIScrollView>();
			}
			worldsCellsParentUICenterOnChild = worldsCellsParent.GetComponent<UICenterOnChild>();
		}
	}

	private void OnEnable()
	{
		if (ServiceLocator.IsValid && ServiceLocator.Instance.HttpManager != null)
		{
			ServiceLocator.Instance.HttpManager.FacebookLinkAcceptedEvent += ReloadInitScreen;
		}
		string fst = (GameData.Instance != null && GameData.Instance.GetGlobalByKey("first_session_tutorial") != null)
			? GameData.Instance.GetGlobalByKey("first_session_tutorial").Value : "ep1";
		levelReached = (UserState.Instance != null) ? UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, fst) : 1;
		firstLevelTutorial = (GameData.Instance != null && GameData.Instance.GetGlobalByKey("first_level_tutorial") != null)
			? GameData.Instance.GetGlobalByKey("first_level_tutorial").AsInt : 1;
	}

	private void OnDisable()
	{
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.HttpManager.FacebookLinkAcceptedEvent -= ReloadInitScreen;
		}
	}

	public void CancelDownload()
	{
		TextureReferenceController.Instance.RemoveCallbacks();
		NodemapScenesController.Instance.ShowLoading(false);
	}

	private InitScreenGameCellController CreateCard(GAMEMODE mode, string cardName = "")
	{
		GameObject gameObject = NGUITools.AddChild(typeGameCellsParent.gameObject, cellTypePrefab);
		cardName = ((!string.IsNullOrEmpty(cardName)) ? cardName : mode.ToString());
		gameObject.name = "TypeGameCell_" + cardName;
		gameObject.SetActive(true);
		return gameObject.GetComponent<InitScreenGameCellController>();
	}

	private InitScreenCampaignCellController CreateCampaignCard()
	{
		GameObject gameObject = NGUITools.AddChild(typeGameCellsParent.gameObject, cellCampaignTypePrefab);
		gameObject.name = "TypeGameCell_1";
		gameObject.SetActive(true);
		return gameObject.GetComponent<InitScreenCampaignCellController>();
	}

	private static void ThrowTutorialFirstSession()
	{
		TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FIRST_SESSION);
	}

	private static void ThrowTutorialFastTrack()
	{
		TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FAST_TRACK);
	}

	private static void ThrowTutorialUnlockPremiumEpisode()
	{
		TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE);
	}

	private static bool IsFirstSessionTutorial()
	{
		return UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FIRST_SESSION).IdRootTutorial);
	}

	private static bool IsUnlockPremiumEpisodeTutorialAvailable()
	{
		TutorialConfigData tutorialConfigData = GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE);
		return UserState.Instance.IsAnyEpisodeReadyToBuy() && tutorialConfigData != null && UserState.Instance.ExistTutorial(tutorialConfigData.IdRootTutorial);
	}

	public void ReloadInitScreen()
	{
		StartCoroutine(WaitAndReload());
	}

	private IEnumerator WaitAndReload()
	{
		yield return null;
		bool throwFastTrackTutorial;
		bool throwFastTrackUnlockingCard;
		CenterEffect centerEffect = CheckTypeGameCells(out throwFastTrackTutorial, out throwFastTrackUnlockingCard);
		if (!throwFastTrackTutorial && !throwFastTrackUnlockingCard)
		{
			PrepareCenterOnChildAnimation(centerEffect);
		}
	}

	private CenterEffect CreateCellsGameType(out bool throwFastTrackTutorial, out bool throwFastTrackUnlockingCard)
	{
		throwFastTrackTutorial = false;
		throwFastTrackUnlockingCard = false;
		if (typecellList.Count != 0)
		{
			return null;
		}
		CenterEffect centerEffect = null;
		base.transform.GetComponentInChildren<UIWidget>().ResetAndUpdateAnchors();
		typeGameCellsParentPanel.ResetAndUpdateAnchors();
		typeGameCellsParentScrollView.ResetPosition();
		List<GameModeData> gameModes = GameData.Instance.GetGameModes();
		gameModes.Sort((GameModeData c1, GameModeData c2) => c1.OrderInLobby.CompareTo(c2.OrderInLobby));
		for (int num = 0; num < gameModes.Count; num++)
		{
			if (!gameModes[num].ShowInLobby)
			{
				continue;
			}
			GameModeUserState gameModeUserState = UserState.Instance.GetGameModeUserState(gameModes[num].Type);
			if (!gameModes[num].ShowInLobby)
			{
				continue;
			}
			GameObject gameObject = null;
			if (gameModes[num].Type == GAMEMODE.EPISODE && !NodeMapHelper.IsFirstSessionEpisodes())
			{
				InitScreenCampaignCellController initScreenCampaignCellController = CreateCampaignCard();
				initScreenCampaignCellController.Init(gameModes[num].Id);
				gameObject = initScreenCampaignCellController.gameObject;
			}
			else
			{
				InitScreenGameCellController initScreenGameCellController = CreateCard(gameModes[num].Type, gameModes[num].Id.ToString());
				if (gameModeUserState == null || (gameModeUserState != null && gameModes[num].ComingSoon))
				{
					initScreenGameCellController.InitCommonCard(gameModes[num].ComingSoon, gameModes[num].Type, gameModes[num].Id);
				}
				else if (gameModes[num].Type != GAMEMODE.NONE)
				{
					initScreenGameCellController.typeGame = gameModes[num].Type;
					initScreenGameCellController.Init(gameModeUserState, gameModes[num].Id);
					UIButton componentInChildren = initScreenGameCellController.Card.transform.GetComponentInChildren<UIButton>();
					if (componentInChildren != null)
					{
						componentInChildren.name = "Button - Enter_" + gameModes[num].Id;
					}
				}
				initScreenGameCellController.SetUnlock(gameModeUserState);
				gameObject = initScreenGameCellController.gameObject;
			}
			typecellList.Add(gameObject);
			bool throwFastTrackTutorial2;
			bool throwFastTrackUnlockingCard2;
			CheckTypeGameCell(gameObject, gameModes[num].Type, gameModeUserState, ref centerEffect, out throwFastTrackTutorial2, out throwFastTrackUnlockingCard2);
			throwFastTrackTutorial |= throwFastTrackTutorial2;
			throwFastTrackUnlockingCard |= throwFastTrackUnlockingCard2;
		}
		typeGameCellsParentGrid.hideInactive = true;
		typeGameCellsParentGrid.Reposition();
		typeGameCellsParentScrollView.ResetPosition();
		return centerEffect;
	}

	private CenterEffect CheckTypeGameCells(out bool throwFastTrackTutorial, out bool throwFastTrackUnlockingCard)
	{
		CenterEffect centerEffect = null;
		throwFastTrackTutorial = false;
		throwFastTrackUnlockingCard = false;
		typeGameCellsParentScrollView.ResetPosition();
		List<GameModeData> gameModes = GameData.Instance.GetGameModes();
		for (int i = 0; i < typecellList.Count; i++)
		{
			GAMEMODE gAMEMODE = GAMEMODE.INVALID;
			GameObject gameObject = null;
			GameModeData gameModeData = null;
			InitScreenGameCellController component = typecellList[i].GetComponent<InitScreenGameCellController>();
			if (component != null)
			{
				gameObject = component.gameObject;
				gAMEMODE = component.typeGame;
				GameModeUserState gameModeUserState = UserState.Instance.GetGameModeUserState(component.typeGame);
				for (int j = 0; j < gameModes.Count; j++)
				{
					if (component.GameModeDataId == gameModes[j].Id)
					{
						gameModeData = gameModes[j];
						break;
					}
				}
				if (gameModeUserState == null || (gameModeUserState != null && gameModeData.ComingSoon))
				{
					component.InitCommonCard(gameModeData.ComingSoon, component.typeGame, gameModeData.Id);
				}
				else if (component.typeGame != GAMEMODE.NONE)
				{
					component.Init(gameModeUserState, gameModeData.Id);
				}
				component.SetUnlock(gameModeUserState);
				bool throwFastTrackTutorial2;
				bool throwFastTrackUnlockingCard2;
				CheckTypeGameCell(gameObject, gAMEMODE, gameModeUserState, ref centerEffect, out throwFastTrackTutorial2, out throwFastTrackUnlockingCard2);
				throwFastTrackTutorial |= throwFastTrackTutorial2;
				throwFastTrackUnlockingCard |= throwFastTrackUnlockingCard2;
				continue;
			}
			InitScreenCampaignCellController component2 = typecellList[i].GetComponent<InitScreenCampaignCellController>();
			gameObject = component2.gameObject;
			gAMEMODE = GAMEMODE.EPISODE;
			for (int k = 0; k < gameModes.Count; k++)
			{
				if (component2.GameModeDataId == gameModes[k].Id)
				{
					gameModeData = gameModes[k];
					break;
				}
			}
			component2.Init(gameModeData.Id);
		}
		typeGameCellsParentGrid.hideInactive = true;
		typeGameCellsParentGrid.Reposition();
		typeGameCellsParentScrollView.ResetPosition();
		return centerEffect;
	}

	private void CheckTypeGameCell(GameObject card, GAMEMODE mode, GameModeUserState gameModeUserState, ref CenterEffect centerEffect, out bool throwFastTrackTutorial, out bool throwFastTrackUnlockingCard)
	{
		throwFastTrackTutorial = false;
		throwFastTrackUnlockingCard = false;
		card.SetActive(true);
		if (IsFirstSessionTutorial() && levelReached == firstLevelTutorial && mode == GAMEMODE.MICRO_SERIES)
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.CROSS_PROMO && !ServiceLocator.Instance.CrossPromotion.ShowCrossPromo())
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.FLASH_OFFER && (!GameData.Instance.OfferManager.CanBeBought || !GameData.Instance.OfferManager.Offer.ShowOfferLobby || GameData.Instance.IsShopOfferActive()))
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.SHOP_OFFER_GEMS && !GameData.Instance.IsGemsIAPOfferActive())
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.SHOP_OFFER_GOLD && !GameData.Instance.IsGoldIAPOfferActive())
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.VIDEO_ADS && (!GameData.Instance.GetVideoAdsData().Enable || !GameData.Instance.GetVideoAdsData().ShowAtLobby || !ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors))
		{
			card.SetActive(false);
		}
		else if (mode == GAMEMODE.FACEBOOK || mode == GAMEMODE.INVITE)
		{
			GlobalData globalByKey = GameData.Instance.GetGlobalByKey("show_facebook_gift");
			if (globalByKey != null && (!globalByKey.AsBool || (globalByKey.AsBool && (UserState.Instance.GivenFacebookGift || HttpConnectionManager.Instance.FacebookIsConnected()))))
			{
				if (mode == GAMEMODE.FACEBOOK)
				{
					card.SetActive(false);
				}
				else if (!GameData.Instance.GetViralityGlobalByKey("enable_gift_for_invited_player", "false").AsBool)
				{
					card.SetActive(false);
				}
			}
			else if (mode == GAMEMODE.INVITE)
			{
				card.SetActive(false);
			}
		}
		else
		{
			card.SetActive(true);
		}
		if (!ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled && (mode == GAMEMODE.FACEBOOK || mode == GAMEMODE.INVITE || mode == GAMEMODE.PROGRESSIVE_INVITE))
		{
			card.SetActive(false);
		}
		if (mode == GAMEMODE.MICRO_SERIES && gameModeUserState.IsUnlocked)
		{
			UserState.Instance.RefreshMicroSerieData();
			fastTrackWidget = card.GetComponent<UIWidget>();
			if (UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FAST_TRACK).IdRootTutorial))
			{
				if (!gameModeUserState.StatusChanged)
				{
					throwFastTrackTutorial = true;
				}
				else
				{
					throwFastTrackUnlockingCard = true;
				}
			}
		}
		else if (mode == GAMEMODE.MULTIPLAYER)
		{
			mode = GAMEMODE.MULTIPLAYER;
		}
		if (centerEffect == null && gameModeUserState != null && gameModeUserState.StatusChanged && mode != GAMEMODE.MICRO_SERIES)
		{
			centerEffect = new CenterEffect();
			centerEffect.target = card;
		}
		if (centerEffect == null && mode == GAMEMODE.PROGRESSIVE_INVITE && GameData.Instance.ProgressiveInviteManager.PendingToClaimCardNodes)
		{
			UIController.Instance.ShowTopBlockScreen();
			UIController.Instance.LockBackButton();
			centerEffect = new CenterEffect();
			centerEffect.target = card;
			centerEffect.onFinishCallback = delegate
			{
				AnimateProgressiveInviteCard(card.GetComponent<InitScreenGameCellController>());
			};
		}
	}

	private void LoadTypeCells()
	{
		bool throwFastTrackTutorial = false;
		bool throwFastTrackUnlockingCard = false;
		CenterEffect centerEffect = null;
		centerEffect = ((typecellList.Count != 0) ? CheckTypeGameCells(out throwFastTrackTutorial, out throwFastTrackUnlockingCard) : CreateCellsGameType(out throwFastTrackTutorial, out throwFastTrackUnlockingCard));
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kSelectModeGame);
		typeGameCellsParentScrollView.ResetPosition();
		typeGameCellsParentGrid.Reposition();
		typeGameCellsParentScrollView.ResetPosition();
		if (IsFirstSessionTutorial())
		{
			if (state != AnimationState.END)
			{
				state = AnimationState.END;
			}
			gameTypeContent.transform.localPosition = new Vector3(0f, gameTypeContent.transform.localPosition.y, 0f);
			ThrowTutorialFirstSession();
		}
		else if (throwFastTrackTutorial && UserState.Instance.ExistTutorial(GameData.Instance.GetTutorialConfigData(TutorialManager.Tutorials.FAST_TRACK).IdRootTutorial))
		{
			if (state != AnimationState.END)
			{
				state = AnimationState.END;
			}
			gameTypeContent.transform.localPosition = new Vector3(0f, gameTypeContent.transform.localPosition.y, 0f);
			UIController.Instance.CheckPopupPriorities(ThrowTutorialFastTrack);
		}
		else if (!IsFirstSessionTutorial() && !throwFastTrackTutorial && !throwFastTrackUnlockingCard)
		{
			PrepareCenterOnChildAnimation(centerEffect);
		}
		else
		{
			SetScrollMove(gameTypeContent);
		}
		UserState.Instance.ProcessGameModesStatus();
	}

	private void PrepareCenterOnChildAnimation(CenterEffect centerEffect)
	{
		if (centerEffect != null && centerEffect.target != null)
		{
			state = AnimationState.END;
			gameTypeContent.transform.localPosition = new Vector3(0f, gameTypeContent.transform.localPosition.y, 0f);
			typeGameCellsParentUICenterOnChild.onFinished = centerEffect.onFinishCallback;
			typeGameCellsParentUICenterOnChild.CenterOnDragonLandMenu(centerEffect.target.transform);
		}
		else
		{
			SetScrollMove(gameTypeContent);
		}
	}

	public void SetContentGivenType(TYPE_UI_SCREEN atype)
	{
		gameTypeContent.SetActive(atype == TYPE_UI_SCREEN.LOBBY);
		selectWorldContent.SetActive(atype == TYPE_UI_SCREEN.EPISODE);
		modeLabel.gameObject.SetActive(atype == TYPE_UI_SCREEN.EPISODE);
		if (atype == TYPE_UI_SCREEN.LOBBY)
		{
			LoadTypeCells();
			return;
		}
		CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
		if (currentCampaign != null)
		{
			TextureReferenceController.Instance.DownloadTexture(DownloadManager.Instance.GetDefinititionImage(currentCampaign.Image));
		}
		if (atype == TYPE_UI_SCREEN.EPISODE)
		{
			modeLabel.SetKey("tid_initScreen_title_" + GameData.Instance.GameMode.ToString().ToUpper(), true);
			if (state != AnimationState.END)
			{
				state = AnimationState.END;
				worldsCellsParent.parent.parent.localPosition = new Vector3(0f, worldsCellsParent.parent.parent.localPosition.y, 0f);
			}
			CheckEpisodeCards();
		}
		worldsCellsParentScrollView.RestrictWithinBounds(false);
	}

	private void CheckEpisodeCards()
	{
		if (cellList.Count == 0)
		{
			CreateEpisodeCards();
		}
		worldsCellsParentScrollView.ResetPosition();
		GameObject gameObject = null;
		GlobalData globalByKey = (GameData.Instance != null) ? GameData.Instance.GetGlobalByKey("center_last_episode") : null;
		bool flag = (globalByKey != null && globalByKey.Value != null) ? globalByKey.Value.ToBool() : false;
		for (int i = 0; i < cellList.Count; i++)
		{
			InitScreenWorldCellController component = cellList[i].GetComponent<InitScreenWorldCellController>();
			CampaignPhaseUserState campaign = UserState.Instance.GetCampaign(GAMEMODE.EPISODE, component.IdCampaing);
			component.SetUnlock(campaign);
			bool flag2 = GameData.Instance.GetEpisodeLevelFromID(UserState.Instance.MaxLevelReached).Key > 2 && component.IdCampaing == UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE) && flag;
			if (gameObject == null && campaign != null && (campaign.StatusChanged || flag2))
			{
				gameObject = component.gameObject;
			}
		}
		worldsCellsParentGrid.Reposition();
		worldsCellsParentScrollView.ResetPosition();
		if (gameObject != null)
		{
			worldsCellsParentUICenterOnChild.CenterOnDragonLandMenu(gameObject.transform);
		}
		else
		{
			SetScrollMove(selectWorldContent);
		}
		if (IsUnlockPremiumEpisodeTutorialAvailable())
		{
			ThrowTutorialUnlockPremiumEpisode();
		}
		UserState.Instance.ProcessCampaignsStatus();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kSelectEpisodeCampaign);
	}

	private void ChangeCard(Transform newCard, Transform oldCard)
	{
		InitScreenWorldCellController card = oldCard.GetComponent<InitScreenWorldCellController>();
		card.Card.color = Color.grey;
		card.title.color = Color.grey;
		UIController.Instance.ShowTopBlockScreen();
		worldsCellsParentUICenterOnChild.onFinished = delegate
		{
			StartCoroutine(UnlockPremiumCard(card, newCard));
		};
		worldsCellsParentUICenterOnChild.CenterOnDragonLandMenu(oldCard);
	}

	private IEnumerator UnlockPremiumCard(InitScreenWorldCellController oldCard, Transform newCard)
	{
		UICenterOnChild worldsCellParent = worldsCellsParentUICenterOnChild;
		worldsCellParent.onFinished = null;
		float time = 1f;
		_changeColorCard = StartCoroutine(oldCard.ChangeColorFromTo(oldCard.Card, time, Color.grey, Color.white));
		_changeColorTitle = StartCoroutine(oldCard.ChangeColorFromTo(oldCard.title, time, Color.grey, Color.white));
		yield return new WaitForSeconds(0.25f);
		if (oldCard.WhiteFlare != null)
		{
			oldCard.WhiteFlare.Show(0.16f);
			yield return new WaitForSeconds(0.08f);
		}
		GameObject particle = Object.Instantiate(Resources.Load("GUI/Particle Item_take_GUI")) as GameObject;
		particle.transform.parent = oldCard.transform;
		particle.transform.ChangeLayerAndChildrens(oldCard.gameObject.layer);
		particle.transform.localPosition = Vector3.zero;
		particle.transform.localScale = Vector3.one;
		particle.transform.localRotation = Quaternion.identity;
		particle.transform.parent = oldCard.transform.parent;
		if (_changeColorCard != null)
		{
			StopCoroutine(_changeColorCard);
		}
		_changeColorCard = null;
		if (_changeColorTitle != null)
		{
			StopCoroutine(_changeColorTitle);
		}
		_changeColorTitle = null;
		SwapCards(newCard, oldCard.transform);
		yield return new WaitForSeconds(0.16f);
		GameObject panel = new GameObject();
		panel.AddComponent<UIPanel>().depth = 100;
		panel.transform.SetParent(modeLabel.transform);
		panel.transform.localPosition = Vector3.zero;
		panel.transform.localScale = Vector3.one;
		panel.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		GameObject particleConfettiExp = Object.Instantiate(Resources.Load("PFX_Confetti_Premium"), Vector3.zero, Quaternion.identity) as GameObject;
		particleConfettiExp.transform.ChangeLayerAndChildrens(panel.gameObject.layer);
		Object.Destroy(particleConfettiExp, 3f);
		Object.Destroy(panel, 3.1f);
	}

	private void SwapCards(Transform newCard, Transform oldCard)
	{
		int num = 0;
		for (int i = 0; i < worldsCellsParent.childCount && !(worldsCellsParent.GetChild(i) == oldCard); i++)
		{
			num++;
		}
		for (int j = 0; j < cellList.Count; j++)
		{
			if (cellList[j].gameObject == oldCard.gameObject)
			{
				cellList[j] = newCard.gameObject;
			}
		}
		newCard.gameObject.SetActive(true);
		newCard.SetParent(worldsCellsParent);
		newCard.SetSiblingIndex(num);
		newCard.transform.localPosition = oldCard.localPosition;
		newCard.transform.localScale = Vector3.one;
		oldCard.GetComponent<CardAssetReferenceComponent>().OverrideUnloadTexture(true);
		Object.DestroyObject(oldCard.gameObject);
		iTween.PunchScale(newCard.gameObject, iTween.Hash("amount", new Vector3(-0.3f, -0.3f, 0f), "time", 1f, "ignoretimescale", true));
		iTween.ShakeRotation(newCard.gameObject, iTween.Hash("amount", Vector3.forward * 5f, "time", 0.5f, "ignoretimescale", true, "delay", 0.05f));
		UIController.Instance.HideTopBlockScreen();
	}

	private void CreateEpisodeCards()
	{
		if (cellList.Count != 0)
		{
			return;
		}
		List<string> list = new List<string>(GameData.Instance.Episodes.Keys);
		worldsCellsParentPanel.ResetAndUpdateAnchors();
		worldsCellsParentScrollView.ResetPosition();
		for (int i = 0; i < list.Count; i++)
		{
			CampaignPhaseUserState campaign = UserState.Instance.GetCampaign(GAMEMODE.EPISODE, list[i]);
			CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(GAMEMODE.EPISODE, list[i]);
			if (campaign2 != null && campaign2.IsVisbleEpisode)
			{
				GameObject gameObject = null;
				GameObject gameObject2 = NGUITools.AddChild(prefab: (!NodeMapHelper.IsPremiumEpisodeLock(list[i], campaign)) ? cellWorldPrefab : cellWorldPrefabPremium, parent: worldsCellsParent.gameObject);
				gameObject2.name = "EpisodeCell_" + i;
				gameObject2.SetActive(true);
				InitScreenWorldCellController component = gameObject2.GetComponent<InitScreenWorldCellController>();
				component.Init(GAMEMODE.EPISODE, list[i], campaign, ChangeCard, cellWorldPrefab);
				GameObject unlocked = component.unlocked;
				if (unlocked != null)
				{
					unlocked.name = "Button - Enter_" + i;
				}
				cellList.Add(gameObject2);
			}
		}
		worldsCellsParentGrid.hideInactive = true;
		worldsCellsParentGrid.Reposition();
		worldsCellsParentScrollView.ResetPosition();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kSelectEpisodeCampaign);
	}

	private void AnimateProgressiveInviteCard(InitScreenGameCellController card)
	{
		InitScreenGameCellController component = card.gameObject.GetComponent<InitScreenGameCellController>();
		component.PlayProgressiveInviteClaimAnimation(GameData.Instance.ProgressiveInviteManager.ClaimedFriends, OnAnimateProgressiveInivteCardFinished);
	}

	private void OnAnimateProgressiveInivteCardFinished()
	{
		ProgressiveInviteManager progressiveInviteManager = GameData.Instance.ProgressiveInviteManager;
		ProgressiveInviteManager.Node currentNode = progressiveInviteManager.CurrentNode;
		progressiveInviteManager.PendingToClaimCardNodes = false;
		progressiveInviteManager.ClaimFriend();
		if (currentNode.isDragon || currentNode.isSkin)
		{
			NodemapScenesController.Instance.ShopFullScreenUI.SetDirty();
		}
		UIController.Instance.UnLockBackButton();
		UIController.Instance.HideTopBlockScreen();
	}

	private void SetScrollMove(GameObject obj)
	{
		_destPos = new Vector3(0f, obj.transform.localPosition.y, 0f);
		state = AnimationState.WAIT;
		obj.transform.localPosition = _destPos + new Vector3(_amountMove, 0f, 0f);
		_startTime = Time.time;
		_startScrollTime = _startTime + _delayTime;
	}

	private void Update()
	{
		if (state == AnimationState.END)
		{
			return;
		}
		GameObject gameObject = ((NodemapScenesController.currentScreen != TYPE_UI_SCREEN.LOBBY) ? worldsCellsParent.parent.parent.gameObject : typeGameCellsParent.parent.parent.gameObject);
		if (state == AnimationState.INIT)
		{
			gameObject.transform.localPosition = new Vector3(0f, gameObject.transform.localPosition.y, 0f);
			state = AnimationState.END;
		}
		else if (state == AnimationState.WAIT)
		{
			gameObject.transform.localPosition = _destPos + new Vector3(_amountMove, 0f, 0f);
			if (Time.time >= _startTime + _delayTime)
			{
				state = AnimationState.DURING;
			}
		}
		else if (state == AnimationState.DURING)
		{
			float x = Mathf.Lerp(_amountMove, 0f, (Time.time - _startScrollTime) / _timeScroll);
			gameObject.transform.localPosition = new Vector3(x, _destPos.y, 0f);
			if (Time.time >= _startScrollTime + _timeScroll)
			{
				gameObject.transform.localPosition = new Vector3(0f, _destPos.y, 0f);
				state = AnimationState.END;
			}
		}
	}

	public override void OnBack()
	{
		NodemapScenesController.Instance.OnBack();
	}
}
