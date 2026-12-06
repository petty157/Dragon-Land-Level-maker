using UnityEngine;

public class CameraRailAutomaticTrigger : CameraDragonLandVolume
{
	public float TimeBetweenNodes = 5f;

	public Transform Route;

	public float ElasticityCamera = 0.01f;

	public bool LeftDead = true;

	public bool UpDead;

	public bool DownDead;

	public bool RightDead;

	private CameraRailAutomatic _cOTA;

	private void Start()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (other.CompareTag("Player") && dragon.gameObject == other.gameObject)
		{
			_cOTA = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_ON_RAILS_AUTO) as CameraRailAutomatic;
			OnActivateTrigger(dragon);
		}
	}

	private void OnActivateTrigger(DragonCharacterController dcc)
	{
		IGameController.IGCInstance.RestartController.RotationDefaultCamera = Route.rotation;
		_cOTA.ConfigureParameters(Route, ElasticityCamera, Camera.main.transform, TimeBetweenNodes);
		_cOTA.ConfigureDeadZones(LeftDead, UpDead, RightDead, DownDead);
	}
}
