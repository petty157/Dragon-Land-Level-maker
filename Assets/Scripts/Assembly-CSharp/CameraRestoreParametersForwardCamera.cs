using UnityEngine;

public class CameraRestoreParametersForwardCamera : MonoBehaviour
{
	public CameraFollowOnVolume UseThisCamera;

	private CameraForwardElasticity _cFE;

	private Vector3 _pointRestore = Vector3.zero;

	private Vector3 _pointVolume = Vector3.zero;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnActivateTrigger();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			_cFE = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity;
			_cFE.ResetCurrentElasticity();
		}
	}

	private void OnActivateTrigger()
	{
		_cFE = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity;
		_pointVolume = PhysicsHelper.DectectVolumeCamera(base.transform.position, (UseThisCamera.transform.position - base.transform.position).normalized);
		_pointRestore = PhysicsHelper.DectectVolumeRestoreCamera(UseThisCamera.transform.position, (base.transform.position - UseThisCamera.transform.position).normalized);
		_pointRestore.y = _pointVolume.y;
		float num = Vector3.Distance(_pointRestore, _pointVolume);
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 pointRestore = _pointRestore;
		pointRestore.y = dragon.transform.position.y;
		Vector3 vector = dragon.transform.position - pointRestore;
		Vector3 vector2 = Vector3.Project(vector, UseThisCamera.transform.forward);
		float num2 = Vector3.Distance(dragon.transform.position, Camera.main.transform.position);
		float a = Vector3.Distance(dragon.transform.position, vector2 + pointRestore);
		float zoom = num + Mathf.Min(a, vector2.magnitude) - num2 + UseThisCamera.CameraDistance * 0.9f;
		_cFE.RestoreCamera(UseThisCamera.TimeZoom, UseThisCamera.TiltDegrees, zoom, UseThisCamera.transform);
	}
}
