using System.Collections;
using UnityEngine;

public class TutorialClimbController : TutorialController
{
	public enum PhaseTutorialClimb
	{
		JUMP = 0,
		CLIMB = 1,
		DOWN = 2
	}

	private const float kInitAxisFixed = -1000f;

	public GameObject MaxHeight;

	public int jumpTracker = 8176;

	public int climbTracker = 8177;

	public Collider invisibleWall;

	private float _magnetWall = -1f;

	private bool _screenActive = true;

	private float _axisFixed = -1000f;

	private PhaseTutorialClimb _stepClimb;

	private float minSep = 0.5f;

	public bool BlockJump
	{
		get
		{
			return _stepClimb != PhaseTutorialClimb.JUMP;
		}
	}

	private void Start()
	{
		Init();
	}

	private void UpdatePositionInWall(DragonCharacterController dcc)
	{
		if (_axisFixed != -1000f)
		{
			if ((base.transform.localRotation.eulerAngles.y == -90f || base.transform.localRotation.eulerAngles.y == 270f) && dcc.transform.position.x > _axisFixed + minSep)
			{
				Vector3 position = dcc.transform.position;
				position.x = _axisFixed + minSep;
				dcc.transform.position = position;
			}
			else if ((base.transform.localRotation.eulerAngles.y == -90f || base.transform.localRotation.eulerAngles.y == 270f) && dcc.transform.position.x < _axisFixed - minSep)
			{
				Vector3 position2 = dcc.transform.position;
				position2.x = _axisFixed - minSep;
				dcc.transform.position = position2;
			}
			else if (base.transform.localRotation.eulerAngles.y == 0f && dcc.transform.position.z < _axisFixed - minSep)
			{
				Vector3 position3 = dcc.transform.position;
				position3.z = _axisFixed - minSep;
				dcc.transform.position = position3;
			}
			else if (base.transform.localRotation.eulerAngles.y == 0f && dcc.transform.position.z > _axisFixed + minSep)
			{
				Vector3 position4 = dcc.transform.position;
				position4.z = _axisFixed + minSep;
				dcc.transform.position = position4;
			}
		}
	}

	private void Update()
	{
		if (!_completed)
		{
			DragonCharacterController dragon = GetDragon();
			if ((bool)dragon && (bool)dragon.GetComponent<DragonMovementControllerWallClimb>() && !dragon.GetComponent<DragonMovementControllerWallClimb>().Climbing && _stepClimb == PhaseTutorialClimb.CLIMB)
			{
				dragon.transform.forward = base.transform.forward;
			}
			if (_screenActive && (bool)dragon.GetComponent<DragonMovementControllerWallClimb>() && dragon.GetComponent<DragonMovementControllerWallClimb>().ClimbingCounter > 0f && (bool)_guiTutorial)
			{
				_screenActive = false;
				_guiTutorial.DissapearScreenAttack();
			}
			if ((bool)dragon.GetComponent<DragonMovementControllerWallClimb>() && !dragon.GetComponent<DragonMovementControllerWallClimb>().Climbing && _stepClimb == PhaseTutorialClimb.CLIMB)
			{
				UpdatePositionInWall(dragon);
				dragon.GetInputController()._ignoreMovement = true;
			}
			else if (_stepClimb == PhaseTutorialClimb.CLIMB)
			{
				dragon.GetInputController()._ignoreMovement = false;
				UpdatePositionInWall(dragon);
			}
			if ((bool)dragon.GetComponent<DragonMovementControllerWallClimb>() && dragon.GetComponent<DragonMovementControllerWallClimb>().ClimbingCounter > 1.5f)
			{
				DragonClimb();
			}
			if ((bool)dragon.GetComponent<DragonMovementControllerWallClimb>() && dragon.transform.position.y >= MaxHeight.transform.position.y)
			{
				dragon.TutorialNoGravity = false;
				_stepClimb = PhaseTutorialClimb.DOWN;
				invisibleWall.enabled = false;
			}
			if (dragon.IsGrounded && _stepClimb == PhaseTutorialClimb.DOWN)
			{
				_stepClimb = PhaseTutorialClimb.JUMP;
			}
			if (dragon.IsGrounded && dragon.transform.position.y >= MaxHeight.transform.position.y && dragon.transform.up.y == 1f)
			{
				DragonClimb();
			}
		}
	}

	private void FixedUpdate()
	{
		DragonCharacterController dragon = GetDragon();
		DragonData dragonById = GameData.Instance.GetDragonById(dragon.DragonID);
		if (_magnetWall >= 0f && _magnetWall < 0.5f)
		{
			_magnetWall += Time.deltaTime;
			dragon.GetComponent<CharacterController>().Move(dragon.transform.forward * dragonById.CalcSpeedForDragon(UserState.Instance.GetDragonLevel(dragon.DragonID)) * Time.deltaTime);
		}
		else if (_magnetWall >= 0.5f)
		{
			_magnetWall = -1f;
			if (base.transform.forward.x != 0f)
			{
				_axisFixed = dragon.transform.position.x;
			}
			else
			{
				_axisFixed = dragon.transform.position.z;
			}
		}
	}

	public override void StartTutorial()
	{
		GetDragon().GetInputController().IgnoreInput = false;
		_enabledTutorial = true;
		_jc = GameController.instance.JoystickControllerRef;
		GetDragon().GetInputController()._ignoreMovement = true;
		_jc.JumpButton.GetComponent<HighlightButton>().HighLight();
		OnStartTutorial();
		TutorialManager.Instance.DestroyScreenBlocked();
		UIController.Instance.ShowTopBlockScreen();
	}

	private void OnStartTutorial()
	{
		_guiTutorial = CreateTutorialScreen();
		GameController.instance.CurrentTutorial = TutorialType.CLIMB;
		_guiTutorial.EnableTutorial(true);
		_enabledTutorial = true;
		_currentTutorialStep = TutorialEvent.TutorialEventClimb;
		EventTrackerHelper.Funnel("GameEvent", jumpTracker);
		GetDragon().TutorialClimb = this;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = false;
		ShowScreen(true);
	}

	public void DragonJumps()
	{
		DragonCharacterController dragon = GetDragon();
		if (_enabledTutorial && !_completed)
		{
			_stepClimb = PhaseTutorialClimb.CLIMB;
			_magnetWall = 0f;
			dragon.TutorialNoGravity = true;
			_guiTutorial.ChangeClimbStepText();
			GetDragon().GetInputController()._ignoreMovement = false;
			dragon.DragonMovementController.ForceMaxJumpCount();
			_jc.FlyButton.GetComponent<HighlightButton>().HightLightGlide();
			_jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			_jc.EnableArrowTutorialFly(true, "tid_tutorial_hold");
			invisibleWall.enabled = true;
		}
	}

	public void DragonClimb()
	{
		DragonCharacterController dragon = GetDragon();
		if (_enabledTutorial && !_completed)
		{
			_jc.FlyButton.GetComponent<HighlightButton>().StopHighLight();
			_jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			_jc.EnableArrowTutorialFly(false, string.Empty);
			_completed = true;
			dragon.TutorialNoGravity = false;
			dragon.GetInputController()._ignoreMovement = false;
			_guiTutorial.DissapearScreenAttack();
			UIController.Instance.HideTopBlockScreen();
			TutorialManager.Instance.LevelComplete();
			StartCoroutine(RewardAndShowTutorialComplete(1f));
			EventTrackerHelper.Funnel("GameEvent", climbTracker);
		}
	}

	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		TutorialManager.Instance.ThrowEvent();
		DragonCharacterController dcc = GetDragon();
		_guiTutorial.ShowRewardForStep();
		_guiTutorial.RemoveScreens();
		yield return new WaitForSeconds(seconds);
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = true;
		dcc.TutorialClimb = null;
		Object.Destroy(base.gameObject);
		Object.Destroy(_guiTutorial.gameObject);
	}
}
