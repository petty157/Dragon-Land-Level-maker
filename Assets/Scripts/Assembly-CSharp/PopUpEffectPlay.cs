using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PopUpEffectPlay : ViewController
{
	private const int MAX_NUMER_OF_DRAGONS_WITH_SAME_SKILL = 3;

	private const float REMARK_TIME = 1f;

	public UIWidget containerRequirementPopUpWorld;

	public UIWidget containerRequirementPopUpKeys;

	public UI3DDragonLoader containerDragon;

	public LevelBadgeController levelBadge;

	public UIButton buttonClose;

	public UILabel labelPlay;

	public UILabel levelTitleLabel;

	public UILabel recommendationLabel;

	public UILabel recommendationDragonLabel;

	public UILabel dragonHealthLabel;

	public UILabel recommendRequiredLabel;

	public UISprite heartSprite;

	public UISprite tickSprite;

	public UISprite xSprite;

	public UISprite prohibitedSprite;

	public UISprite remarkSprite;

	public UILabel labelKeyObtained;

	public UISprite collectablesBack;

	public UIButton changeDragonButton;

	public UIButton buyDragonButton;

	public GameObject amountRedCrystal;

	public GameObject amountKey;

	public GameObject amountGems;

	public GameObject auxPoint1;

	public GameObject auxPoint2;

	public UIFlare flare;

	public UITexture TextureGoal;

	public GameObject SpriteReward;

	public UIGrid GridCollectableItems;

	public GameObject DifficultyWidget;

	public UILabel DifficultyLabel;

	public GameObject normalStatObj;

	public GameObject collectablesObj;

	public GameObject dragonStatObj;

	public UIGrid gridSkilledDragons;

	public UISprite stripObject;

	public GameObject GoalSkill;

	public UITexture TextureGoalSkill;

	private bool _reload;

	private int _currentLevel;

	private LevelData _levelData;

	private DragonRequirements _dragonRequirements;

	private int _prevdragonId = -1;

	private int _dragonId = -1;

	private List<ContainerSkinDragonController> skillDragons = new List<ContainerSkinDragonController>();

	private bool showPopupNeedUpgrade;

	private bool showDragonBuyPopup;

	private bool _canRemark;

	public static PopUpEffectPlay Create()
	{
		GameObject original = Resources.Load("Popups/PopupPlay") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectPlay component = gameObject.GetComponent<PopUpEffectPlay>();
		component.Init();
		return component;
	}

	public override bool CanBeClosed()
	{
		return buttonClose.gameObject.activeSelf;
	}

	public override void Init()
	{
		base.Init();
		if (NodeMapHelper.IsFirstSessionEpisodes())
		{
			buttonClose.gameObject.SetActive(false);
			if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
			{
				UserState.Instance.AddLives(1, true);
			}
		}
		EventDelegate item = new EventDelegate(delegate
		{
			NodemapScenesController.Instance.commonElementsObj.DragonBookSelector.Open();
		});
		changeDragonButton.onWaitPress.Add(item);
		NodeMapController nodeMapController = SharedDataDragon.Instance.nodeMapController;
		if (nodeMapController != null)
		{
			_currentLevel = nodeMapController.GetClickedLevel();
			_levelData = GameData.Instance.GetLevelById(_currentLevel);
			NodeMapHelper.OverrideCurrentLevel = -1;
			CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
			if (currentCampaign != null)
			{
				currentCampaign.LoadingLevel(GameData.Instance.GetLevelById(_currentLevel), false);
			}
			SetDifficultyInfo();
			if (_levelData != null)
			{
				_dragonRequirements = _levelData.DragonRequirements;
				SetCollectableInfo();
				SetRequirementsInfo();
				LoadDragon();
				LoadRequirementInfo();
				if (_currentLevel > 0)
				{
					GetLevelAndGoalsTooltip();
				}
				else if (_currentLevel == -2 || _currentLevel == -1)
				{
					UpdateToComingSoon(true);
				}
			}
			if (NodeMapHelper.IsRewardRoom(_currentLevel) || NodeMapHelper.IsRequiredToSpendKeys(_currentLevel))
			{
				SetRequiredKeysInfo();
			}
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
			{
				SendFunnel();
			}
			SendEvent(string.Empty);
			TutorialManager.Instance.NodeOpened = _currentLevel;
			TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.PLAY_NODE_MAP);
			if (TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.DRAGON_UPGRADE, ShowPopUpPlay))
			{
				buttonClose.gameObject.SetActive(true);
			}
		}
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpPlay);
	}

	public void BuyDragonAtShop()
	{
		SendEvent(GameData.Instance.GetDragonById(_dragonId).Name);
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		SharedDataDragon.Instance.OpenPopupPlayOnBack = true;
		SharedDataDragon.Instance.ShouldCenterDragon = true;
		SharedDataDragon.Instance.CenterDragonId = _dragonId;
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGONS;
		NodemapScenesController.Instance.OpenShop();
	}

	private void OnSelectDragonEvent(object sender, OnSelectDragon e)
	{
		SelectCurrentDragon(e.Id);
		ReloadInfo(e.Id);
	}

	private void SelectCurrentDragon(int dragonId)
	{
		if (dragonId != -1)
		{
			for (int i = 0; i < skillDragons.Count; i++)
			{
				skillDragons[i].SelectDragon(dragonId == skillDragons[i].dragonID);
			}
		}
	}

	private void CreateSkillDragonButtons()
	{
		DestroySkillDragonsButtons();
		List<DragonData> dragonsBySpecialSkill = GameData.Instance.GetDragonsBySpecialSkill(_levelData, 3);
		for (int i = 0; i < dragonsBySpecialSkill.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(gridSkilledDragons.gameObject, Resources.Load(ResourcesFolderPathHelper.GetFullPath(ResourcesFilesConsts.CONTAINER_DRAGON_BUTTON, ResourcesFolderPathHelper.UI)) as GameObject);
			ContainerSkinDragonController component = gameObject.GetComponent<ContainerSkinDragonController>();
			if (component != null)
			{
				component.OnSelectDragon += OnSelectDragonEvent;
				component.setInfo(dragonsBySpecialSkill[i].Id);
				skillDragons.Add(component);
			}
		}
		gridSkilledDragons.Reposition();
	}

	private int SelectFirstRequiredSkillDragon()
	{
		int num = -1;
		ContainerSkinDragonController containerSkinDragonController = skillDragons.Find((ContainerSkinDragonController x) => x.dragonID == _dragonId);
		if (containerSkinDragonController != null)
		{
			SelectCurrentDragon(_dragonId);
			return _dragonId;
		}
		if (skillDragons.Count > 0)
		{
			num = skillDragons[0].dragonID;
		}
		for (int num2 = 0; num2 < skillDragons.Count; num2++)
		{
			if (UserState.Instance.IsDragonOwned(skillDragons[num2].dragonID))
			{
				num = skillDragons[num2].dragonID;
				break;
			}
		}
		SelectCurrentDragon(num);
		return num;
	}

	private void DestroySkillDragonsButtons()
	{
		for (int i = 0; i < skillDragons.Count; i++)
		{
			skillDragons[i].OnSelectDragon -= OnSelectDragonEvent;
			NGUITools.Destroy(skillDragons[i].gameObject);
		}
		skillDragons.Clear();
	}

	private void ShowPopUpPlay()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlay(UserState.Instance.CurrentLevel);
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.LockCamera(true);
	}

	private void SetInfoToObj(GameObject obj, int maxItems, int amountItems)
	{
		UILabel componentInChildren = obj.GetComponentInChildren<UILabel>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = maxItems > 0;
			componentInChildren.SetText(amountItems + "/" + maxItems);
		}
	}

	private void StartRemarkingRequirements()
	{
		remarkSprite.fillAmount = 0f;
		_canRemark = true;
	}

	private void ShowNormalRequirements(bool showTick, bool showX, bool showProhibited, bool showRemark)
	{
		tickSprite.enabled = showTick;
		xSprite.enabled = showX;
		prohibitedSprite.enabled = showProhibited;
		if (showRemark)
		{
			if (base.gameObject.activeSelf)
			{
				StartRemarkingRequirements();
			}
		}
		else
		{
			remarkSprite.fillAmount = 0f;
		}
	}

	private void SetValuesDragonRequirement(bool isOwned, bool overrideDragon = false, int dragonOverrideId = -1)
	{
		float num = 0f;
		float num2 = 0f;
		if (overrideDragon)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonOverrideId);
			num = dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
			num2 = dragonById.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById.StartLevel);
		}
		else if (isOwned)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(_dragonId);
			num = dragonOwnedById.MaxHealth();
			num2 = dragonOwnedById.AttackDamage();
		}
		else
		{
			DragonData dragonById2 = GameData.Instance.GetDragonById(_dragonId);
			num = dragonById2.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById2.StartLevel);
			num2 = dragonById2.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById2.StartLevel);
		}
		dragonHealthLabel.SetText(num.ToString());
		normalStatObj.SetActive(true);
		collectablesObj.SetActive(true);
		dragonStatObj.SetActive(true);
		if (_dragonRequirements.IsDragonRequirement() || overrideDragon)
		{
			changeDragonButton.gameObject.SetActive(false);
			recommendationDragonLabel.SetKey("tid_popup_play_dragon_level", false, (!overrideDragon) ? GameData.Instance.GetDragonById(_dragonId).Name : GameData.Instance.GetDragonById(dragonOverrideId).Name);
		}
		else if (_dragonRequirements.IsSkillRequirement())
		{
			changeDragonButton.gameObject.SetActive(false);
			recommendationDragonLabel.SetKey("tid_popup_play_dragon_skill", false, "tid_dragon_skill_name_" + _dragonRequirements.SkillBasedLevel);
		}
		else
		{
			changeDragonButton.gameObject.SetActive(true);
		}
		recommendationLabel.SetKey(PrototypeHelper.GetDescriptionNameGivenRequirement(_dragonRequirements), false, _dragonRequirements.Value.ToString());
		recommendRequiredLabel.SetKey((!_dragonRequirements.IsStatRequirementMandatory()) ? "Recommended" : "tid_popupplay_required");
		heartSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(num, num2, _dragonRequirements, overrideDragon);
		heartSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
		heartSprite.width = heartSprite.atlas.GetSprite(heartSprite.spriteName).width * heartSprite.height / heartSprite.atlas.GetSprite(heartSprite.spriteName).height;
		if (overrideDragon || _dragonRequirements.IsStatRequirementMandatory())
		{
			recommendRequiredLabel.color = new Color(44f / 51f, 0f, 0f);
			recommendRequiredLabel.effectColor = Color.white;
			recommendRequiredLabel.applyGradient = false;
		}
		if (overrideDragon || PrototypeHelper.DoesDragonComplishRequirement(num, num2, _dragonRequirements))
		{
			showPopupNeedUpgrade = false;
			ShowNormalRequirements(true, false, false, false);
		}
		else
		{
			showPopupNeedUpgrade = true;
			ShowNormalRequirements(false, _dragonRequirements.IsStatRequirementMandatory(), !_dragonRequirements.IsStatRequirementMandatory(), true);
		}
	}

	private void SetValuesRequiredStat()
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(_dragonId);
		dragonHealthLabel.SetText(dragonOwnedById.MaxHealth().ToString());
		normalStatObj.SetActive(true);
		collectablesObj.SetActive(true);
		dragonStatObj.SetActive(false);
		recommendationLabel.SetKey(PrototypeHelper.GetDescriptionNameGivenRequirement(_dragonRequirements), false, _dragonRequirements.Value.ToString());
		heartSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(_dragonRequirements, UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID));
		heartSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
		heartSprite.width = heartSprite.atlas.GetSprite(heartSprite.spriteName).width * heartSprite.height / heartSprite.atlas.GetSprite(heartSprite.spriteName).height;
		showPopupNeedUpgrade = !PrototypeHelper.DoesDragonComplishRequirement(UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID), _dragonRequirements);
		tickSprite.enabled = !showPopupNeedUpgrade;
		xSprite.enabled = showPopupNeedUpgrade && _dragonRequirements.IsStatRequirementMandatory();
		prohibitedSprite.enabled = showPopupNeedUpgrade && !_dragonRequirements.IsStatRequirementMandatory();
		recommendRequiredLabel.SetKey((!_dragonRequirements.IsStatRequirementMandatory()) ? "Recommended" : "tid_popupplay_required");
		if (_dragonRequirements.IsStatRequirementMandatory())
		{
			recommendRequiredLabel.color = new Color(44f / 51f, 0f, 0f);
			recommendRequiredLabel.effectColor = Color.white;
			recommendRequiredLabel.applyGradient = false;
		}
		if (showPopupNeedUpgrade)
		{
			recommendationLabel.color = new Color(44f / 51f, 0f, 0f);
			if (base.gameObject.activeSelf)
			{
				StartRemarkingRequirements();
			}
		}
		else
		{
			recommendationLabel.color = new Color(0.23529412f, 0.23529412f, 0.23529412f);
			remarkSprite.fillAmount = 0f;
		}
	}

	private void LoadRequirementInfo()
	{
		bool flag = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(_dragonId));
		int idDragon = 0;
		showDragonBuyPopup = false;
		if (OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon))
		{
			SetValuesDragonRequirement(flag, true, idDragon);
		}
		else if (_dragonRequirements.IsSkillRequirement() || _dragonRequirements.IsDragonRequirement())
		{
			buyDragonButton.gameObject.SetActive(!flag);
			showDragonBuyPopup = !flag;
			SetValuesDragonRequirement(flag);
		}
		else if (_dragonRequirements.IsStatRequirement())
		{
			SetValuesRequiredStat();
		}
	}

	private void Update()
	{
		ShowRemarkIfNeeded();
	}

	private void ShowRemarkIfNeeded()
	{
		if (remarkSprite != null && _canRemark)
		{
			remarkSprite.fillAmount += Time.deltaTime / 1f;
			_canRemark &= remarkSprite.fillAmount < 1f;
		}
	}

	private void SetDifficultyInfo()
	{
		switch (GameData.Instance.GameplayElementsValues.GetLevelDifficulty(GameData.Instance.GameMode, _currentLevel))
		{
		case GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.EASY:
			DifficultyLabel.SetKey("tid_popupplay_difficulty_low");
			DifficultyLabel.color = new Color(5f / 51f, 35f / 51f, 0f);
			break;
		case GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.MEDIUM:
			DifficultyLabel.SetKey("tid_popupplay_difficulty_normal");
			DifficultyLabel.color = Color.grey;
			break;
		case GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.HARD:
			DifficultyLabel.SetKey("tid_popupplay_difficulty_hard");
			DifficultyLabel.color = new Color(44f / 51f, 0f, 0f);
			break;
		}
		DifficultyWidget.gameObject.SetActive(true);
	}

	private void SetRequirementsInfo()
	{
		if (_dragonId == -1)
		{
			_dragonId = UserState.Instance.CurrentDragonID;
		}
		if (_levelData.DragonRequirements.IsDragonRequirement())
		{
			_dragonId = _dragonRequirements.IdDragon;
		}
		else if (_levelData.DragonRequirements.IsSkillRequirement())
		{
			CreateSkillDragonButtons();
			_dragonId = SelectFirstRequiredSkillDragon();
			stripObject.gameObject.SetActive(true);
			stripObject.height = (int)(((float)skillDragons.Count + 1.3f) * gridSkilledDragons.cellHeight);
		}
	}

	private void SetCollectableInfo()
	{
		int allSpawnResourcesInLevelByTypeAndLevelId = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, _currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId2 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, _currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId3 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, _currentLevel);
		if (allSpawnResourcesInLevelByTypeAndLevelId > 0)
		{
			SetInfoToObj(amountGems, allSpawnResourcesInLevelByTypeAndLevelId, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, _currentLevel));
		}
		else
		{
			NGUITools.Destroy(amountGems);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId2 > 0)
		{
			SetInfoToObj(amountRedCrystal, allSpawnResourcesInLevelByTypeAndLevelId2, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, _currentLevel));
		}
		else
		{
			NGUITools.Destroy(amountRedCrystal);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId3 > 0)
		{
			SetInfoToObj(amountKey, allSpawnResourcesInLevelByTypeAndLevelId3, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, _currentLevel));
		}
		else
		{
			NGUITools.Destroy(amountKey);
		}
		GridCollectableItems.Reposition();
		collectablesObj.SetActive(allSpawnResourcesInLevelByTypeAndLevelId2 > 0 || allSpawnResourcesInLevelByTypeAndLevelId3 > 0);
	}

	private bool HaveDragonUnlock(DragonData dD)
	{
		return UserState.Instance.OwnsDragon(dD) && UserState.Instance.CurrentDragonID == dD.Id;
	}

	private void SetRequiredKeysInfo()
	{
		containerRequirementPopUpKeys.gameObject.SetActive(true);
		containerRequirementPopUpWorld.gameObject.SetActive(false);
		containerRequirementPopUpKeys.GetComponent<PopUpPlayKeyContainerController>().Init(_currentLevel);
	}

	private void GetLevelAndGoalsTooltip()
	{
		if (_currentLevel < 0 || _levelData == null)
		{
			return;
		}
		if (_levelData.IsNormalNode)
		{
			levelTitleLabel.SetKey("tid_nodeinfo_level__title", false, _levelData.lvlworld.ToString(), _levelData.NodeId.ToString(), _levelData.Name);
		}
		else
		{
			levelTitleLabel.SetKey("tid_nodeinfo_level_type__extra", false, _levelData.Name);
		}
		if (_dragonRequirements.IsSkillRequirement())
		{
			TextureGoal.gameObject.SetActive(false);
			GoalSkill.gameObject.SetActive(true);
			TextureGoalSkill.mainTexture = Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(_dragonId).IconName) as Texture;
			return;
		}
		TextureGoal.gameObject.SetActive(_levelData.LevelGameType != LevelData.GameType.NONE && _levelData.LevelGameType != LevelData.GameType.REWARD);
		SpriteReward.SetActive(_levelData.LevelGameType == LevelData.GameType.REWARD);
		GoalSkill.SetActive(false);
		switch (_levelData.LevelGameType)
		{
		case LevelData.GameType.NORMAL:
			TextureGoal.mainTexture = Resources.Load("GameTypes/ic-goal-3d") as Texture;
			break;
		case LevelData.GameType.LATERAL:
			TextureGoal.mainTexture = Resources.Load("GameTypes/ic-goal-2d") as Texture;
			break;
		case LevelData.GameType.RACE:
			TextureGoal.mainTexture = Resources.Load("GameTypes/ic-goal-flag") as Texture;
			break;
		case LevelData.GameType.MULTIPLAYER_GRINDING:
			TextureGoal.mainTexture = Resources.Load("GameTypes/ic-podium") as Texture;
			break;
		case LevelData.GameType.AUTOSCROLL:
			TextureGoal.mainTexture = Resources.Load("GameTypes/ic-autoscroll") as Texture;
			break;
		case LevelData.GameType.BOSS:
			TextureGoal.mainTexture = Resources.Load("GameTypes/ic-boss") as Texture;
			break;
		case LevelData.GameType.BONUS:
			TextureGoal.mainTexture = Resources.Load("GameTypes/ic-goal-bonus") as Texture;
			break;
		case LevelData.GameType.COLLECT_FRUITS:
		case LevelData.GameType.COLLECT_ENEMIES:
		case LevelData.GameType.TIME_ATTACK:
		case LevelData.GameType.REWARD:
			break;
		}
	}

	private void UpdateToComingSoon(bool showMultiplayerText)
	{
		if (showMultiplayerText)
		{
			levelTitleLabel.SetKey("LevelM");
		}
		else
		{
			levelTitleLabel.SetKey("Coming");
		}
		labelPlay.SetKey("Coming");
		labelPlay.transform.parent.GetComponent<UISprite>().color = Color.grey;
		labelPlay.color = Color.grey;
		labelPlay.transform.parent.transform.parent.GetComponent<UIButton>().isEnabled = false;
		changeDragonButton.gameObject.SetActive(false);
	}

	private void ClickButtonPlay()
	{
		showPopupNeedUpgrade &= GameData.Instance.GetRewardRoomByLevel(_currentLevel) == null;
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives();
			return;
		}
		if (showDragonBuyPopup || showPopupNeedUpgrade)
		{
			EventTrackerHelper.OpenStatPopup(_dragonId, 0, _dragonRequirements.StatRequirement.ToString(), PrototypeHelper.GetCurrentValueRequirement(_dragonId, _dragonRequirements), (int)_dragonRequirements.Value);
		}
		if (showDragonBuyPopup)
		{
			PopupGoBuyDragon popupGoBuyDragon = (PopupGoBuyDragon)UIController.Instance.Push(POPUP_TYPE.GO_BUY_DRAGON);
			popupGoBuyDragon.SetDragon(_dragonId);
		}
		else if (showPopupNeedUpgrade)
		{
			UIController.Instance.Push(POPUP_TYPE.UPGRADE_YOUR_DRAGON);
		}
		else if (UserState.Instance.OnPlayLevel(_currentLevel))
		{
			SendEvent("Play");
			LoadLevel();
		}
	}

	public void onclickPlay()
	{
		if (NodeMapHelper.IsRequiredToSpendKeys(_currentLevel))
		{
			UnlockLevel();
			return;
		}
		SendFunnelClickPlay();
		ClickButtonPlay();
	}

	private void LoadLevel()
	{
		updateColliders(false);
		string levelName = GameData.Instance.GetLevelById(_currentLevel).SceneName;
		UserState.Instance.LoadingLevel(_currentLevel);
		SendFunnelOpenLoading();
		SharedDataDragon.Instance.ShowItemsInSpecificLevel = false;
		ServiceLocator.Instance.SocialPictureReference.ClearTextures();
		if (GameData.Instance.HeartSpentOnFail)
		{
			TransitionScreenController.GoToScene(levelName);
			return;
		}
		NodemapScenesController.Instance.commonElementsObj.StartLoseHeartAnimation(labelPlay.transform, delegate
		{
			TransitionScreenController.GoToScene(levelName);
		});
	}

	public void ReloadInfo(int newDragonId)
	{
		_dragonId = newDragonId;
		_reload = true;
		_canRemark = false;
		LoadDragon();
		LoadRequirementInfo();
	}

	public void OnEnable()
	{
		if (_reload)
		{
			Init();
		}
	}

	private void LoadDragon()
	{
		if (UserState.Instance.IsDragonOwned(_dragonId))
		{
			UserState.Instance.ChangeDragon(_dragonId, false);
			if (SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
			}
		}
		int idDragon = -1;
		if (_prevdragonId != _dragonId || OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon))
		{
			if (idDragon != -1)
			{
				_dragonId = idDragon;
			}
			containerDragon.ReloadDragon(_dragonId, UserState.Instance.IsDragonOwned(_dragonId) ? UserState.Instance.GetCurrentSelectedSkin() : 0, "GUILevel5", 130f, 121f, true);
			levelBadge.gameObject.SetActive(!_dragonRequirements.IsSkillRequirement());
			levelBadge.SetLevel(_dragonId);
			_prevdragonId = _dragonId;
		}
	}

	private void UnlockLevel()
	{
		if (UserState.Instance.Keys >= GameData.Instance.GetLevelById(_currentLevel).KeysRequired)
		{
			PopUpPlayKeyContainerController pPKCC = containerRequirementPopUpKeys.GetComponent<PopUpPlayKeyContainerController>();
			CoreoUnlockKeys coreoUnlockKeys = base.gameObject.AddComponent<CoreoUnlockKeys>();
			coreoUnlockKeys.key = pPKCC.KeyPrefab;
			coreoUnlockKeys.flare = flare;
			coreoUnlockKeys.CallbackEnd = delegate
			{
				pPKCC.Unlock();
			};
			MasterAudio.PlaySoundAndForget("LVLElementalDoor");
			if (GameData.Instance.GetRewardRoomByLevel(_currentLevel) != null)
			{
				showPopupNeedUpgrade = false;
				coreoUnlockKeys.ContainerAppear = pPKCC.GiftPrefab;
				coreoUnlockKeys.ContainerDisappear = pPKCC.KeyPrefab;
			}
			else
			{
				coreoUnlockKeys.ContainerAppear = containerRequirementPopUpWorld.gameObject;
				coreoUnlockKeys.ContainerDisappear = containerRequirementPopUpKeys.gameObject;
			}
			UserState.Instance.UnlockLevelWithKeys(_currentLevel);
			if (SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.ReloadNode(_currentLevel);
			}
		}
	}

	public override void OnClose()
	{
		if (!NodeMapHelper.IsFirstSessionEpisodes() || TutorialManager.Instance.IsTutorialActive())
		{
			SendEvent("Close");
			ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
			TutorialManager.Instance.ThrowEvent();
			base.OnClose();
		}
	}

	private void SendFunnel()
	{
		switch (_currentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpInfoLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpInfoLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpInfoLevel4);
			break;
		}
	}

	private void SendFunnelClickPlay()
	{
		switch (_currentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventClickPlayLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventClickPlayLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventClickPlayLevel4);
			break;
		}
	}

	private void SendFunnelOpenLoading()
	{
		switch (_currentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLoadingScreenLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLoadingScreenLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLoadingScreenLevel4);
			break;
		}
	}

	private void SendEvent(string closeAction)
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		LevelData levelById = GameData.Instance.GetLevelById(_currentLevel);
		float value = levelById.DragonRequirements.Value;
		int requiredDragon = -1;
		string stat = levelById.DragonRequirements.StatRequirement.ToString();
		bool mandatoryLife = levelById.DragonRequirements.IsStatRequirementMandatory();
		float num = 0f;
		if (levelById.DragonRequirements.IsDragonRequirement())
		{
			num = dragonOwnedById.MaxHealth();
			requiredDragon = levelById.DragonRequirements.IdDragon;
		}
		else
		{
			foreach (KeyValuePair<int, DragonUserState> item in UserState.Instance.GetDragonsOwned)
			{
				if (item.Value.MaxHealth() > num)
				{
					num = item.Value.MaxHealth();
				}
			}
		}
		if (string.IsNullOrEmpty(closeAction))
		{
			EventTrackerHelper.OpenPopupStart(value, num, requiredDragon, stat, mandatoryLife, levelById.Name, levelById.Id, levelById.lvlworld, levelById.NodeId, GameData.Instance.GameModeString, levelById.CampaignId);
		}
		else
		{
			EventTrackerHelper.ClosePopupPlay(value, num, requiredDragon, stat, mandatoryLife, levelById.Name, levelById.Id, levelById.lvlworld, levelById.NodeId, GameData.Instance.GameModeString, levelById.CampaignId, closeAction);
		}
	}
}
