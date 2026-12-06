using UnityEngine;

public class GUITutorialFire : MonoBehaviour
{
	public UILabel StepTitle;

	public UIWidget TutorialMain;

	public UIWidget TutorialStep1;

	public UIWidget TutorialStep1Reward;

	public UIWidget TutorialComplete;

	private void Start()
	{
		ShowTutorialStep(1);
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
			Object.FindObjectOfType<JoystickController>().FireButton.GetComponent<HighlightButton>().HighLight();
			TutorialStep1.gameObject.SetActive(true);
			StepTitle.gameObject.SetActive(true);
			StepTitle.SetKey("Shoot");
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
}
