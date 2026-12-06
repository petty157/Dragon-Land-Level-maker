using UnityEngine;

public class HideLowDevices : MonoBehaviour
{
	private void Awake()
	{
		if (ScreenResolution.Instance.IsLowResolution)
		{
			Object.DestroyImmediate(base.gameObject);
		}
	}
}
