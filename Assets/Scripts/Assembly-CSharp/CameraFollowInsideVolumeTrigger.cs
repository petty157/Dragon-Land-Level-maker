using UnityEngine;

public class CameraFollowInsideVolumeTrigger : CameraDragonLandVolume
{
	public bool LockY = true;

	public bool FollowX = true;

	public float OffsetHeight;

	private bool _isFirst = true;

	private bool _dragonIsInside;

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			_dragonIsInside = false;
		}
	}

	public bool IsInside()
	{
		return _dragonIsInside;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			_dragonIsInside = true;
			CameraFollowInsideVolume cameraFollowInsideVolume = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_HIDDEN_SPACES_RESTRICTED_FORWARD) as CameraFollowInsideVolume;
			if ((bool)cameraFollowInsideVolume && _isFirst)
			{
				cameraFollowInsideVolume.SetVolume(this);
				_isFirst = false;
			}
		}
	}
}
