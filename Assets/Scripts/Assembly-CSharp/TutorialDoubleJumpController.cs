using System.Collections;
using UnityEngine;

public class TutorialDoubleJumpController : TutorialController
{
	public int startTutorialId;

	public int jumpTutorialId;

	public int doubleJumpTutorialId;

	private void Start()
	{
		Init();
		CheckSkipTutorial();
	}

	public override void StartTutorial()
	{
		_jc = GameController.instance.JoystickControllerRef;
		StartCoroutine(BlockedControls());
		GetDragon().GetInputController()._ignoreMovement = true;
		_jc.JumpButton.GetComponent<HighlightButton>().HighLight();
		_jc.EnableLabelArrow(true, string.Empty);
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = false;
		OnStartTutorial();
	}

	private void OnStartTutorial()
	{
		_guiTutorial = CreateTutorialScreen();
		GameController.instance.CurrentTutorial = TutorialType.BASIC;
		_guiTutorial.EnableTutorial(true);
		_enabledTutorial = true;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep1);
		GetDragon().TutorialDoubleJump = this;
		ShowScreen(true);
	}

	private IEnumerator BlockedControls()
	{
		GetDragon().GetInputController().IgnoreInput = true;
		yield return new WaitForSeconds(1f);
		GetDragon().GetInputController().IgnoreInput = false;
	}

	public void DragonFirstJump()
	{
		DragonCharacterController dragon = GetDragon();
		dragon.TutorialNoGravity = true;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep2);
		dragon.GetInputController()._ignoreMovement = true;
		_guiTutorial.ChangeDoubleStepText();
		_guiTutorial.DissapearScreenAttack();
		_jc.EnableLabelArrow(true, "tid_tutorial_tap_twice");
		if ((bool)base.transform.GetChild(0).Find("TutorialBarrierAdvance"))
		{
			Object.Destroy(base.transform.GetChild(0).Find("TutorialBarrierAdvance").gameObject);
		}
	}

	public void DragonJumps()
	{
		if (_enabledTutorial && !_completed)
		{
			if (_count == 0)
			{
				_count++;
				DragonFirstJump();
			}
			else
			{
				DragonSecondJump();
			}
		}
	}

	public void DragonSecondJump()
	{
		DragonCharacterController dragon = GetDragon();
		_jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		_jc.ShowCheck();
		_completed = true;
		dragon.TutorialNoGravity = false;
		dragon.GetInputController()._ignoreMovement = false;
		StartCoroutine(RewardAndShowTutorialComplete(1f));
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep4);
	}

	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		DragonCharacterController dcc = GetDragon();
		_guiTutorial.ShowRewardForStep();
		_guiTutorial.RemoveScreens();
		yield return new WaitForSeconds(seconds);
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		dcc.TutorialDoubleJump = null;
		dcc.GetInputController()._ignoreMovement = false;
		Object.Destroy(base.gameObject);
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = true;
		Object.Destroy(_guiTutorial.gameObject);
	}
}
