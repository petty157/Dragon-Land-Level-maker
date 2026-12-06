using UnityEngine;

public class SpawnNetworkPlayer : SpawnBotInfo
{
	public int PlayerIndex = 1;

	private void Start()
	{
		if (MultiplayerGameController.instance != null && MultiplayerGameController.instance.IsNetWorkedGame())
		{
			int num = (int)PhotonNetwork.player.customProperties["DL_ID"];
			if (num == PlayerIndex)
			{
				int num2 = PlayerIndex - 1;
				GameObject gameObject = PhotonNetwork.Instantiate(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).PrefabMultiplayerName, base.transform.position, base.transform.rotation, 0, new object[2]
				{
					num2,
					PhotonNetwork.player.name
				});
				DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
				component.GetComponent<DragonInputsController>().IgnoreInput = true;
				NetworkGameController.instance.SetLocalPlayer(component);
			}
			if (PhotonNetwork.isMasterClient && NetworkGameInfo.Instance.IsBot(PlayerIndex))
			{
				int num3 = PlayerIndex - 1;
				GameObject gameObject2 = PhotonNetwork.InstantiateSceneObject(GameData.Instance.GetDragonById(NetworkGameInfo.Instance.Dragons[num3]).PrefabMultiplayerName, base.transform.position, base.transform.rotation, 0, new object[2]
				{
					num3,
					NetworkGameInfo.Instance.NameByID[num3]
				});
				gameObject2.GetComponent<DragonCharacterController>().IsBot = true;
				gameObject2.GetComponent<DragonInputsController>().IgnoreInput = true;
				gameObject2.tag = "PlayerBot";
			}
		}
	}
}
