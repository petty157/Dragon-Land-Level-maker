using UnityEngine;

public class TutorialTriggerClimb : MonoBehaviour
{
	public GameObject MaxHeight;

	public TutorialManager.Tutorials TypeTutorial = TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH;

	public Collider InvisibleWall;

	private bool _firstEnter = true;

	private void Start()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.tag == "Player") || !_firstEnter)
		{
			return;
		}
		_firstEnter = false;
		if (!NeedChangeDragon())
		{
			return;
		}
		if (TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND)
		{
			TutorialClimbController tutorialClimbController = base.gameObject.AddComponent<TutorialClimbController>();
			tutorialClimbController.MaxHeight = MaxHeight;
			tutorialClimbController.invisibleWall = InvisibleWall;
			if (TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH)
			{
				tutorialClimbController.jumpTracker = EventsIds.EventClimbTutorialJumpFirst;
				tutorialClimbController.climbTracker = EventsIds.EventClimbTutorialClimbFirst;
			}
			else
			{
				tutorialClimbController.jumpTracker = EventsIds.EventClimbTutorialJumpSecond;
				tutorialClimbController.climbTracker = EventsIds.EventClimbTutorialClimbSecond;
			}
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
	}

	private bool NeedChangeDragon()
	{
		return NeedChangeDragonToEarth() || NeedChangeDragonToFire();
	}

	private void DisableIgnoreInput()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = false;
	}

	private bool NeedChangeDragonToEarth()
	{
		int idDragon = 0;
		TutorialManager.Instance.skipTutorialChangeDragon = ((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon)) ? UserState.Instance.CurrentDragonID : idDragon) == 1;
		return (TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND) && TutorialManager.Instance.CheckIsLoadTutorials(true, TypeTutorial, DisableIgnoreInput);
	}

	private bool NeedChangeDragonToFire()
	{
		int idDragon = 0;
		return (TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE || TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE_SECOND) && ((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon)) ? UserState.Instance.CurrentDragonID : idDragon) != 0 && TutorialManager.Instance.CheckIsLoadTutorials(true, TypeTutorial, DisableIgnoreInput);
	}
}
