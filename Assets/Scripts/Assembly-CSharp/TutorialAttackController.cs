using System.Collections;
using UnityEngine;

public class TutorialAttackController : MonoBehaviour
{
	private GUITutorialFire _guiTutorialFire;

	private bool _started;

	private void Start()
	{
		if (UserState.Instance.CurrentLevel < UserState.Instance.MaxLevelReached)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void StartTutorial()
	{
		if (!_started)
		{
			ServiceLocator.Instance.LoadingManager.LoadLevelAdditive("GUITutorialFire");
			Object.FindObjectOfType<JoystickController>().EnableArrowTutorialFire(true);
			_started = true;
			EventTrackerHelper.Funnel("GameEvent", 1062);
			GameController.instance.CurrentTutorial = TutorialType.ATTACK;
		}
	}

	public void DragonAttacks()
	{
		Object.FindObjectOfType<JoystickController>().FireButton.GetComponent<HighlightButton>().StopHighLight();
		EventTrackerHelper.Funnel("GameEvent", 1063);
		StartCoroutine(RewardAndShowTutorialComplete(1f));
	}

	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		Object.FindObjectOfType<JoystickController>().EnableArrowTutorialFire(false);
		_guiTutorialFire = Object.FindObjectOfType<GUITutorialFire>();
		_guiTutorialFire.ShowRewardForStep(1);
		yield return new WaitForSeconds(seconds);
		GameController.instance.LevelStart();
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		Object.Destroy(base.gameObject);
		Object.Destroy(_guiTutorialFire.gameObject);
	}
}
