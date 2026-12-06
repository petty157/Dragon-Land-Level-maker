using System.Collections.Generic;
using UnityEngine;

public class UnSafeZone : MonoBehaviour
{
	private bool _dragonIsInside;

	private bool _respawnForward;

	public bool DragonIsInside
	{
		get
		{
			return _dragonIsInside;
		}
	}

	public bool RespawnForward
	{
		get
		{
			return _respawnForward;
		}
	}

	private void Start()
	{
		_respawnForward = base.transform.childCount > 0;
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
					dragonSafePositionController.AddUnsafeZone(this);
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			_dragonIsInside = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			_dragonIsInside = false;
		}
	}
}
