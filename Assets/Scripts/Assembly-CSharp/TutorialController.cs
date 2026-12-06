using System.Collections;
using UnityEngine;

public class TutorialController : MonoBehaviour
{
	public enum TutorialEvent
	{
		TutorialEventDisabled = -1,
		TutorialEventJoystickMove = 0,
		TutorialEventJump = 1,
		TutorialEventKill = 2,
		TutorialEventDoubleJump = 3,
		TutorialEventGlide = 4,
		TutorialEventDoubleJumpExtended = 5,
		TutorialEventClimb = 6
	}

	public static TutorialController instance;

	public TutorialEvent FirstEventTutorial;

	public StartTriggerTutorial startTriggerTutorial;

	protected TutorialEvent _currentTutorialStep;

	protected int _count;

	protected bool _completed;

	protected bool _enabledTutorial;

	protected GUITutorial _guiTutorial;

	protected JoystickController _jc;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		Init();
		if (UserState.Instance.CurrentLevel == 1)
		{
			LoadVideo();
		}
	}

	protected virtual void Init()
	{
		_currentTutorialStep = TutorialEvent.TutorialEventDisabled;
	}

	protected virtual void CheckSkipTutorial()
	{
		_enabledTutorial = false;
	}

	private void LoadVideo()
	{
		if (OSAppNotificationTracker.Instance != null)
		{
			OSAppNotificationTracker.Instance.ReadyToPlayVideo = true;
		}
	}

	public GUITutorial GetTutorialScreen()
	{
		return _guiTutorial;
	}

	public virtual void StartTutorial()
	{
		_enabledTutorial = true;
		_jc = GameController.instance.JoystickControllerRef;
		GameController.instance.CurrentTutorial = TutorialType.BASIC;
		ShowScreen(false);
	}

	public GUITutorial CreateTutorialScreen()
	{
		GameObject gameObject = GameObject.Find("GUITutorial");
		if (!gameObject)
		{
			gameObject = Object.Instantiate(Resources.Load("Tutorial/GUITutorial")) as GameObject;
			gameObject.name = "GUITutorial";
		}
		return gameObject.GetComponent<GUITutorial>();
	}

	protected void ShowScreen(bool isBigTutorial)
	{
		if (!_guiTutorial)
		{
			_guiTutorial = Object.FindObjectOfType<GUITutorial>();
		}
		_guiTutorial.EnableTutorial(true);
		if (_currentTutorialStep != TutorialEvent.TutorialEventClimb)
		{
			_currentTutorialStep = FirstEventTutorial;
		}
		_guiTutorial.ShowTutorialStep(_currentTutorialStep, isBigTutorial);
	}

	public void OnTriggerEvent()
	{
		if (!(_guiTutorial == null))
		{
			_enabledTutorial = true;
			_guiTutorial.ShowTutorialStep(_currentTutorialStep, _currentTutorialStep == TutorialEvent.TutorialEventKill);
		}
	}

	public void OnDissapearScreen()
	{
		_guiTutorial.DissapearScreenAttack();
	}

	private void EventMoveJoystickComplete()
	{
		_guiTutorial.ShowRewardForStep();
		_currentTutorialStep = TutorialEvent.TutorialEventJump;
		GetDragon().GetInputController()._ignoreMovement = false;
	}

	private void EventJumpComplete()
	{
		_guiTutorial.ShowRewardForStep();
		_currentTutorialStep = TutorialEvent.TutorialEventKill;
		JoystickController joystickControllerRef = GameController.instance.JoystickControllerRef;
		joystickControllerRef.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		joystickControllerRef.EnableArrowTutorialJump(false);
	}

	private void EventKillComplete()
	{
		_guiTutorial.ShowRewardForStep();
		JoystickController joystickControllerRef = GameController.instance.JoystickControllerRef;
		joystickControllerRef.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		DestroyBarrierEnemy();
		_currentTutorialStep = TutorialEvent.TutorialEventDoubleJump;
	}

	private void EventDoubleJumpComplete()
	{
		if (_count == 0)
		{
			PassToDoubleJump();
		}
		else
		{
			FinishDoubleJump();
		}
	}

	private void PassToDoubleJump()
	{
		_count++;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpClickJumpFirstLevel);
		GetDragon().TutorialNoGravity = true;
		_guiTutorial.ChangeStep4Text();
	}

	private void FinishDoubleJump()
	{
		_guiTutorial.ShowRewardForStep();
		_currentTutorialStep = TutorialEvent.TutorialEventDisabled;
		GetDragon().TutorialNoGravity = false;
		GetDragon().GetInputController()._ignoreMovement = false;
		StartCoroutine(RewardAndShowTutorialComplete(2f));
		GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpClickDoubleJumpFirstLevel);
	}

	protected DragonCharacterController GetDragon()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}

	public void TutorialEventComplete()
	{
		if (GameController.instance != null)
		{
			GameController.instance.ApplyTimeCounter = true;
		}
		switch (_currentTutorialStep)
		{
		case TutorialEvent.TutorialEventJoystickMove:
			EventMoveJoystickComplete();
			_enabledTutorial = false;
			break;
		case TutorialEvent.TutorialEventJump:
			EventJumpComplete();
			_enabledTutorial = false;
			break;
		case TutorialEvent.TutorialEventKill:
			EventKillComplete();
			_enabledTutorial = false;
			break;
		case TutorialEvent.TutorialEventDoubleJump:
			EventDoubleJumpComplete();
			break;
		}
	}

	public bool IsTutorialJumpOrDoubleEnabled()
	{
		return IsTutorialJumpEnabled() || IsTutorialDoubleJump() || IsTutorialDoubleJumpExtendedEnabled();
	}

	public bool IsTutorialDoubleJumpOrDoubleJumpExtended()
	{
		return IsTutorialDoubleJump() || IsTutorialDoubleJumpExtendedEnabled();
	}

	public bool IsTutorialDoubleJump()
	{
		return instance.IsTutorialEnabled(TutorialEvent.TutorialEventDoubleJump);
	}

	public bool IsTutorialJumpEnabled()
	{
		return instance.IsTutorialEnabled(TutorialEvent.TutorialEventJump);
	}

	public bool IsTutorialDoubleJumpExtendedEnabled()
	{
		return instance.IsTutorialEnabled(TutorialEvent.TutorialEventDoubleJumpExtended);
	}

	public bool IsTutorialGlideEnabled()
	{
		return instance.IsTutorialEnabled(TutorialEvent.TutorialEventGlide);
	}

	public bool IsTutorialEnabled(TutorialEvent tutorialStep)
	{
		return _currentTutorialStep == tutorialStep && _enabledTutorial;
	}

	private void DestroyBarrierEnemy()
	{
		Object.Destroy(GameObject.Find("TutorialBlocker"));
	}

	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		WaitAndHideTutorial();
	}

	private void WaitAndHideTutorial()
	{
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		Object.Destroy(base.gameObject);
		Object.Destroy(_guiTutorial.gameObject);
	}

	private void OnDisable()
	{
		instance = null;
	}
}
