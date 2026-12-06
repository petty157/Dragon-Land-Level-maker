using UnityEngine;

public class CameraBlockedDepthTrigger : CameraDragonLandVolume
{
	public float TiltDegrees = 33f;

	public float CameraDistance = 10f;

	public bool LockY;

	public float TimeZoom = 2f;

	public float Elasticity = 0.1f;

	public float HeightOffset;

	public float ElasticityHeight = 0.05f;

	private CameraRailBasic _cFE;

	private bool _dragonIsInside;

	public void OnActivateTrigger()
	{
		_cFE.ConfigureParameters(CameraDistance, Elasticity, TiltDegrees, TimeZoom, base.transform, LockY, ElasticityHeight);
	}

	public bool GetDragonIsInside()
	{
		return _dragonIsInside;
	}

	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (other.CompareTag("Player") && dragon.gameObject == other.gameObject)
		{
			_dragonIsInside = true;
			_cFE = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_ON_RAILS_BASIC) as CameraRailBasic;
			OnActivateTrigger();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			_dragonIsInside = false;
		}
	}
}
