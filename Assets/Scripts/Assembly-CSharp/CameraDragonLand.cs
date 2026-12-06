using UnityEngine;

public class CameraDragonLand : MonoBehaviour
{
	protected DragonCharacterController GetDragon()
	{
		if (GetProxyDragon() == null)
		{
			return null;
		}
		return GetProxyDragon().GetDragon();
	}

	protected ProxyPlayer GetProxyDragon()
	{
		if (IGameController.IGCInstance != null)
		{
			return IGameController.IGCInstance.PlayerControllerProxyRef;
		}
		return null;
	}

	public virtual void RestoreParameters()
	{
	}

	public virtual void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
	}
}
