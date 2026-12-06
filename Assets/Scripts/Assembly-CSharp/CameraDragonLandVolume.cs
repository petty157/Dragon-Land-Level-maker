using UnityEngine;

public class CameraDragonLandVolume : MonoBehaviour
{
	public virtual void RestoreParameters()
	{
	}

	protected DragonCharacterController GetDragon()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}
}
