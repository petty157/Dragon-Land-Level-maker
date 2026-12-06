using UnityEngine;

public class CameraLimitsAssign : MonoBehaviour
{
	public void Copy()
	{
		NodeMapCameraEffects component = NodemapScenesController.Instance.dynamicCamera.GetComponent<NodeMapCameraEffects>();
		component.Init();
	}
}
