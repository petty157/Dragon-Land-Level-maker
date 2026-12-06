using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkBoosterBox : MonoBehaviour
{
	public GameObject MeshBoxON;

	public GameObject MeshBoxOFF;

	public ParticleSystem BoosterParticles;

	private List<ProxyPlayer> _pickedBy;

	private void Start()
	{
		_pickedBy = new List<ProxyPlayer>();
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.up * 360f * Time.deltaTime * -0.25f);
	}

	private void OnTriggerStay(Collider other)
	{
		if (!other.CompareTag("Player") && !other.CompareTag("PlayerBot"))
		{
			return;
		}
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
		if (!component.PowerUpDragonController.PowerUpControllerRef.HasNetworkPowerUp() && !_pickedBy.Contains(proxyPlayer))
		{
			NetworkBoosterType type = GameData.Instance.GetMultiplayerBoosterForPosition(MultiplayerGameController.instance.GetCurrentRankPosition(proxyPlayer));
			if (NetworkGameInfo.Instance != null && NetworkGameInfo.Instance.debugBoosterType != NetworkBoosterType.NONE)
			{
				type = NetworkGameInfo.Instance.debugBoosterType;
			}
			NetworkPowerUp networkPowerUp = new NetworkPowerUp(type);
			component.NetworkPowerUpPicked(networkPowerUp);
			_pickedBy.Add(proxyPlayer);
			if (!component.IsBot && (!component.GetComponent<PhotonView>() || component.GetComponent<PhotonView>().isMine))
			{
				MeshBoxON.SetActive(false);
				MeshBoxOFF.SetActive(true);
				BoosterParticles.enableEmission = false;
			}
			MasterAudio.PlaySound3DAtVector3AndForget("GPPowerUpPicked", other.transform.position);
		}
	}
}
