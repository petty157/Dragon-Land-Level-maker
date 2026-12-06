using UnityEngine;

public class PopUpPhotonDisconnected : MonoBehaviour
{
	public void ClosePopup()
	{
		IGameController.IGCInstance.LevelEnd(false);
		UserState.Instance.LevelCompleteMultiplayer(false, false, true, -1, NetworkGameInfo.Instance.BotCount(), 0);
		NetworkGameInfo.Instance.ClearGameObjects();
		ServiceLocator.Instance.LoadInitScreen();
	}
}
