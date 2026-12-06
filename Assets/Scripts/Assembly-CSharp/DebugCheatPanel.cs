using System.Collections.Generic;
using UnityEngine;

public class DebugCheatPanel : IDebugPanel
{
	private float _timeScale = 0.3f;

	private List<DebugButtonInfo> _buttons;

	private int go_count;

	private int components_count;

	private int missing_count;

	public DebugCheatPanel()
	{
	}

	public DebugCheatPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Add fov +2", Color.white, AddFov));
		_buttons.Add(new DebugButtonInfo("Remove fov -2", Color.white, RemoveFov));
		_buttons.Add(new DebugButtonInfo("Add 0.25 height", Color.white, AddHeightOffsetCamera));
		_buttons.Add(new DebugButtonInfo("Remove 0.25 height", Color.white, RemoveHeightOffsetCamera));
		_buttons.Add(new DebugButtonInfo("Pass Level", Color.white, PassLevel));
		_buttons.Add(new DebugButtonInfo("Lose Level", Color.white, LoseLevel));
		_buttons.Add(new DebugButtonInfo("Pass Level To GUI", Color.white, PassLevelByGUI));
		_buttons.Add(new DebugButtonInfo("Enable Respawn Points", Color.white, EnableRespawnPoints));
		_buttons.Add(new DebugButtonInfo("Toogle Enemy Magnet On/Off", Color.white, ToogleEnemyMagnet));
		_buttons.Add(new DebugButtonInfo("Toogle Coin Magnet On/Off", Color.white, ToogleCoinMagnet));
		_buttons.Add(new DebugButtonInfo("Freeze Bot", Color.white, FreezeBot));
		_buttons.Add(new DebugButtonInfo("Freeze Bots multiplayer", Color.white, FreezeBotMultiPlayer));
		_buttons.Add(new DebugButtonInfo("Toogle enable nodes", Color.white, ToogleSelectNodeMapLevel));
		_buttons.Add(new DebugButtonInfo("Toogle god mode", Color.white, ToogleIsGodMode));
		_buttons.Add(new DebugButtonInfo("Instant Death", Color.white, InstantDeath));
		_buttons.Add(new DebugButtonInfo("TimeScale to 0.3", Color.white, AddTimeScale));
		_buttons.Add(new DebugButtonInfo("Skip Tutorials", Color.white, SkipTutorials));
		_buttons.Add(new DebugButtonInfo("Introduction", Color.white, ShowIntroduction));
		_buttons.Add(new DebugButtonInfo("Look For Empty components", Color.white, FindInSelected));
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private void AddFov(DebugButtonInfo buttonInfo)
	{
		Camera.main.fieldOfView = Mathf.Min(60f, Camera.main.fieldOfView + 2f);
		buttonInfo.Text = "Add fov +2 current fov : " + Camera.main.fieldOfView;
	}

	private void RemoveFov(DebugButtonInfo buttonInfo)
	{
		Camera.main.fieldOfView = Mathf.Max(40f, Camera.main.fieldOfView - 2f);
		buttonInfo.Text = "Remove fov -2 current fov : " + Camera.main.fieldOfView;
	}

	private void AddHeightOffsetCamera(DebugButtonInfo buttonInfo)
	{
		if ((bool)CameraController.Instance)
		{
			float num = CameraController.Instance.AddOffsetHeight(0.25f);
			buttonInfo.Text = "Add 0.25 height  current height is " + num;
		}
	}

	private void RemoveHeightOffsetCamera(DebugButtonInfo buttonInfo)
	{
		if ((bool)CameraController.Instance)
		{
			float num = CameraController.Instance.AddOffsetHeight(-0.25f);
			buttonInfo.Text = "Remove 0.25 height  current height is " + num;
		}
	}

	private void AddTimeScale(DebugButtonInfo buttonInfo)
	{
		_timeScale += 0.05f;
		if (_timeScale > 1f)
		{
			_timeScale = 0.3f;
		}
		Time.timeScale = _timeScale;
		buttonInfo.Text = "Next TimeScale " + (_timeScale + 0.05f);
	}

	private void EnableRespawnPoints(DebugButtonInfo buttonInfo)
	{
		if (IGameController.IGCInstance != null)
		{
			ChangePositionReset[] array = Object.FindObjectsOfType<ChangePositionReset>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CreateMeshRespawnPoints();
			}
		}
	}

	private void ToogleEnemyMagnet(DebugButtonInfo buttonInfo)
	{
		GameController.instance.autoHelp = !GameController.instance.autoHelp;
	}

	private void ToogleCoinMagnet(DebugButtonInfo buttonInfo)
	{
		GameController.instance.CoinMagnetEnabled = !GameController.instance.CoinMagnetEnabled;
	}

	private void FreezeBot(DebugButtonInfo buttonInfo)
	{
		DragonCharacterController component = GameObject.FindGameObjectWithTag("PlayerBot").GetComponent<DragonCharacterController>();
		if ((bool)component)
		{
			component.DragonInputsController.IgnoreInput = !component.DragonInputsController.IgnoreInput;
		}
	}

	private void InstantDeath(DebugButtonInfo buttonInfo)
	{
		ResetPlayer resetPlayer = Object.FindObjectOfType<ResetPlayer>();
		if ((bool)resetPlayer)
		{
			resetPlayer.ForceTriggerEnter();
		}
	}

	private void FreezeBotMultiPlayer(DebugButtonInfo buttonInfo)
	{
		NetworkGameController networkGameController = IGameController.IGCInstance as NetworkGameController;
		if ((bool)networkGameController)
		{
			networkGameController.ResetTimer();
		}
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			if (IGameController.IGCInstance.ProxyPlayers[i] != IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				IGameController.IGCInstance.ProxyPlayers[i].GetDragon().gameObject.SetActive(!IGameController.IGCInstance.ProxyPlayers[i].GetDragon().gameObject.activeSelf);
			}
		}
	}

	public void PassLevelMethod()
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

	private void PassLevel(DebugButtonInfo buttonInfo)
	{
		PassLevelMethod();
	}

	private void LoseLevel(DebugButtonInfo buttonInfo)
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

	private void SkipTutorials(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.SkipTutorials();
	}

	private void ResetTutorial(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.ClearResources();
		UserState.Instance.ResetTutorials();
		NodeMapPopUpController nodeMapPopUpController = SharedDataDragon.Instance.nodeMapPopUpController;
		if ((bool)nodeMapPopUpController)
		{
			nodeMapPopUpController.FirstTimeEnter = true;
		}
		NodeMapCameraEffects nodeMapCameraEffects = Object.FindObjectOfType<NodeMapCameraEffects>();
		if ((bool)nodeMapCameraEffects)
		{
			nodeMapCameraEffects.FirtsTimetutorial = false;
		}
		ServiceLocator.Instance.LoadInitScreen();
	}

	public void PassLevelByGUIMethod()
	{
		if (GameController.instance != null)
		{
			GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
			FinalCoin finalCoin = Object.FindObjectOfType<FinalCoin>();
			if ((bool)finalCoin)
			{
				gameObject.transform.position = finalCoin.transform.position + Vector3.up;
				return;
			}
			TreasureReward treasureReward = Object.FindObjectOfType<TreasureReward>();
			if ((bool)treasureReward)
			{
				gameObject.transform.position = treasureReward.transform.position + Vector3.up;
				return;
			}
			BlockedDragon blockedDragon = Object.FindObjectOfType<BlockedDragon>();
			if ((bool)blockedDragon)
			{
				gameObject.transform.position = blockedDragon.transform.position + Vector3.up;
			}
		}
		else if (NetworkGameController.instance != null)
		{
			GameObject gameObject2 = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
			NetworkGoalZone networkGoalZone = Object.FindObjectOfType<NetworkGoalZone>();
			if (networkGoalZone != null)
			{
				gameObject2.transform.position = networkGoalZone.transform.position + Vector3.up;
			}
		}
	}

	private void PassLevelByGUI(DebugButtonInfo buttonInfo)
	{
		PassLevelByGUIMethod();
	}

	private void FindInSelected(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = Object.FindObjectsOfType<GameObject>();
		go_count = 0;
		components_count = 0;
		missing_count = 0;
		GameObject[] array2 = array;
		foreach (GameObject g in array2)
		{
			FindInGO(g);
		}
		Debug.Log(string.Format("Searched {0} GameObjects, {1} components, found {2} missing", go_count, components_count, missing_count));
	}

	private void FindInGO(GameObject g)
	{
		go_count++;
		Component[] components = g.GetComponents<Component>();
		for (int i = 0; i < components.Length; i++)
		{
			components_count++;
			if (components[i] == null)
			{
				missing_count++;
				string text = g.name;
				Transform transform = g.transform;
				while (transform.parent != null)
				{
					text = transform.parent.name + "/" + text;
					transform = transform.parent;
				}
				Debug.Log(text + " has an empty script attached in position: " + i, g);
			}
		}
		foreach (Transform item in g.transform)
		{
			FindInGO(item.gameObject);
		}
	}

	private void ToogleSelectNodeMapLevel(DebugButtonInfo buttonInfo)
	{
	}

	private void ToogleIsGodMode(DebugButtonInfo buttonInfo)
	{
	}

	private void ToogleUseInfiniteBoosters(DebugButtonInfo buttonInfo)
	{
	}

	private void ShowIntroduction(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.LoadingManager.LoadLevel("introduction_art");
	}
}
