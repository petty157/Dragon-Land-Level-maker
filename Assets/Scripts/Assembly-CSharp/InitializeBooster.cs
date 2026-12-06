using UnityEngine;

public class InitializeBooster : MonoBehaviour
{
	public enum BoosterUse
	{
		INGAME = 0,
		GUI = 1
	}

	public GameObject RendererObject;

	public GameObject InGameCode;

	public GameObject Particles;

	public void SetUse(BoosterUse use, PowerUpItem item = null)
	{
		switch (use)
		{
		case BoosterUse.INGAME:
			InGameCode.SetRecursiveActive(true);
			Particles.SetRecursiveActive(true);
			break;
		case BoosterUse.GUI:
			InGameCode.SetRecursiveActive(false);
			Particles.SetRecursiveActive(false);
			break;
		}
	}
}
