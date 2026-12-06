using UnityEngine;
using UnityEngine.SceneManagement;

public class PopUpEffectPause : ViewController
{
	public UILabel labelLevel;

	public UILabel labelPlay;

	public GameObject collectablesObj;

	public GameObject buttonRestart;

	public GameObject GemsPicked;

	public GameObject RedCrystalsPicked;

	public GameObject KeysPicked;

	public GameObject ContainerOpenDragon;

	public GameObject ContainerSound;

	public GameObject CotainerOpenBoosters;

	public GameObject ContainerMusic;

	public UIGrid GridCollectableItems;

	private int _currentLevel;

	private bool _tapButton;

	public static PopUpEffectPause Create()
	{
		GameObject original = Resources.Load("Popups/PopUpPause") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectPause component = gameObject.GetComponent<PopUpEffectPause>();
		component.Init();
		return component;
	}

	private void OverridePanel()
	{
		ContainerSound.gameObject.SetActive(false);
		ContainerOpenDragon.gameObject.SetActive(true);
		ContainerMusic.gameObject.SetActive(false);
		CotainerOpenBoosters.gameObject.SetActive(true);
	}

	public void OpenDragon()
	{
		if (GameController.instance != null && GUIMain.Instance != null)
		{
			OnClose();
			GUIMain.Instance.OnDragonsButtonClicked();
		}
	}

	public void OpenBooster()
	{
		if (GameController.instance != null && GUIMain.Instance != null)
		{
			OnClose();
			GUIMain.Instance.bic.OnClick();
		}
	}

	public override void Init()
	{
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			OverridePanel();
		}
		base.Init();
		Time.timeScale = 0f;
		_currentLevel = UserState.Instance.CurrentLevel;
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			buttonRestart.SetActive(false);
		}
		LevelData levelById = GameData.Instance.GetLevelById(_currentLevel);
		if (levelById != null)
		{
			if (GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES)
			{
				labelLevel.SetKey("tid_initScreen_title_MICRO_SERIES");
				collectablesObj.SetActive(false);
				buttonRestart.SetActive(false);
				return;
			}
			if (levelById.IsNormalNode)
			{
				labelLevel.SetKey("tid_nodeinfo_level__title", false, levelById.lvlworld.ToString(), levelById.NodeId.ToString(), levelById.Name);
			}
			else
			{
				labelLevel.SetKey("tid_nodeinfo_level_type__extra", false, levelById.Name);
			}
		}
		ShowRequiredCollectableItemsForLevel();
	}

	public void onclickPlay()
	{
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			OnclickPlayConfirmation();
		}
		else
		{
			OnLoadPopUpConfirmation();
		}
	}

	public void OnclickPlayConfirmation()
	{
		if (!_tapButton)
		{
			IGameController.IGCInstance.LevelEnd(false);
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
			DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
			UserState.Instance.LevelComplete(0, false, false, true, false, (int)GameController.instance.GetTime(), GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, (!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID) : 0, false);
			Time.timeScale = 1f;
			UserState.Instance.LifeLost("Campaign");
			TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name);
			_tapButton = true;
		}
	}

	public override void OnClose()
	{
		GameController.instance.GuiMain.PauseGameWithPopup(false, true);
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}

	public void onExit()
	{
#if UNITY_EDITOR
        if (DL_LevelMakerNativeSession.Active)
        {
            // A private test has no campaign leaderboard or account exit flow.
            // Stop before LevelEnd disables the running player.
            DL_LevelMakerNativeSession.ReturnToEditing();
            return;
        }
#endif
		if (!UserState.Instance.IsMicroSerieActive())
		{
			IGameController.IGCInstance.LevelEnd(false);
			DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
			UserState.Instance.LevelComplete(0, false, true, false, false, (int)GameController.instance.GetTime(), GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, (!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID) : 0, false);
			Time.timeScale = 1f;
			TransitionScreenController.GoToInitScreen();
			GameController.instance.GuiMain.PauseGameWithPopup(false, true);
			return;
		}
		GameModeMicro gameModeMicro = (GameModeMicro)GameController.instance.GameMode;
		gameModeMicro.SetDeathSource("ExitButton");
		gameModeMicro.Exit();
		OnClose();
		if ((bool)GameController.instance.JoystickControllerRef)
		{
			GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick();
		}
		UIController.Instance.ShowBlockScreen(false);
	}

	private void OnLoadPopUpConfirmation()
	{
		Time.timeScale = 1f;
		UIController.Instance.Push(POPUP_TYPE.RESTART_CONFIRMATION);
	}

	private void SetInfoToObj(GameObject obj, int maxItems, int amountItems)
	{
		obj.GetComponentInChildren<UILabel>().enabled = maxItems > 0;
		obj.GetComponentInChildren<UILabel>().SetKey("tid_powerup_remaining_uses", false, amountItems.ToString(), maxItems.ToString());
	}

	private void ShowRequiredCollectableItemsForLevel()
	{
		int allSpawnResourcesInLevelByTypeAndLevelId = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, _currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId2 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, _currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId3 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, _currentLevel);
		if (allSpawnResourcesInLevelByTypeAndLevelId > 0)
		{
			SetInfoToObj(GemsPicked, allSpawnResourcesInLevelByTypeAndLevelId, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, _currentLevel) + GameController.instance.GetCurrentItemsPicked(GameResourcesManager.ResourceType.GEMS));
		}
		else
		{
			NGUITools.Destroy(GemsPicked);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId2 > 0)
		{
			SetInfoToObj(RedCrystalsPicked, allSpawnResourcesInLevelByTypeAndLevelId2, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, _currentLevel) + GameController.instance.GetCurrentItemsPicked(GameResourcesManager.ResourceType.RED_CRYSTAL));
		}
		else
		{
			NGUITools.Destroy(RedCrystalsPicked);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId3 > 0)
		{
			SetInfoToObj(KeysPicked, allSpawnResourcesInLevelByTypeAndLevelId3, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, _currentLevel) + GameController.instance.GetCurrentItemsPicked(GameResourcesManager.ResourceType.KEY));
		}
		else
		{
			NGUITools.Destroy(KeysPicked);
		}
		GridCollectableItems.Reposition();
		collectablesObj.SetActive(allSpawnResourcesInLevelByTypeAndLevelId2 > 0 || allSpawnResourcesInLevelByTypeAndLevelId3 > 0);
	}
}
