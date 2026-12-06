using UnityEngine;

/// <summary>
/// Lives on StartScene ServiceLocator — starts auto-login helper at runtime (Unity 5.3 safe).
/// </summary>
public class DL_RuntimeInstaller : MonoBehaviour
{
	void Start()
	{
		if (FindObjectOfType<DL_AutoPlayBootstrap>() == null)
			gameObject.AddComponent<DL_AutoPlayBootstrap>();
	}
}
