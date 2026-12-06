using UnityEngine;

public class StaticCameraVolume : MonoBehaviour
{
	private StaticCamera _sC;

	private void OnActivateTrigger()
	{
		_sC.ConfigureParameters(base.transform.GetChild(0));
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			_sC = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_HIDDEN_SPACES) as StaticCamera;
			OnActivateTrigger();
		}
	}
}
