using UnityEngine;

public class TutorialInsideTriggerClimb : MonoBehaviour
{
	private bool _firstEnter = true;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _firstEnter)
		{
			_firstEnter = false;
			if (TutorialManager.Instance.IsTutorialActive())
			{
				TutorialManager.Instance.DestroyScreenBlocked();
				TutorialClimbController tutorialClimbController = Object.FindObjectOfType<TutorialClimbController>();
				tutorialClimbController.StartTutorial();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.forward = base.transform.forward;
			}
		}
	}
}
