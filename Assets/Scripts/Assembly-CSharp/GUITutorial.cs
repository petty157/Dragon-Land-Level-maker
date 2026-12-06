using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUITutorial : MonoBehaviour
{
	public delegate bool DissapearScreen();

	public UIWidget TutorialMain;

	public UIWidget TutorialStep;

	public UILabel TutorialStepReward;

	public UILabel TutorialText;

	public ChangeTextureTutorial TutorialScreen;

	public ChangeTextureTutorial TutorialScreenBig;

	public List<TextureTutorialData> texturesTutorialData = new List<TextureTutorialData>();

	public event DissapearScreen OnDissapear;

	private void Update()
	{
		if (this.OnDissapear != null && this.OnDissapear())
		{
			DissapearScreenAttack();
		}
	}

	public void DissapearScreenAttack()
	{
		if (TutorialText.enabled)
		{
			this.OnDissapear = null;
			TutorialScreen.gameObject.SetActive(false);
			TutorialScreenBig.gameObject.SetActive(false);
		}
	}

	public void RemoveScreens()
	{
		TutorialScreen.RemoveScreens();
		TutorialScreenBig.RemoveScreens();
	}

	private void ReloadScreenAnimation(int step, bool screenBig)
	{
		ChangeTextureTutorial changeTextureTutorial = ((!screenBig) ? TutorialScreen : TutorialScreenBig);
		List<GameObject> list = new List<GameObject>();
		if (step < texturesTutorialData.Count)
		{
			TextureTutorialData textureTutorialData = texturesTutorialData[step];
			TutorialScreen.Textures.Clear();
			TutorialScreenBig.Textures.Clear();
			for (int i = 0; i < textureTutorialData.texturesToPass.Count; i++)
			{
				list.Add(textureTutorialData.texturesToPass[i]);
			}
			changeTextureTutorial.ChangeTextures(list);
			changeTextureTutorial.MainImageTime = textureTutorialData.MainImageTime;
			changeTextureTutorial.TimeBetweenImages = textureTutorialData.TimeBetweenImages;
			changeTextureTutorial.LastImageTime = textureTutorialData.LastImageTime;
		}
	}

	public void EnableTutorial(bool enabled)
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = false;
		}
		TutorialMain.gameObject.SetActive(enabled);
	}

	public void ShowTutorialStep(TutorialController.TutorialEvent step, bool isScreenBig, bool reloadScreen = true)
	{
		if (GameController.instance != null)
		{
			GameController.instance.ApplyTimeCounter = false;
		}
		TutorialText.gameObject.SetActive(true);
		if (isScreenBig)
		{
			TutorialScreenBig.gameObject.SetActive(true);
			TutorialScreen.gameObject.SetActive(false);
		}
		else
		{
			TutorialScreen.gameObject.SetActive(true);
			TutorialScreenBig.gameObject.SetActive(false);
		}
		if (reloadScreen)
		{
			ReloadScreenAnimation((int)step, isScreenBig);
		}
		switch (step)
		{
		case TutorialController.TutorialEvent.TutorialEventJoystickMove:
			TutorialText.SetKey("Tutorial1");
			TutorialStepReward.SetKey("VGood");
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventTouchMoveJoystickFirstLevel);
			break;
		case TutorialController.TutorialEvent.TutorialEventJump:
			TutorialText.SetKey("Tutorial3");
			TutorialStepReward.SetKey("Awesome");
			GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().HighLight();
			GameController.instance.JoystickControllerRef.EnableArrowTutorialJump(true);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventJumpButtonFirstLevel);
			break;
		case TutorialController.TutorialEvent.TutorialEventKill:
			TutorialText.SetKey("Tutorial7");
			TutorialStepReward.SetKey("Maravellous");
			TutorialEnemyArrow.Instance.Highlight();
			GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().HighLight();
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventJumpOnEnemyFirstLevel);
			StartCoroutine(BlockedMovement(2f));
			break;
		case TutorialController.TutorialEvent.TutorialEventDoubleJump:
			TutorialText.SetKey("Tutorial4");
			TutorialStepReward.SetKey("Maravellous");
			GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().HighLight();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = true;
			StartCoroutine(BlockedMovement(0.5f));
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpFirstStepFirstLevel);
			break;
		case TutorialController.TutorialEvent.TutorialEventClimb:
			TutorialText.SetKey("tid_tutorial_double_jump_step_1");
			TutorialStepReward.SetKey("VGood");
			break;
		case TutorialController.TutorialEvent.TutorialEventGlide:
			TutorialText.SetKey("tid_tutorial_double_jump_step_1");
			TutorialStepReward.SetKey("VGood");
			break;
		case TutorialController.TutorialEvent.TutorialEventDoubleJumpExtended:
			TutorialText.SetKey("tid_tutorial_double_jump_step_1");
			TutorialStepReward.SetKey("Maravellous");
			break;
		}
	}

	private IEnumerator BlockedMovement(float blocked)
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		yield return new WaitForSeconds(blocked);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
	}

	public void ShowRewardForStep()
	{
		TutorialStepReward.gameObject.SetActive(true);
		TutorialText.SetText(string.Empty);
		TutorialText.gameObject.SetActive(false);
		TutorialScreen.RemoveScreens();
		TutorialScreen.gameObject.SetActive(false);
		TutorialScreenBig.RemoveScreens();
		TutorialScreenBig.gameObject.SetActive(false);
	}

	public void ChangeGlideStepText()
	{
		TutorialScreenBig.Textures.Clear();
		TutorialScreenBig.gameObject.SetActive(false);
		TutorialText.SetKey("Tutorial10");
	}

	public void ChangeClimbStepText()
	{
		TutorialScreenBig.Textures.Clear();
		TutorialScreenBig.gameObject.SetActive(false);
		TutorialText.SetKey("tid_tutorial_step_climb");
	}

	public void ShowTutorialComplete()
	{
		TutorialText.SetKey("Tutorial6");
		TutorialText.gameObject.SetActive(true);
	}

	public void HideTutorial()
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = true;
		}
		TutorialMain.gameObject.SetActive(false);
	}

	public void ChangeStep4Text()
	{
		StartCoroutine(ShowStep4TextPart2());
	}

	private IEnumerator ShowStep4TextPart2()
	{
		yield return new WaitForSeconds(0.2f);
		TutorialText.SetKey("Tutorial5");
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondStepFirstLevel);
	}

	public void ChangeDoubleStepText()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep3);
		TutorialText.SetKey("tid_tutorial_double_jump_step_2");
	}
}
