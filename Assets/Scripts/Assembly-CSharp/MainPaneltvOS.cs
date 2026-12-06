using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainPaneltvOS : MonoBehaviour
{
	private TouchScreenKeyboard _proxyKeyboard;

	public UILabel nameScene;

	public UIWidget scrollview;

	private bool _enabled;

	private void Start()
	{
		scrollview.gameObject.SetActive(false);
		SharedDataDragon.Instance.adminControllertvOS = this;
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.ADMINPANEL, PressAdminPanel);
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void PressAdminPanel()
	{
		_enabled = !_enabled;
		EnableAdminPanel(_enabled);
	}

	public void ResetUserDevice()
	{
		HttpConnectionManager.Instance.AdminClearUser();
	}

	private void OnLevelWasLoaded(int level)
	{
		nameScene.SetText(SceneManager.GetActiveScene().name);
	}

	private void EnableAdminPanel(bool enabled)
	{
		scrollview.gameObject.SetActive(enabled);
		if (enabled)
		{
			if (GameController.instance != null)
			{
				GameController.instance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = true;
			}
			ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kAdminPanel);
		}
		else
		{
			if (GameController.instance != null)
			{
				GameController.instance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = false;
			}
			ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		}
	}

	public void ResetUser()
	{
		UserState.ResetUserState();
		UserState.Instance.SaveState(true);
	}

	public void SetProxy()
	{
		HttpConnectionManager.Instance.EnableProxy("http://192.168.117.92:8888");
	}

	private void ProcessProxyKeyboard()
	{
		string text = null;
		if (_proxyKeyboard != null && _proxyKeyboard.done)
		{
			text = string.Format("http://{0}:8888", _proxyKeyboard.text);
			HttpConnectionManager.Instance.EnableProxy(text);
			_proxyKeyboard = null;
		}
	}

	public void ClearProxy()
	{
		HttpConnectionManager.Instance.ClearProxy();
	}

	public void CompleteEpisode1()
	{
		CompleteEpisode("1");
	}

	public void CompleteEpisode2()
	{
		CompleteEpisode("2");
	}

	public void CompleteEpisode3()
	{
		CompleteEpisode("3");
	}

	public void CompleteEpisode4()
	{
		CompleteEpisode("4");
	}

	public void CompleteEpisode5()
	{
		CompleteEpisode("5");
	}

	public void CompleteEpisode6()
	{
		CompleteEpisode("6");
	}

	public void CompleteEpisode7()
	{
		CompleteEpisode("7");
	}

	private void CompleteEpisode(string id)
	{
		ContainerLevelData containerLevel = GameData.Instance.GetContainerLevel(GAMEMODE.EPISODE);
		if (containerLevel == null)
		{
			return;
		}
		Dictionary<int, LevelData> levels = containerLevel.GetLevels("episode_" + id);
		if (levels == null)
		{
			return;
		}
		foreach (KeyValuePair<int, LevelData> item in levels)
		{
			CompleteLevel(item.Key, "episode_" + id, GAMEMODE.EPISODE);
		}
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void CompleteLevel(int id, string campaign, GAMEMODE mode)
	{
		if ((bool)UIController.Instance)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		UserState.Instance.EndTutorial(5);
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.ForceCompleteLevel(mode, campaign, id, true);
		UIController.Instance.HideTopBlockScreen();
		UserState.Instance.SaveState(true);
	}

	public void FillLives()
	{
		UserState.Instance.AdminGiveLives(UserState.Instance.MaxLivesToRegenerate);
	}

	public void RemoveLives()
	{
		UserState.Instance.AdminRemoveLives();
	}

	public void FillCoins()
	{
		UserState.Instance.AdminGiveCoins();
	}

	public void FillGems()
	{
		UserState.Instance.AdminGiveGems();
	}

	public void AddSomeKeys()
	{
		UserState.Instance.AdminGiveKeys();
	}

	public void RemoveKeys()
	{
		UserState.Instance.AminRemoveKeys();
	}

	public void AddBoosters()
	{
		UserState.Instance.AdminAddBoosters();
	}

	public void ClearResources()
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearResources();
			UserState.Instance.ChangeDragon(0);
		}
	}

	public void CleanCache()
	{
		if (!Caching.CleanCache())
		{
			Debug.LogWarning("CleanCache failed.");
		}
	}

	public void PassLevel()
	{
		if ((bool)Object.FindObjectOfType<GUIMain>())
		{
			if (UserState.Instance.LevelComplete(0, true, false, false, false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, null, 0, false))
			{
				SharedDataDragon.Instance.HasMoveOn = true;
			}
			ServiceLocator.Instance.LoadInitScreen();
		}
	}

	public void LoseLevel()
	{
		if (GameController.instance != null)
		{
			LifePlayer component = GameController.instance.PlayerControllerProxyRef.GetDragon().GetComponent<LifePlayer>();
			if (component != null)
			{
				component.SetHP(0);
			}
		}
	}

	public void PassLeveloGUI()
	{
		if (!(GameController.instance != null))
		{
			return;
		}
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		FinalCoin finalCoin = Object.FindObjectOfType<FinalCoin>();
		if ((bool)finalCoin)
		{
			gameObject.transform.position = finalCoin.transform.position + Vector3.up * 10f - finalCoin.transform.forward * 4f;
			return;
		}
		TreasureReward treasureReward = Object.FindObjectOfType<TreasureReward>();
		if ((bool)treasureReward)
		{
			gameObject.transform.position = treasureReward.transform.position + Vector3.up * 10f - treasureReward.transform.forward * 4f;
			return;
		}
		BlockedDragon blockedDragon = Object.FindObjectOfType<BlockedDragon>();
		if ((bool)blockedDragon)
		{
			gameObject.transform.position = blockedDragon.transform.position + Vector3.up * 10f - blockedDragon.transform.forward * 4f;
		}
	}

	public void ClearDragons()
	{
		if (GameController.instance == null)
		{
			UserState.Instance.ClearDragons();
			UserState.Instance.ChangeDragon(0);
		}
	}

	public void BuyAllDragons()
	{
		UserState.Instance.AdminBuyAllDragons();
	}

	private void OnDestroy()
	{
		SharedDataDragon.Instance.adminControllertvOS = null;
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.ADMINPANEL, PressAdminPanel);
	}
}
