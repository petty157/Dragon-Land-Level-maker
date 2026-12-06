using UnityEngine;

public class CameraRailTrigger : MonoBehaviour
{
	public bool ApplyHeight = true;

	public Transform dummy;

	public Transform Route;

	public float timeTransition = 1f;

	public float ElasticityCamera = 0.01f;

	private CameraRail _cOT;

	private CameraOrientativeTrigger _cOTRig;

	private float _offset = 10f;

	private void Start()
	{
		_cOT = Camera.main.GetComponent<CameraRail>();
		_cOTRig = Camera.main.GetComponent<CameraOrientativeTrigger>();
		_offset = Vector3.Distance(dummy.GetChild(0).position, dummy.position);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") || !(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject == other.gameObject))
		{
			return;
		}
		if ((bool)Camera.main.GetComponent<CameraController>())
		{
			_cOT = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_ON_RAILS) as CameraRail;
		}
		else
		{
			if ((bool)_cOTRig)
			{
				_cOTRig.enabled = false;
			}
			if ((bool)_cOT)
			{
				_cOT.enabled = false;
			}
			if (!_cOT.enabled)
			{
				_cOT.enabled = true;
			}
		}
		OnActivateTrigger();
	}

	private void OnActivateTrigger()
	{
		_cOT.ConfigureParameters(Route, timeTransition, ElasticityCamera, ApplyHeight, dummy, _offset);
	}
}
