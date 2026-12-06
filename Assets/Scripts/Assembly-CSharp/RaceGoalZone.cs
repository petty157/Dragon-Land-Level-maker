using UnityEngine;

public class RaceGoalZone : MonoBehaviour
{
	private bool _firstEnter = true;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _firstEnter)
		{
			EventController.instance.LevelComplete(IGameController.IGCInstance.PlayerControllerProxyRef);
			GameController.instance.GameMode.GameWins(1f);
			_firstEnter = false;
		}
		else if (other.tag == "PlayerBot" && _firstEnter)
		{
			GameController.instance.GameMode.GameLose(false);
			_firstEnter = false;
		}
	}
}
