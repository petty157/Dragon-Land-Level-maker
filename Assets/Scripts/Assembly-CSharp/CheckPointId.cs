using UnityEngine;

public class CheckPointId : MonoBehaviour
{
	public int idCheckPoint = 1;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			if (MultiplayerGameController.instance != null)
			{
				MultiplayerGameController.instance.SetPlayerCheckpoint(other.GetComponent<DragonCharacterController>().playerID, idCheckPoint);
			}
			else
			{
				((GameModeRace)GameController.instance.GameMode).checkPointPlayer = idCheckPoint;
			}
		}
		else if (other.tag == "PlayerBot")
		{
			if (MultiplayerGameController.instance != null)
			{
				MultiplayerGameController.instance.SetPlayerCheckpoint(other.GetComponent<DragonCharacterController>().playerID, idCheckPoint);
			}
			else
			{
				((GameModeRace)GameController.instance.GameMode).checkPointBot = idCheckPoint;
			}
		}
	}
}
