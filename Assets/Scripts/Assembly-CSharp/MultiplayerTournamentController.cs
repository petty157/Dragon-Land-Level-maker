using System.Collections;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

public class MultiplayerTournamentController : ScreenController
{
	public HeartLivesTime HeartLivesTime;

	public UILabel remainingTimeLabelText;

	public UILabel remainingTimeLabel;

	public UILabel positionLabel;

	public UILabel pointsLabel;

	public UILabel streakLabel;

	public UILabel positionLabelLabel;

	public UILabel pointsLabelLabel;

	public UILabel streakLabelLabel;

	public UISprite category;

	public UILabel categoryLabel;

	public UISprite triangleUpSprite;

	public UISprite triangleDownSprite;

	public UISprite equalSprite;

	public GameObject TimeBackSprite;

	private ZoomRotateObject zoomRotate;

	public GameObject containerDragon;

	public UILabel levelLabel;

	public UILabel dragonNameLabel;

	public GameObject LoadingSprite;

	public GameObject GeneralSpinner;

	public GameObject positionSpinner;

	public GameObject pointsSpinner;

	private GameObject _dragon3D;

	private bool _isPrefabLoaded;

	private bool _isSkinLoaded;

	public GameObject playButton;

	public UIButton infoButton;

	public UIButton rewardButton;

	public UIButton ChangeDragonButton;

	public UIButton QuestionButton;

	public UIButton ChangeNameButton;

	private bool _levelsRequiredSucceed;

	private float _updateTime = 60f;

	private float _remainingTime;

	private bool _tournamentActive;

	private bool _isAllDataLoaded;

	private int _dragonId = -1;

	private int _dragonSkin = -1;

	private DragonData _dragonData;

	private bool finished;

	public override void ReloadData()
	{
		ReloadDragon();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenMultiplayer);
	}

	private void EnableSpinner(bool enable)
	{
		GeneralSpinner.SetActive(enable);
	}

	private void ShowTournamentInfo()
	{
		if (!(this != null))
		{
			return;
		}
		EnableButtons(true);
		RankingType rankingType = RankingType.NONE;
		rankingType = ((!_tournamentActive) ? PopupMPTournamentInfoController.GetRankingType(UserState.Instance.PreviousTournamentCategoryType, MPTournamentStates.LAST) : PopupMPTournamentInfoController.GetRankingType(UserState.Instance.CurrentTournamentCategoryType, MPTournamentStates.TOURNAMENT));
		string text = "-";
		string text2 = "-";
		if (rankingType != RankingType.NONE)
		{
			RankingData rankingData = GameData.Instance.GetRankingData();
			if (rankingData != null)
			{
				RankingCellData userRankingData = rankingData.GetUserRankingData(rankingType);
				if (userRankingData != null)
				{
					if (userRankingData.position != -1)
					{
						text = PrototypeHelper.FormatValueWithPoints(userRankingData.position);
					}
					if (userRankingData.points != -1)
					{
						text2 = PrototypeHelper.FormatValueWithPoints(userRankingData.points);
					}
				}
			}
		}
		positionSpinner.gameObject.SetActive(false);
		positionLabel.SetText(text);
		ShowPromotionDemotion(_tournamentActive);
		pointsSpinner.gameObject.SetActive(false);
		pointsLabel.SetText(text2);
	}

	private void ShowPromotionDemotion(bool show)
	{
		RankingCellData rankingCellData = null;
		if (show)
		{
			rankingCellData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(UserState.Instance.CurrentTournamentCategoryType, MPTournamentStates.TOURNAMENT));
		}
		else if (UserState.Instance.PreviousTournamentCategory != -1)
		{
			rankingCellData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(UserState.Instance.PreviousTournamentCategoryType, MPTournamentStates.LAST));
		}
		if (rankingCellData != null)
		{
			MPPromotion promotion = (MPPromotion)rankingCellData.promotion;
			triangleUpSprite.gameObject.SetActive(promotion == MPPromotion.PROMOTION && UserState.Instance.CurrentTournamentCategoryType != MPCategory.GOLD);
			triangleDownSprite.gameObject.SetActive(promotion == MPPromotion.DEMOTION && UserState.Instance.CurrentTournamentCategoryType != MPCategory.BRONZE);
			equalSprite.gameObject.SetActive(promotion == MPPromotion.EQUAL);
		}
		else
		{
			triangleUpSprite.gameObject.SetActive(false);
			triangleDownSprite.gameObject.SetActive(false);
			equalSprite.gameObject.SetActive(false);
		}
	}

	private string GetCategoryTexture(int categoryIndex)
	{
		switch (categoryIndex)
		{
		case 0:
			return "ic-bronze";
		case 1:
			return "ic-silver";
		case 2:
			return "ic-gold";
		default:
			return null;
		}
	}

	private string GetCategoryName(int categoryIndex)
	{
		switch (categoryIndex)
		{
		case 0:
			return "tid_tournament_category_name_bronze";
		case 1:
			return "tid_tournament_category_name_silver";
		case 2:
			return "tid_tournament_category_name_gold";
		default:
			return string.Empty;
		}
	}

	private Color GetCategoryColor(int categoryIndex)
	{
		switch (categoryIndex)
		{
		case 0:
			return new Color(49f / 85f, 8f / 51f, 0.05490196f);
		case 1:
			return new Color(0.34509805f, 0.42745098f, 7f / 15f);
		case 2:
			return new Color(0.59607846f, 39f / 85f, 1f / 85f);
		default:
			return new Color(0f, 0f, 0f);
		}
	}

	private void FinishedLoadingData()
	{
		bool flag = false;
		if (this != null)
		{
			EnableSpinner(false);
			_tournamentActive = GameData.Instance.IsAnyTournamentActive();
			flag = true;
			HttpConnectionManager.Instance.SendGetAllTournaments(ShowTournamentInfo);
			if (!flag)
			{
				positionSpinner.gameObject.SetActive(false);
				positionLabel.SetText("-");
				ShowPromotionDemotion(_tournamentActive);
				pointsSpinner.gameObject.SetActive(false);
				pointsLabel.SetText("-");
			}
			ShowTournamentTime(_tournamentActive);
			EnableTournamentPlayButton(_tournamentActive);
			if (_tournamentActive)
			{
				category.gameObject.SetActive(true);
				category.spriteName = GetCategoryTexture(UserState.Instance.CurrentTournamentCategory);
				categoryLabel.SetKey(GetCategoryName(UserState.Instance.CurrentTournamentCategory), true);
				categoryLabel.color = GetCategoryColor(UserState.Instance.CurrentTournamentCategory);
			}
			else
			{
				category.gameObject.SetActive(true);
				category.spriteName = GetCategoryTexture(UserState.Instance.PreviousTournamentCategory);
				categoryLabel.SetKey(GetCategoryName(UserState.Instance.PreviousTournamentCategory), true);
				categoryLabel.color = GetCategoryColor(UserState.Instance.PreviousTournamentCategory);
			}
			if (!positionLabelLabel.gameObject.activeSelf)
			{
				positionLabelLabel.gameObject.SetActive(true);
				positionSpinner.gameObject.SetActive(true);
			}
			if (!pointsLabelLabel.gameObject.activeSelf)
			{
				pointsLabelLabel.gameObject.SetActive(true);
				pointsSpinner.gameObject.SetActive(true);
			}
			streakLabelLabel.gameObject.SetActive(true);
			streakLabel.SetText(UserState.Instance.MultiplayerWinsInARow.ToString());
			_isAllDataLoaded = true;
		}
	}

	public void FinishedLoadingDataWithError()
	{
		if (this != null)
		{
			UIController.Instance.PopUntil(POPUP_TYPE.BASE);
			OnClose();
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer);
		}
	}

	private void LoadTournament()
	{
		_isAllDataLoaded = false;
		UpdateLabelWithUserName();
		EnableTournamentPlayButton(false);
		EnableButtons(false);
		triangleUpSprite.gameObject.SetActive(false);
		triangleDownSprite.gameObject.SetActive(false);
		equalSprite.gameObject.SetActive(false);
		positionSpinner.SetActive(false);
		pointsSpinner.SetActive(false);
		category.gameObject.SetActive(false);
		TimeBackSprite.SetActive(false);
		positionLabelLabel.gameObject.SetActive(false);
		positionLabel.Clear();
		pointsLabelLabel.gameObject.SetActive(false);
		pointsLabel.Clear();
		streakLabelLabel.gameObject.SetActive(false);
		streakLabel.Clear();
		EnableSpinner(true);
		NodemapScenesController.Instance.SendTournamentFinishedCommand(true, true, GetTournamentInfo, FinishedLoadingDataWithError);
	}

	private void OnEnable()
	{
		ValidateMultiplayerLevels();
		LoadTournament();
	}

	private void GetTournamentInfo(Error err, AttrDic dic)
	{
		if (this != null)
		{
			HttpConnectionManager.Instance.SendGetTournamentInfo(FinishedLoadingData, FinishedLoadingDataWithError, 15f);
		}
	}

	private void EnableTournamentPlayButton(bool enable)
	{
		UIButton component = playButton.GetComponent<UIButton>();
		if (component != null)
		{
			component.isEnabled = enable;
		}
	}

	private void EnableButtons(bool enable)
	{
		infoButton.isEnabled = enable;
		rewardButton.isEnabled = enable;
	}

	private void EnableChangeButton(bool enable)
	{
		UIButton component = playButton.GetComponent<UIButton>();
		if (component != null)
		{
			component.isEnabled = enable;
		}
	}

	private void ShowTournamentTime(bool show)
	{
		if (_tournamentActive)
		{
			TimeBackSprite.SetActive(true);
			remainingTimeLabelText.SetKey("tid_tournament_hud_remaning_time_label");
			_remainingTime = GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLogin();
		}
		else
		{
			_remainingTime = GameData.Instance.GetNextTournamentTimeRemaining();
			if (_remainingTime >= 0f)
			{
				TimeBackSprite.SetActive(true);
				remainingTimeLabelText.SetKey("tid_tournament_hud_next_tournament_time_label");
			}
			else
			{
				TimeBackSprite.SetActive(false);
				if (!finished)
				{
					finished = true;
					LoadTournament();
				}
			}
		}
		remainingTimeLabel.SetText(PrototypeHelper.FormatTournamentTime(_remainingTime));
	}

	private void ShowFinishedTournamentMessage(bool show)
	{
		if (show)
		{
			UIController.Instance.PopUntil(POPUP_TYPE.BASE);
			OnClose();
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.TournamentFinished);
		}
	}

	private void ValidateMultiplayerLevels()
	{
		StopAllCoroutines();
		List<string> list = new List<string>();
		List<LevelMpData> levelsMultiplayer = GameData.Instance.GetLevelsMultiplayer();
		for (int i = 0; i < levelsMultiplayer.Count; i++)
		{
			LevelMpData levelMpData = levelsMultiplayer[i];
			if (levelMpData != null && (levelMpData.AlwaysDownload || UserState.Instance.CanPlayLevelMultiplayerByCategory(levelMpData)) && ServiceLocator.Instance.LoadingManager.IsDownloadLevelRequired(levelMpData.SceneName))
			{
				list.Add(levelMpData.SceneName);
			}
		}
		_levelsRequiredSucceed = list.Count.Equals(0);
		StartCoroutine(StartDownload(list));
	}

	private IEnumerator StartDownload(List<string> levelsToDownload)
	{
		for (int i = 0; i < levelsToDownload.Count; i++)
		{
			UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL);
			ServiceLocator.Instance.LoadingManager.StartDownload(levelsToDownload[i], false, false);
			while (ServiceLocator.Instance.LoadingManager.IsDownloading(levelsToDownload[i]))
			{
				yield return null;
			}
			if (!ServiceLocator.Instance.LoadingManager.HasCurrentDownloadSucceed())
			{
				_levelsRequiredSucceed = false;
				yield break;
			}
		}
		DownloadScenesInBackgroundManager.Instance.Stop();
		_levelsRequiredSucceed = true;
	}

	private void Update()
	{
		if (!_isAllDataLoaded)
		{
			return;
		}
		if (_tournamentActive)
		{
			if (finished)
			{
				finished = false;
			}
			_updateTime += Time.deltaTime;
			if (_updateTime >= 1f)
			{
				ShowTournamentTime(_tournamentActive);
				EnableTournamentPlayButton(_tournamentActive);
				_tournamentActive = GameData.Instance.IsAnyTournamentActive();
				ShowFinishedTournamentMessage(!_tournamentActive);
				_updateTime = 0f;
			}
		}
		else
		{
			_updateTime += Time.deltaTime;
			if (_updateTime >= 1f)
			{
				ShowTournamentTime(_tournamentActive);
				EnableTournamentPlayButton(_tournamentActive);
				_tournamentActive = GameData.Instance.IsAnyTournamentActive();
				_updateTime = 0f;
			}
		}
	}

	public override void OnBack()
	{
		NodemapScenesController.Instance.SendTournamentFinishedCommand(false, false, null, null);
		NodemapScenesController.Instance.OnBack();
	}

	public override void OnClose()
	{
		UIController.Instance.HideSpin();
		GameData.Instance.GameMode = GAMEMODE.MULTIPLAYER;
		OnBack();
	}

	public void OnInfo()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MultiplayerInfo);
	}

	public void OnChange()
	{
		NodemapScenesController.Instance.commonElementsObj.DragonBookSelector.Open(zoomRotate);
	}

	public void OnInfoTournament()
	{
		PopupMPTournamentInfoController popupMPTournamentInfoController = (PopupMPTournamentInfoController)UIController.Instance.Push(POPUP_TYPE.TOURNAMENT_INFO);
		popupMPTournamentInfoController.Initialize();
	}

	public void OnRewardTournament()
	{
		PopupMPTournamentInfoController popupMPTournamentInfoController = (PopupMPTournamentInfoController)UIController.Instance.Push(POPUP_TYPE.TOURNAMENT_INFO);
		popupMPTournamentInfoController.Initialize(true);
	}

	private void ShowTopBlockScreen(bool show)
	{
		if (UIController.Instance != null)
		{
			if (show)
			{
				UIController.Instance.ShowTopBlockScreen();
			}
			else
			{
				UIController.Instance.HideTopBlockScreen();
			}
		}
	}

	public void OnPlay()
	{
		UIController.Instance.LockBackButton();
		ShowTopBlockScreen(true);
		if (!_levelsRequiredSucceed)
		{
			ValidateMultiplayerLevels();
			ShowTopBlockScreen(false);
		}
		else if (!UserState.Instance.IsDragonPlayerLoaded())
		{
			if (UserState.Instance.PlayerDragonError() == null)
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON);
			}
			else
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED);
			}
			ShowTopBlockScreen(false);
		}
		else if (UserState.Instance.HasNoLives)
		{
			ShowTopBlockScreen(false);
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives();
		}
		else if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			NodemapScenesController.Instance.commonElementsObj.StartLoseHeartAnimation(playButton.transform, delegate
			{
				ServiceLocator.Instance.LoadingManager.LoadLevel("MultiplayerLobbyMatchmaking4Players");
			});
			ProxyPadController.Instance.PadNavigation.DisableFocus();
		}
	}

	public void OnInviteFriends()
	{
		if (!_levelsRequiredSucceed)
		{
			ValidateMultiplayerLevels();
		}
		else if (!UserState.Instance.IsDragonPlayerLoaded())
		{
			if (UserState.Instance.PlayerDragonError() == null)
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON);
			}
			else
			{
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_DRAGON_FAILED);
			}
		}
	}

	public void OnChangeNamePressed()
	{
		PopUpChangeName popUpChangeName = UIController.Instance.Push(POPUP_TYPE.CHANGE_NAME) as PopUpChangeName;
		if ((bool)popUpChangeName)
		{
			popUpChangeName.ChangeNameEvent += OnChangeName;
		}
	}

	private void OnChangeName()
	{
		if (this != null)
		{
			UpdateLabelWithUserName();
		}
	}

	private void UpdateLabelWithUserName()
	{
		dragonNameLabel.SetText(HttpConnectionManager.Instance.GetUserName());
	}

	public void ShowDragon()
	{
		InitLoading();
		if (_dragon3D != null)
		{
			Object.DestroyImmediate(_dragon3D);
		}
		_dragon3D = Object.Instantiate(ResourcesEx.Load(_dragonData.PrefabGUIName)) as GameObject;
		_dragon3D.transform.parent = containerDragon.transform;
		_dragon3D.transform.localPosition = Vector3.zero;
		_dragon3D.transform.localScale = Vector3.one * 130f;
		_dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * 121f);
		_dragon3D.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2);
		zoomRotate = _dragon3D.AddComponent<ZoomRotateObject>();
		SetupLoadingDragon();
		levelLabel.SetText(GameData.Instance.GetDragonLevel(_dragonId).ToString());
	}

	public void ReloadDragon()
	{
		bool flag = _dragonId != UserState.Instance.CurrentDragonID;
		bool flag2 = _dragonSkin != UserState.Instance.GetSelectedSkin(UserState.Instance.CurrentDragonID);
		_dragonId = UserState.Instance.CurrentDragonID;
		_dragonSkin = UserState.Instance.GetSelectedSkin(UserState.Instance.CurrentDragonID);
		_dragonData = GameData.Instance.GetDragonById(_dragonId);
		if (flag || _dragon3D == null || flag2)
		{
			ShowDragon();
		}
	}

	private void InitLoading()
	{
		_isPrefabLoaded = false;
		_isSkinLoaded = false;
		EnableLoading(true);
	}

	private void PrefabLoaded()
	{
		_isPrefabLoaded = true;
		EvaluateLoading();
	}

	private void SkinLoaded()
	{
		_isSkinLoaded = true;
		EvaluateLoading();
	}

	private void EvaluateLoading()
	{
		if (_isPrefabLoaded && _isSkinLoaded)
		{
			EnableLoading(false);
		}
	}

	private void EnableLoading(bool enable)
	{
		if (LoadingSprite != null)
		{
			LoadingSprite.SetActive(enable);
		}
	}

	private void SetupLoadingDragon()
	{
		if (!(_dragon3D != null))
		{
			return;
		}
		PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(_dragon3D.transform);
		if (componentInChildrenRecursive != null)
		{
			if (componentInChildrenRecursive.IsAssetLoaded)
			{
				_isPrefabLoaded = true;
				EvaluateLoading();
			}
			else
			{
				componentInChildrenRecursive.AssetLoadedEvent += PrefabLoaded;
			}
		}
		SkinEffect component = _dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			if (component.IsAssetLoaded)
			{
				_isSkinLoaded = true;
				EvaluateLoading();
			}
			else
			{
				component.AssetLoadedEvent += SkinLoaded;
			}
		}
	}

	public void OpenShopHearths()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			if (UserState.Instance.HasNoLives)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives();
			}
			else
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ClickMoreLives();
			}
		}
	}
}
