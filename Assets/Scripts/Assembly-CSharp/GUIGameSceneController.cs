using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIGameSceneController : MonoBehaviour
{
	public Transform UIRoot;

	public GUIManager GUIManager;

	public GUIGoals GUIGoals;

	public GUIMain GUIScene;

	[HideInInspector]
	public GUILevelFailController GUILoose;

	[HideInInspector]
	public GUIMainRewardRoom GUISceneRewardRoom;

	[HideInInspector]
	public GUIDialogBoss GUIDialogBossScreen;

	private void EnableShadowPlayer(bool enabled)
	{
		if (!(IGameController.IGCInstance != null))
		{
			return;
		}
		List<ProxyPlayer> proxyPlayers = IGameController.IGCInstance.ProxyPlayers;
		for (int i = 0; i < proxyPlayers.Count; i++)
		{
			if (proxyPlayers[i] != null && !(proxyPlayers[i].GetDragon() == null))
			{
				if (enabled)
				{
					proxyPlayers[i].GetDragon().EnableShadow();
				}
				else
				{
					proxyPlayers[i].GetDragon().DisableShadow();
				}
			}
		}
	}

	private void Start()
	{
		ResetGUI();
	}

	public void ResetGUI()
	{
		if (GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
		{
			HideGameGUI();
		}
		if (GameRoomRewardController.instance != null)
		{
			ShowGUIRewardRoom();
			return;
		}
		if (GameData.Instance.GetGlobalByKey("use_share_feature").AsBool && ScreenShotController.IsValid)
		{
			StartCoroutine(CoroutineFirstScreenShot());
		}
		if (GameData.Instance.GameMode != GAMEMODE.MICRO_SERIES)
		{
			ShowGoals(true);
		}
	}

	private IEnumerator CoroutineFirstScreenShot()
	{
		yield return 0;
		EnableShadowPlayer(false);
		ScreenShotController.Instance.MakeFirstScreenShot();
		EnableShadowPlayer(true);
	}

	private void OnDestroy()
	{
		GUIManager = null;
		GUIGoals = null;
		GUILoose = null;
		GUIDialogBossScreen = null;
		GUISceneRewardRoom = null;
		GUIScene = null;
	}

	private void OnDisable()
	{
		ReleaseLevelFailScreen();
		ReleaseRewardRoom();
	}

	public void ResetPanels()
	{
		GUIManager.Reset();
		GUIScene.Reset();
	}

	private void ShowGUIRewardRoom()
	{
		GUIManager.gameObject.SetActive(false);
		GUIScene.gameObject.SetActive(false);
		if (ServiceLocator.IsValid)
		{
			GUISceneRewardRoom = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnRewardRoomPrefab();
		}
		else
		{
			Debug.LogWarning("Could not load the RewardRoom Controller. ServiceLocator is not valid!");
		}
	}

	public void ShowGoals(bool show)
	{
		GUIGoals.gameObject.SetActive(show);
	}

	public void HideGameGUI()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.LockBackButton();
		}
		if (GameController.instance != null)
		{
			GameController.instance.ActivateJoystick(false);
		}
		GUIScene.gameObject.SetActive(false);
	}

	public void ShowGameGUI()
	{
		GUIMain.Instance.LifeDragon.Reset();
		GUIGoals.gameObject.SetActive(false);
		GUIManager.gameObject.SetActive(true);
		GUIScene.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(GUIScene.Pause);
		}
	}

	public void ShowCompleteLevel()
	{
		EndLevelInfo.Instance.LevelCompleted = true;
		EndLevelInfo.Instance.Init(GameController.instance);
		ServiceLocator.Instance.LoadingManager.LoadLevelAsync("EndLevelScene");
	}

	public void ShowLevelLoose(bool show)
	{
		EndLevelInfo.Instance.Init(GameController.instance);
		bool flag = GameData.Instance.GetGlobalSettingsByKeyBool("use_continues") && GameController.instance.GameMode.CanContinue;
		if (!flag)
		{
			GUIScene.gameObject.SetActive(!show);
		}
		PrepareAndShowLoseScreen(flag);
	}

	private void PrepareAndShowLoseScreen(bool canShowRevive)
	{
		if (canShowRevive)
		{
			ShowPopUpRevive();
		}
		else
		{
			ShowFailScreen();
		}
	}

	private void ShowPopUpRevive()
	{
		PopupRevive popupRevive = UIController.Instance.Push(POPUP_TYPE.POPUP_REVIVE, false) as PopupRevive;
		popupRevive.SetCallbacks(ShowFailScreen, ContinueReviveButton);
		UIController.Instance.EnableBlockScreen(true, false);
	}

	private void ShowFailScreen()
	{
		GUILoose = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnFailScreenPrefab();
	}

	private void ReleaseLevelFailScreen()
	{
		if (GUILoose != null)
		{
			GUILoose = null;
			if (ServiceLocator.IsValid && ServiceLocator.Instance.InGameGUIControllersSpawner != null)
			{
				ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseFailScreen();
			}
		}
	}

	private void ReleaseRewardRoom()
	{
		if (GUISceneRewardRoom != null)
		{
			GUISceneRewardRoom = null;
			if (ServiceLocator.IsValid && ServiceLocator.Instance.InGameGUIControllersSpawner != null)
			{
				ServiceLocator.Instance.InGameGUIControllersSpawner.ReleaseRewardRoom();
			}
		}
	}

	private void ContinueReviveButton()
	{
		if (this != null)
		{
			StartCoroutine(ContinueToRestartPoint());
		}
	}

	private IEnumerator ContinueToRestartPoint()
	{
		yield return new WaitForSeconds(0.5f);
		GameController.instance.GameMode.Continue();
		ProxyPlayer playerProxy = IGameController.IGCInstance.PlayerControllerProxyRef;
		DragonCharacterController dragon = playerProxy.GetDragon();
		dragon.GetLifePlayer().Restart();
		GameController.instance.ShowGUIScene();
		IGameController.IGCInstance.JoystickControllerRef.ForceActivateCurrentJoystick();
		if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.HasPowerUpAttack())
		{
			GameController.instance.ForceAttackButton();
		}
		GameController.instance.GuiMain.ShowLevelTimer(true);
		GameController.instance.ContinuePlaying(playerProxy);
		GameController.instance.ReviveSoundMusic();
	}
}
