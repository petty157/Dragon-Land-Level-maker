using UnityEngine;

public class CameraFollowOnVolume : CameraDragonLandVolume
{
	public float TiltDegrees = 33f;

	public float CameraDistance = 10f;

	public bool LockZ;

	public bool LockX;

	public bool LockY;

	public float TimeZoom = 2f;

	public float Elasticity = 0.1f;

	public float ElasticityHeight = 0.05f;

	public float HeightOffset = -1f;

	private Vector3 _pointOnVolume = Vector3.zero;

	private CameraForwardElasticity _cFE;

	private bool _dragonIsInside;

	private Vector3 _previousForwardPoint = Vector3.zero;

	private float _distanceToCamera;

	private void Start()
	{
	}

	public void SetDistance(float distance)
	{
		_distanceToCamera = distance;
	}

	public float GetDistance()
	{
		return _distanceToCamera;
	}

	public Vector3 GetPreviousForwardPoint()
	{
		return _previousForwardPoint;
	}

	public void OnActivateTrigger()
	{
		_cFE.ConfigureParameters(CameraDistance, Elasticity, TiltDegrees, TimeZoom, base.transform, LockZ, HeightOffset, ElasticityHeight, LockX, LockY);
	}

	public bool GetDragonIsInside()
	{
		return _dragonIsInside;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			_dragonIsInside = true;
			_cFE = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity;
			OnActivateTrigger();
			_pointOnVolume = PhysicsHelper.DectectVolumeCamera(Camera.main.transform.position, Camera.main.transform.forward);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject)
		{
			_cFE.SetDistanceInHeightCameraDragon();
			_dragonIsInside = false;
			_previousForwardPoint = _cFE.GetPointForwardToPlayer();
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawSphere(_pointOnVolume, 0.25f);
	}
}
