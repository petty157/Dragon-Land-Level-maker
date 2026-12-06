using UnityEngine;

public class TutorialStepTrigger : MonoBehaviour
{
	public TutorialManager.Tutorials TutorialToTrigger = TutorialManager.Tutorials.BOOSTER_STORAGE;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (TutorialToTrigger == TutorialManager.Tutorials.BOOSTER_STORAGE && TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.BOOSTER_STORAGE, UnlockDragon))
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
			Object.Destroy(this);
		}
	}

	private void UnlockDragon()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		if (TutorialManager.Instance.ExistTutorial(TutorialManager.Tutorials.BOOSTER_ATTACK))
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = true;
		}
	}
}
