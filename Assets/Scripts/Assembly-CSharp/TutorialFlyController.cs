using System.Collections;
using UnityEngine;

public class TutorialFlyController : TutorialController
{
	public int jumpTutorialId;

	public int flyTutorialId;

	private bool _screenActive = true;

	private void Start()
	{
		Init();
		CheckSkipTutorial();
	}

	private void Update()
	{
		DragonCharacterController dragon = GetDragon();
		DragonMovementControllerGlide component = dragon.GetComponent<DragonMovementControllerGlide>();
		if (_screenActive && (bool)component && component.FlyingCounter > 0f && (bool)_guiTutorial)
		{
			_screenActive = false;
			_guiTutorial.DissapearScreenAttack();
		}
		if ((bool)component && component.FlyingCounter > 1f)
		{
			DragonFlies();
		}
	}

	public override void StartTutorial()
	{
		_enabledTutorial = true;
		_jc = GameController.instance.JoystickControllerRef;
		GetDragon().GetInputController()._ignoreMovement = true;
		_jc.JumpButton.GetComponent<HighlightButton>().HighLight();
		OnStartTutorial();
	}

	private void OnStartTutorial()
	{
		_guiTutorial = CreateTutorialScreen();
		GameController.instance.CurrentTutorial = TutorialType.GLIDE;
		_guiTutorial.EnableTutorial(true);
		_enabledTutorial = true;
		EventTrackerHelper.Funnel("GameEvent", jumpTutorialId);
		GetDragon().TutorialFly = this;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = false;
		ShowScreen(true);
	}

	public void DragonJumps()
	{
		DragonCharacterController dragon = GetDragon();
		if (_enabledTutorial && !_completed)
		{
			dragon.TutorialNoGravity = true;
			dragon.GetInputController()._ignoreMovement = true;
			_guiTutorial.ChangeGlideStepText();
			_jc.FlyButton.GetComponent<HighlightButton>().HightLightGlide();
			_jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			_jc.EnableArrowTutorialFly(true, "tid_tutorial_hold");
			if ((bool)base.transform.GetChild(0).Find("TutorialBarrierAdvance"))
			{
				Object.Destroy(base.transform.GetChild(0).Find("TutorialBarrierAdvance").gameObject);
			}
		}
	}

	public void DragonFlies()
	{
		DragonCharacterController dragon = GetDragon();
		if (_enabledTutorial && !_completed)
		{
			_jc.FlyButton.GetComponent<HighlightButton>().StopHighLight();
			_jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			_jc.EnableArrowTutorialFly(false, string.Empty);
			_completed = true;
			dragon.TutorialNoGravity = false;
			if ((bool)base.transform.GetChild(0).Find("TutorialBarrierAdvance"))
			{
				Object.Destroy(base.transform.GetChild(0).Find("TutorialBarrierAdvance").gameObject);
			}
			_guiTutorial.DissapearScreenAttack();
			dragon.GetInputController()._ignoreMovement = false;
			StartCoroutine(RewardAndShowTutorialComplete(1f));
			EventTrackerHelper.Funnel("GameEvent", flyTutorialId);
		}
	}

	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		if ((bool)GameController.instance)
		{
			GameController.instance.ApplyTimeCounter = true;
		}
		DragonCharacterController dcc = GetDragon();
		_guiTutorial.ShowRewardForStep();
		_guiTutorial.RemoveScreens();
		yield return new WaitForSeconds(seconds);
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = true;
		dcc.TutorialFly = null;
		Object.Destroy(base.gameObject);
		Object.Destroy(_guiTutorial.gameObject);
	}
}
