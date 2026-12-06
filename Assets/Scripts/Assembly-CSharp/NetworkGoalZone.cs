using System.Collections.Generic;
using UnityEngine;

public class NetworkGoalZone : MonoBehaviour
{
	private List<ProxyPlayer> _dragonsGoalReached;

	private void Start()
	{
		_dragonsGoalReached = new List<ProxyPlayer>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.GetComponent<DragonCharacterController>())
		{
			return;
		}
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if (MultiplayerGameController.instance != null)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (!_dragonsGoalReached.Contains(proxyPlayer))
			{
				_dragonsGoalReached.Add(proxyPlayer);
				MultiplayerGameController.instance.PlayerReachesGoalZone(proxyPlayer);
			}
		}
	}
}
