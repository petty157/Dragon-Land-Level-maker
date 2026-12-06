using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GUILevelWinController : MonoBehaviour
{
	public UIRoot root;

	public UITexture background;

	public UILabel TotalCoinsLabel;

	public UILabel TotalGemsLabel;

	public UILabel CollectedCoinsLabel;

	public UIButton nextButton;

	public UIButton nextButtonCentered;

	public UIButton shareButton;

	public GameObject doubleCoinShare;

	public UILabel amountShareLabel;

	public GameObject singleShare;

	public GameObject doubleCoinShareBadge;

	public UILabel amountShareBadgeLabel;

	public Camera UICamera;

	public GameObject _heartsGameObject;

	public RewardsData _rewardsData;

	public UIGrid grid;

	public GameObject cellPrefab;

	public GameObject bigDragon;

	public GameObject collectablesObj;

	public GameObject experienceObj;

	public GUIUnlockEPISODE EndEpisodeObj;

	public GameObject GemsPicked;

	public GameObject RedCrystalsPicked;

	public GameObject KeysPicked;

	public UISprite dragonCardBig;

	public UISprite dragonCardSmall;

	public UIGrid rewardsGrid;

	public UIWidget ButtonContainer;

	public bool fake;

	public Camera ScreenShotCamera;

	public GameObject collectableField;

	[HideInInspector]
	public bool ScreenLoaded;

	private UIScrollView scrollView;

	private GameObject screenShot;

	private int _shareCoinMultiplier;

	private void Start()
	{
		MasterAudio.PlaySoundAndForget("LVLSuccess");
	}

	private void OnEnable()
	{
		cellPrefab.SetActive(false);
		if (!ScreenLoaded)
		{
			_heartsGameObject.SetActive(!GameData.Instance.IsInfiniteLivesEnabled());
			background.mainTexture = EndLevelInfo.Instance.GetEndTexture();
			GameObject.Find("GUITutorial").Destroy();
			GetRewardData();
			TotalCoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(_rewardsData.PlayerCoins));
			TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems));
			bool asBool = GameData.Instance.GetGlobalByKey("use_share_feature").AsBool;
#if UNITY_EDITOR
            if(DL_LevelMakerNativeSession.CampaignActive) asBool=false;
#endif
			shareButton.gameObject.SetActive(asBool);
			nextButton.gameObject.SetActive(asBool);
			nextButtonCentered.gameObject.SetActive(!asBool);
			try
			{
				PrepareAndShowWinScreen();
			}
			catch
			{
				Camera camera = UnityEngine.Object.FindObjectOfType<Camera>();
				camera.gameObject.tag = "MainCamera";
				camera.gameObject.AddComponent<AudioListener>();
				PrepareAndShowWinScreen();
			}
			if (fake)
			{
				ScreenLoaded = true;
				return;
			}
			ShowRequiredCollectableItemsForLevel();
			collectableField.SetActive(rewardsGrid.GetChildList().Count > 0);
			SendFunnels();
			CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
			if (currentCampaign != null
#if UNITY_EDITOR
                && !DL_LevelMakerNativeSession.CampaignActive
#endif
                )
			{
				TextureReferenceController.Instance.DownloadTexture(DownloadManager.Instance.GetDefinititionImage(currentCampaign.Image));
			}
		}
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kEndWinScreen);
		SetShareButton();
		ScreenLoaded = true;
	}

	private void SetShareButton()
	{
		bool asBool = GameData.Instance.GetViralityGlobalByKey("enable_share_reward_end_node", "false").AsBool;
		doubleCoinShare.SetActive(asBool);
		singleShare.SetActive(!asBool);
		doubleCoinShareBadge.SetActive(false);
		_shareCoinMultiplier = GameData.Instance.GetViralityGlobalByKey("share_reward_multiplier", "2").AsInt;
		StringBuilder stringBuilder = new StringBuilder("x");
		stringBuilder = stringBuilder.Append(_shareCoinMultiplier.ToString());
		amountShareLabel.SetText(stringBuilder.ToString());
		amountShareBadgeLabel.SetText(stringBuilder.ToString());
	}

	private void SendFunnels()
	{
		switch (UserState.Instance.CurrentLevel)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel1);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel4);
			break;
		}
	}

	private void GetRewardData()
	{
		if (fake && EndLevelInfo.Instance.GameMode == null)
		{
			EndLevelInfo.Instance.GameMode = new IGameMode();
		}
		if (UserState.Instance != null && EndLevelInfo.Instance != null)
		{
			_rewardsData = new RewardsData
			{
				LevelCompletionTime = EndLevelInfo.Instance.TimeLevel,
				PlayerCoins = UserState.Instance.Coins,
				CoinsCollectedInLevel = EndLevelInfo.Instance.Coins
			};
		}
		else
		{
			_rewardsData = new RewardsData();
		}
	}

	private void SendFunnelNextClicked()
	{
		switch (UserState.Instance.CurrentLevel)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel1Complete);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel2Complete);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel3Complete);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel4Complete);
			break;
		}
	}

	private void LoadScreen()
	{
		UIController.Instance.ShowTopBlockScreen();
		int levelId = -1;
		LevelData levelById = GameData.Instance.GetLevelById(GAMEMODE.EPISODE, UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			levelId = levelById.LvlNext;
		}
		string sceneName = string.Empty;
		if (GameData.Instance.ShowCinematicScene(GameData.Instance.CurrentEpisodeId, levelId, ref sceneName))
		{
			ServiceLocator.Instance.LoadingManager.LoadLevel(sceneName);
		}
		else
		{
			ServiceLocator.Instance.LoadInitScreen();
		}
	}

	public void Next()
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.CampaignActive) { DL_LevelMakerNativeSession.ReturnToEditing(); return; }
#endif
		UIController.Instance.UnRegisterBackButton();
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = false;
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			SendFunnelNextClicked();
		}
		if (UserState.Instance.IsCurrentCampaignComplete())
		{
			base.gameObject.SetActive(false);
			EndEpisodeObj.gameObject.SetActive(true);
		}
		else
		{
			LoadScreen();
		}
	}

	public void ShareScreenShot()
	{
		if (screenShot == null)
		{
			GameObject prefab = Resources.Load("GUIScreenShot") as GameObject;
			screenShot = NGUITools.AddChild(base.transform.parent.gameObject, prefab);
			if (screenShot != null)
			{
				screenShot.transform.ChangeLayerAndChildrens(DLUIController.GUILayerScreenshot);
			}
		}
		if (!(screenShot != null))
		{
			return;
		}
		GUIScreenShot component = screenShot.GetComponent<GUIScreenShot>();
		if (!(component != null))
		{
			return;
		}
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			component.SetActionAfterShare(delegate
			{
				AddExtraCoinsAfterShare(_rewardsData.TotalCoinsEarned);
			});
			component.ComposeAndSaveScreenShot(root.gameObject, ScreenShotCamera, levelById.lvlworld, levelById.NodeId);
			EventTrackerHelper.ShareScreenShot("Campaign", levelById.lvlworld, levelById.NodeId, 0, false, "Campaign");
		}
	}

	public void AddExtraCoinsAfterShare(int coins)
	{
		bool asBool = GameData.Instance.GetViralityGlobalByKey("enable_share_reward_end_node", "false").AsBool;
		int num = _shareCoinMultiplier - 1;
		if (asBool && num > 0)
		{
			int coins2 = UserState.Instance.Coins;
			UserState.Instance.AddCoins(coins * num, true, true, "ShareReward", "EpisodeShare");
			shareButton.gameObject.SetActive(false);
			nextButton.gameObject.SetActive(false);
			nextButtonCentered.gameObject.SetActive(true);
			doubleCoinShareBadge.SetActive(true);
			InstantiateDoubledText(amountShareBadgeLabel.text);
			EndLevelCoreographer component = base.gameObject.GetComponent<EndLevelCoreographer>();
			if ((bool)component)
			{
				component.CountMoreMoney(coins, coins * _shareCoinMultiplier, coins2, UserState.Instance.Coins);
			}
		}
	}

	private void InstantiateDoubledText(string text)
	{
		GameObject gameObject = NGUITools.AddChild(CollectedCoinsLabel.gameObject, Resources.Load("PanelFeedDoubleReward") as GameObject);
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.GetComponentInChildren<UILabel>().SetText(text);
	}

	public void Exit()
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.CampaignActive) { DL_LevelMakerNativeSession.ReturnToEditing(); return; }
#endif
		Time.timeScale = 1f;
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		TransitionScreenController.GoToInitScreen();
	}

	private void SetDragonScroll()
	{
		scrollView = grid.transform.parent.GetComponent<UIScrollView>();
		foreach (Transform item in grid.transform)
		{
			if (item.gameObject != cellPrefab)
			{
				NGUITools.DestroyImmediate(item.gameObject);
			}
		}
		grid.Reposition();
		scrollView.ResetPosition();
		Dictionary<int, GamePlayDragonData> usedDragonIDs = EndLevelInfo.Instance.UsedDragonIDs;
		List<int> list = new List<int>(usedDragonIDs.Keys);
		if (list.Count == 0)
		{
			Debug.LogError("ERROR: at least must have 1 dragon");
		}
		if (fake)
		{
			list.Add(0);
			list.Add(1);
			list.Add(2);
			list.Add(3);
		}
		list.Remove(UserState.Instance.CurrentDragonID);
		if (fake)
		{
			bigDragon.GetComponent<DragonExperienceCellController>().SetFakeInitInfo();
		}
		else
		{
			bigDragon.GetComponent<DragonExperienceCellController>().SetInitInfo(UserState.Instance.CurrentDragonID);
		}
		for (int i = 0; i < 3 && i < list.Count; i++)
		{
			int num = list[i];
			GameObject gameObject = bigDragon;
			if (num != UserState.Instance.CurrentDragonID)
			{
				gameObject = NGUITools.AddChild(grid.gameObject, cellPrefab);
				gameObject.SetActive(true);
			}
			gameObject.transform.localPosition = new Vector3(i * 100, 0f, 0f);
			if (fake)
			{
				gameObject.GetComponent<DragonExperienceCellController>().SetFakeInitInfo(list[i]);
			}
			else
			{
				gameObject.GetComponent<DragonExperienceCellController>().SetInitInfo(num);
			}
			grid.repositionNow = true;
			grid.Reposition();
			scrollView.ResetPosition();
		}
		if (list.Count > 0)
		{
			dragonCardBig.alpha = 1f;
			dragonCardSmall.alpha = 0.05f;
		}
		else
		{
			dragonCardBig.enabled = false;
			dragonCardSmall.alpha = 1f;
		}
	}

	public void XpAnimation()
	{
		if (fake)
		{
			int dragonId = bigDragon.GetComponent<DragonExperienceCellController>().GetDragonId();
			if (!UserState.Instance.GetDragonOwnedById(dragonId).MaxLevel)
			{
				bigDragon.GetComponent<DragonExperienceCellController>().InitFakeAnimation();
			}
			{
				foreach (Transform item in grid.transform)
				{
					if (item.gameObject.activeInHierarchy)
					{
						dragonId = item.gameObject.GetComponent<DragonExperienceCellController>().GetDragonId();
						if (!UserState.Instance.GetDragonOwnedById(dragonId).MaxLevel)
						{
							item.gameObject.GetComponent<DragonExperienceCellController>().InitFakeAnimation();
						}
					}
				}
				return;
			}
		}
		int dragonId2 = bigDragon.GetComponent<DragonExperienceCellController>().GetDragonId();
		if (!UserState.Instance.GetDragonOwnedById(dragonId2).MaxLevel)
		{
			bigDragon.GetComponent<DragonExperienceCellController>().InitAnimation();
		}
		foreach (Transform item2 in grid.transform)
		{
			if (item2.gameObject.activeInHierarchy)
			{
				dragonId2 = item2.gameObject.GetComponent<DragonExperienceCellController>().GetDragonId();
				if (!UserState.Instance.GetDragonOwnedById(dragonId2).MaxLevel)
				{
					item2.gameObject.GetComponent<DragonExperienceCellController>().InitAnimation();
				}
			}
		}
	}

	private void PrepareAndShowWinScreen()
	{
		SetDragonScroll();
		CollectedCoinsLabel.SetText("0");
		if (!fake)
		{
			DLTrackerHelper.StageCompletedDragons(EndLevelInfo.Instance.UsedDragonIDs);
			bool flag = UserState.Instance.LevelComplete(_rewardsData.TotalCoinsEarned, true, false, false, false, (int)_rewardsData.LevelCompletionTime, EndLevelInfo.Instance.DragonsUsed, EndLevelInfo.Instance.SkinsUsed, EndLevelInfo.Instance.EnemyKilled, EndLevelInfo.Instance.EnemyDamageAmount, EndLevelInfo.Instance.ItemPicked, EndLevelInfo.Instance.ItempPotionHpPicked, EndLevelInfo.Instance.PiecesLost, EndLevelInfo.Instance.CurrentLife, EndLevelInfo.Instance.LifePicked, EndLevelInfo.Instance.collectedItemsGenericCatched, EndLevelInfo.Instance.MultiplayerRacePosition, false);
#if UNITY_EDITOR
            if(!DL_LevelMakerNativeSession.CampaignActive)
#endif
			HttpConnectionManager.Instance.UpdateCoinsScore(UserState.Instance.ScoreCoins);
			if (flag && !UserState.Instance.IsCampaignComplete)
			{
				SharedDataDragon.Instance.HasMoveOn = true;
			}
#if UNITY_EDITOR
            if(!DL_LevelMakerNativeSession.CampaignActive)
#endif
			SharedDataDragon.Instance.OpenPopupAfterEvent(true);
		}
	}

	public void GetCoinsCollected(int startValue, int endValue, float waitSeconds, float animTime)
	{
		if (endValue - startValue > 0)
		{
			AnimateLabelValue(TotalCoinsLabel, startValue, endValue, animTime, false);
		}
	}

	public void GetGemsCollected(RewardsData rewardsData, float waitSeconds, float animTime)
	{
		if (rewardsData.GemsCollected > 0)
		{
			AnimateLabelValue(TotalGemsLabel, UserState.Instance.Gems - rewardsData.GemsCollected, UserState.Instance.Gems, animTime, false);
		}
	}

	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
	}

	private void AnimateLabelValue(UILabel label, int startValue, int endValue, float durationTime, bool starsCount = true)
	{
		AnimateLabelValue(label, startValue, endValue, durationTime, 0f, starsCount);
	}

	private void AnimateLabelValue(UILabel label, int startValue, int endValue, float durationTime, float delay, bool starsCount = true)
	{
		StartCoroutine(WaitAndDoAction(delay, delegate
		{
			StartCoroutine(CoAnimateLabelValue(label, startValue, endValue, durationTime, starsCount));
		}));
	}

	private IEnumerator CoAnimateLabelValue(UILabel label, int startValue, int endValue, float durationTime, bool starsCount = true)
	{
		label.SetText(PrototypeHelper.FormatValueWithPoints(startValue));
		for (float t = 0f; t <= durationTime + 0.1f; t += Time.deltaTime)
		{
			if (t > durationTime)
			{
				t = durationTime;
			}
			int newValue = Mathf.CeilToInt(Mathf.Lerp(startValue, endValue, t / durationTime));
			label.SetText(PrototypeHelper.FormatValueWithPoints(newValue));
			yield return null;
		}
		label.SetText(PrototypeHelper.FormatValueWithPoints(endValue));
	}

	private void SetInfoToObj(GameObject obj, int maxItems, int amountItems)
	{
		if (maxItems > 0)
		{
			obj.GetComponentInChildren<UILabel>().SetText(amountItems + "/" + maxItems);
		}
		else
		{
			NGUITools.Destroy(obj);
		}
	}

	private void ShowRequiredCollectableItemsForLevel()
	{
		int currentLevel = UserState.Instance.CurrentLevel;
		SetInfoToObj(GemsPicked, GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, currentLevel), UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, currentLevel));
		SetInfoToObj(RedCrystalsPicked, GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, currentLevel), UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, currentLevel));
		SetInfoToObj(KeysPicked, GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, currentLevel), UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, currentLevel));
		rewardsGrid.Reposition();
	}

	private void OnDestroy()
	{
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.Clear();
		}
		Texture mainTexture = background.mainTexture;
		background.mainTexture = null;
		if (mainTexture != null)
		{
			UnityEngine.Object.Destroy(mainTexture);
			mainTexture = null;
		}
	}
}
