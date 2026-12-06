using UnityEngine;

public class CameraOrientativeThirdPerson : CameraDragonLandVolume
{
	public float zoom;

	public float speed;

	public float speedX = 8f;

	public Vector3 offsetCamera = Vector3.zero;

	public float TimeZoom = 2f;

	public float Elasticity = 0.1f;

	public float ElasticityTransition = 0.1f;

	private CameraOrientativeTrigger _cOT;

	private CameraRail _cR;

	private CameraRailAutomatic _cRA;

	public GameObject Pivot;

	public Vector3 PivotOffset = Vector3.zero;

	private void Start()
	{
		_cOT = Camera.main.GetComponent<CameraOrientativeTrigger>();
		_cR = Camera.main.GetComponent<CameraRail>();
		_cRA = Camera.main.GetComponent<CameraRailAutomatic>();
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.Is2DLevel)
		{
			GameObject gameObject = new GameObject("dummyOrientation");
			Vector3 zero = Vector3.zero;
			zero.x = 1f;
			gameObject.transform.rotation = Quaternion.Euler(zero);
			gameObject.transform.SetParent(base.transform);
		}
	}

	public void OnActivateTrigger()
	{
		IRestartController restartController = IGameController.IGCInstance.RestartController;
		if (restartController != null)
		{
			if (base.transform.childCount > 0)
			{
				restartController.RotationDefaultCamera = base.transform.rotation;
			}
			else
			{
				restartController.RotationDefaultCamera = base.transform.parent.rotation;
			}
		}
		if (_cOT != null && CameraController.Instance != null)
		{
			_cOT = CameraController.Instance.GetCamera(CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED) as CameraOrientativeTrigger;
		}
		if (_cOT != null)
		{
			_cOT.ConfigureParameters(zoom, Elasticity, ElasticityTransition, offsetCamera, speed, speedX, base.transform, TimeZoom, Pivot, PivotOffset, this);
		}
	}

	public void PlayerEntersTrigger()
	{
		if ((bool)Camera.main.GetComponent<CameraController>() && Camera.main.GetComponent<CameraController>().enabled)
		{
			_cOT = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED) as CameraOrientativeTrigger;
		}
		else
		{
			if ((bool)_cRA)
			{
				_cRA.enabled = false;
			}
			if ((bool)_cR)
			{
				_cR.enabled = false;
			}
			if ((bool)_cOT)
			{
				_cOT.enabled = false;
			}
			if ((bool)_cOT && !_cOT.enabled)
			{
				_cOT.enabled = true;
			}
		}
		OnActivateTrigger();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController dragon = GetDragon();
			if (dragon != null && dragon.gameObject == other.gameObject)
			{
				PlayerEntersTrigger();
			}
		}
	}
}
