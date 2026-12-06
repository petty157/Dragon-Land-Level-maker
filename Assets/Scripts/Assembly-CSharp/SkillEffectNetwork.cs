using DarkTonic.MasterAudio;
using UnityEngine;

public class SkillEffectNetwork : MonoBehaviour
{
	private float _goldBonus;

	private void Start()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (!GetComponent<PhotonView>().isMine)
		{
			return;
		}
		DragonData dragonById = GameData.Instance.GetDragonById(component.DragonID);
		if (dragonById.HasNetworkBooster())
		{
			NetworkBoosterType networkBooster = dragonById.GetNetworkBooster();
			NetworkPowerUp networkPowerUp = new NetworkPowerUp(networkBooster);
			component.NetworkPowerUpPicked(networkPowerUp);
			if (component == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
			{
				MasterAudio.PlaySound3DAtVector3AndForget("GPPowerUpPicked", component.transform.position);
			}
		}
		if (!component.IsBot)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
			_goldBonus = dragonOwnedById.StatGold();
		}
	}

	public float GetGoldMultiplierPercent()
	{
		return _goldBonus;
	}
}
