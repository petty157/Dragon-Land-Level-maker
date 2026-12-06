using UnityEngine;

public class GuiTutorialDoubleJump : MonoBehaviour
{
	public UILabel StepTitle;

	public UIWidget TutorialMain;

	public UIWidget TutorialStep1;

	public UIWidget TutorialStep1Reward;

	public UIWidget TutorialComplete;

	public UITexture ScreenTutorial;

	private void Start()
	{
		ShowTutorialStep(1);
	}

	public void DisappearScreen()
	{
		ScreenTutorial.gameObject.SetActive(false);
	}

	public void ShowTutorialStep(int step)
	{
		if (!TutorialMain.gameObject.activeSelf)
		{
			TutorialMain.gameObject.SetActive(true);
		}
		HideAllSteps();
		if (step == 1)
		{
			TutorialStep1.gameObject.SetActive(true);
			StepTitle.gameObject.SetActive(true);
		}
		else
		{
			StepTitle.Clear();
		}
	}

	public void ShowTutorialComplete()
	{
		HideAllSteps();
		StepTitle.Clear();
		TutorialComplete.gameObject.SetActive(true);
	}

	public void ShowRewardForStep(int step)
	{
		HideAllSteps();
		if (step == 1)
		{
			TutorialStep1Reward.gameObject.SetActive(true);
		}
	}

	public void HideAllSteps()
	{
		TutorialStep1.gameObject.SetActive(false);
		TutorialStep1Reward.gameObject.SetActive(false);
	}

	public void HideTutorial()
	{
		TutorialMain.gameObject.SetActive(false);
	}

	public void ChangeDoubleStepText()
	{
		GameObject.Find("TutorialStep1Label").GetComponent<UILabel>().SetKey("tid_tutorial_double_jump_step_2");
	}
}
