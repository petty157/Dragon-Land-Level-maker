using System.Collections.Generic;
using UnityEngine;

public class SafeZoneOverride : MonoBehaviour
{
	private const float kRayCastDown = 20f;

	private void Start()
	{
		List<ProxyPlayer> proxyPlayers = IGameController.IGCInstance.ProxyPlayers;
		for (int i = 0; i < proxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = proxyPlayers[i];
			DragonCharacterController dragon = proxyPlayer.GetDragon();
			if ((bool)dragon)
			{
				SafePositionDragon dragonSafePositionController = dragon.DragonSafePositionController;
				if ((bool)dragonSafePositionController)
				{
					dragonSafePositionController.AddSafeZone(this);
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (other.CompareTag("Player") && other.gameObject == dragon.gameObject)
			{
				Vector3 position = dragon.transform.position;
				position = PhysicsHelper.GetGroundCollision(position, 20f);
				dragon.DragonSafePositionController.RestorePositionDead(position, dragon.transform.rotation);
			}
		}
	}
}
