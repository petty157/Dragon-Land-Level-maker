using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIGoals : MonoBehaviour
{
	public enum Direction
	{
		LEFT_TO_RIGHT = 0,
		RIGHT_TO_LEFT = 1
	}

	public UIRoot root;

	public GameObject goalsGO;

	public GameObject PrincipalGO;

	public UITexture TextureGoal;

	public UIGrid GridElements;

	public GameObject GridElementsToInstantiate;

	public UISprite SpritePanel1;

	public TweenPosition TweenPosition1;

	public UILabel LabelPosition1;

	public UISprite SpritePanel2;

	public TweenPosition TweenPosition2;

	public UILabel LabelPosition2;

	public UISprite SpritePanel3;

	public TweenPosition TweenPosition3;

	public UILabel LabelPosition3;

	public Direction PanelDirection1;

	public Direction PanelDirection2;

	public Direction PanelDirection3;

	public GameObject WidgetPassLevel;

	public GameObject TapToSkip;

	public UILabel GoalTitle;

	public float waitToSkipLabel = 2f;

	private int _screenWidth;

	private int _screenHalfWidth;

	private List<GoalsData> _goalList = new List<GoalsData>();

	private int _goals;

	private IGameMode _gameMode;

	public void EnableTweenPositionPrincipal()
	{
		PrincipalGO.SetActive(true);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById == null || levelById.LevelGameType == LevelData.GameType.MICRO)
		{
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-flag");
			return;
		}
		TextureGoal.gameObject.SetActive(true);
		switch (levelById.LevelGameType)
		{
		case LevelData.GameType.NORMAL:
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-3d");
			break;
		case LevelData.GameType.LATERAL:
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-2d");
			break;
		case LevelData.GameType.MULTIPLAYER_GRINDING:
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-podium");
			break;
		case LevelData.GameType.RACE:
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-flag");
			break;
		case LevelData.GameType.AUTOSCROLL:
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-autoscroll");
			break;
		case LevelData.GameType.BOSS:
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-boss");
			break;
		case LevelData.GameType.BONUS:
			TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-bonus");
			break;
		case LevelData.GameType.COLLECT_FRUITS:
		case LevelData.GameType.COLLECT_ENEMIES:
		case LevelData.GameType.TIME_ATTACK:
		case LevelData.GameType.REWARD:
			break;
		}
	}

	public void EnableTweenPosition1()
	{
		TweenPosition1.enabled = true;
	}

	public void EnableTweenPosition2()
	{
		TweenPosition2.enabled = true;
	}

	public void EnableTweenPosition3()
	{
		TweenPosition3.enabled = true;
	}

	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
	}

	private void SetPanelValues(UISprite sprite, TweenPosition tweenPos, UILabel label, GoalsData goalsData, int idPanel)
	{
		sprite.width = _screenWidth + 20;
		if (PanelDirection1 == Direction.LEFT_TO_RIGHT)
		{
			tweenPos.from.x = -_screenHalfWidth;
			tweenPos.to.x = _screenHalfWidth;
		}
		else if (PanelDirection1 == Direction.RIGHT_TO_LEFT)
		{
			tweenPos.from.x = _screenWidth + _screenHalfWidth;
			tweenPos.to.x = _screenWidth - _screenHalfWidth;
		}
		label.SetKey(goalsData.Text);
	}

	private void RepositionAllElements()
	{
		if (_goals >= 1 && _goalList != null && _goalList.Count > 0 && _goalList[0] != null)
		{
			SetPanelValues(SpritePanel1, TweenPosition1, LabelPosition1, _goalList[0], 1);
		}
		if (_goals >= 2 && _goalList != null && _goalList.Count > 1 && _goalList[1] != null)
		{
			SetPanelValues(SpritePanel2, TweenPosition2, LabelPosition2, _goalList[1], 2);
		}
		if (_goals >= 3 && _goalList != null && _goalList.Count > 2 && _goalList[2] != null)
		{
			SetPanelValues(SpritePanel3, TweenPosition3, LabelPosition3, _goalList[2], 3);
		}
		switch (_goals)
		{
		case 1:
			SpritePanel1.transform.localPosition = new Vector3(TweenPosition1.from.x - 100f, 0f, SpritePanel1.transform.localPosition.z);
			TweenPosition1.from.y = 0f;
			TweenPosition1.to.y = 0f;
			SpritePanel2.transform.localPosition = new Vector3(TweenPosition1.from.x - 100f, SpritePanel2.transform.localPosition.y, SpritePanel2.transform.localPosition.z);
			SpritePanel3.transform.localPosition = new Vector3(TweenPosition1.from.x - 100f, SpritePanel3.transform.localPosition.y, SpritePanel3.transform.localPosition.z);
			break;
		case 2:
			SpritePanel1.transform.localPosition = new Vector3(TweenPosition1.from.x - 100f, (float)SpritePanel1.height * 0.5f, SpritePanel1.transform.localPosition.z);
			TweenPosition1.from.y = (float)SpritePanel1.height * 0.54f;
			TweenPosition1.to.y = (float)SpritePanel1.height * 0.54f;
			SpritePanel2.transform.localPosition = new Vector3(TweenPosition2.from.x - 100f, (float)(-SpritePanel2.height) * 0.5f, SpritePanel2.transform.localPosition.z);
			TweenPosition2.from.y = (float)(-SpritePanel2.height) * 0.54f;
			TweenPosition2.to.y = (float)(-SpritePanel2.height) * 0.54f;
			SpritePanel3.transform.localPosition = new Vector3(TweenPosition1.from.x - 100f, SpritePanel3.transform.localPosition.y, SpritePanel3.transform.localPosition.z);
			break;
		case 3:
			SpritePanel1.transform.localPosition = new Vector3(TweenPosition1.from.x - 100f, (float)SpritePanel1.height * 0.5f, SpritePanel1.transform.localPosition.z);
			TweenPosition1.from.y = SpritePanel1.height;
			TweenPosition1.to.y = SpritePanel1.height;
			SpritePanel2.transform.localPosition = new Vector3(TweenPosition2.from.x - 100f, 0f, SpritePanel2.transform.localPosition.z);
			TweenPosition2.from.y = 0f;
			TweenPosition2.to.y = 0f;
			SpritePanel3.transform.localPosition = new Vector3(TweenPosition3.from.x - 100f, (float)(-SpritePanel2.height) * 0.5f, SpritePanel2.transform.localPosition.z);
			TweenPosition3.from.y = -SpritePanel2.height;
			TweenPosition3.to.y = -SpritePanel2.height;
			break;
		}
	}

	private void GetGoalsForLevel()
	{
		_goalList = GameData.Instance.GetGoalsForLevel(UserState.Instance.CurrentLevel);
		if (_goalList == null)
		{
			_goalList = new List<GoalsData>();
			return;
		}
		for (int i = 0; i < _goalList.Count; i++)
		{
			if (_goalList[i] != null && _goalList[i].Id >= 0)
			{
				_goals++;
			}
		}
		if (GameController.instance != null && GameController.instance.GameMode != null)
		{
			_gameMode = GameController.instance.GameMode;
		}
	}

	private IEnumerator OnEnableTouch()
	{
		yield return new WaitForSeconds(waitToSkipLabel);
		WidgetPassLevel.GetComponent<Collider>().enabled = true;
		TapToSkip.SetActive(true);
		TapToSkip.GetComponent<UILabel>().SetKey("TapStart");
	}

	private void Reset()
	{
		_screenWidth = 0;
		_screenHalfWidth = 0;
		_goalList.Clear();
		_goals = 0;
		_gameMode = null;
		goalsGO.SetActive(true);
		WidgetPassLevel.GetComponent<Collider>().enabled = false;
		WidgetPassLevel.SetActive(true);
		TextureGoal.gameObject.SetActive(false);
		TweenPosition1.ResetToBeginning();
		TweenPosition2.ResetToBeginning();
		TweenPosition3.ResetToBeginning();
	}

	private void OnEnable()
	{
		Reset();
		UIController.Instance.HideTopBlockScreen();
		StartCoroutine(OnEnableTouch());
		GetGoalsForLevel();
		float num = (float)root.activeHeight / (float)ScreenResolution.Instance.GetScreenResolutionHeight;
		_screenWidth = Mathf.CeilToInt((float)ScreenResolution.Instance.GetScreenResolutionWidth * num);
		_screenHalfWidth = Mathf.CeilToInt((float)_screenWidth * 0.5f);
		RepositionAllElements();
		GoalTitle.ResetAndUpdateAnchors();
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			GoalTitle.SetKey(levelById.GoalTitle);
		}
		StartCoroutine(WaitAndDoAction(0.5f, delegate
		{
			EnableTweenPositionPrincipal();
		}));
		switch (_goals)
		{
		case 1:
			StartCoroutine(WaitAndDoAction(0.5f, delegate
			{
				EnableTweenPosition1();
			}));
			break;
		case 2:
			StartCoroutine(WaitAndDoAction(0.5f, delegate
			{
				EnableTweenPosition1();
				EnableTweenPosition2();
			}));
			break;
		case 3:
			StartCoroutine(WaitAndDoAction(0.5f, delegate
			{
				EnableTweenPosition1();
				EnableTweenPosition2();
				EnableTweenPosition3();
			}));
			break;
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			SendFunnels();
		}
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, StartInPad);
	}

	private void StartInPad()
	{
		ProxyPadController.Instance.PadControlManager.EnableTouchesPad(true);
		StartLevel();
	}

	private void SendFunnels()
	{
		switch (UserState.Instance.EpisodeMaxLevelReached)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel1);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel5);
			break;
		case 21:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartEpisode2);
			break;
		case 22:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartEpisode2Level2);
			break;
		}
	}

	private void StopGoalsAnimation()
	{
		goalsGO.SetActive(false);
		if (TextureGoal.mainTexture != null)
		{
			Resources.UnloadAsset(TextureGoal.mainTexture);
			TextureGoal.mainTexture = null;
		}
	}

	public void StartLevel()
	{
		StopGoalsAnimation();
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		if ((bool)gameObject && _gameMode.GetGameMode() != IGameMode.GameModeType.RACE && _gameMode.GetGameMode() != IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE)
		{
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
		}
		if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && !Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			GameController.instance.LevelStart();
		}
		if (GameController.instance != null && (GameController.instance.IsGameMode(IGameMode.GameModeType.RACE) || GameController.instance.IsGameMode(IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE)))
		{
			if ((bool)gameObject)
			{
				gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			}
			GUIManager.instance.ShowRaceStartCountDownWithColors();
			GUIManager.instance.CountdownFinishAction = delegate
			{
				OnCountdownEnds();
			};
		}
		GameController.instance.AddJoystick();
		if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.transform.GetComponent<CameraThirdPerson>().setKinematicAround(true, delegate
			{
				showInterface();
			});
		}
		else
		{
			if ((bool)CameraController.Instance)
			{
				CameraHelper.UpdateTriggersCamera(true);
			}
			showInterface();
		}
		SendFunnelTouchScreen();
		for (int num = 0; num < base.transform.childCount; num++)
		{
			base.transform.GetChild(num).gameObject.SetActive(false);
		}
	}

	private void SendFunnelTouchScreen()
	{
		switch (UserState.Instance.CurrentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartLevel5);
			break;
		}
	}

	private void OnCountdownEnds()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = false;
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			IGameController.IGCInstance.ProxyPlayers[i].GetDragon().DragonInputsController.IgnoreInput = false;
		}
	}

	private IEnumerator OnStartInRace()
	{
		yield return new WaitForSeconds(0.5f);
		GameController.instance.ShowGUIScene();
		GameController.instance.LevelStart();
		yield return new WaitForSeconds(0.5f);
		if (GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.RACE)
		{
			GUIManager.instance.HideRaceWithColors();
		}
	}

	public void showInterface()
	{
		if (GameController.instance.GameMode.GetGameMode() != IGameMode.GameModeType.RACE)
		{
			GameController.instance.ShowGUIScene();
			GameController.instance.LevelStart();
		}
		else
		{
			StartCoroutine(OnStartInRace());
		}
		if (UserState.Instance.CurrentLevel == 1 && GameData.Instance.GameMode == GAMEMODE.EPISODE
#if UNITY_EDITOR
            && !DL_LevelMakerNativeSession.CampaignActive
#endif
            )
		{
			GameController.instance.StartTutorial();
		}
	}

	private void OnDisable()
	{
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, StartInPad);
	}
}
