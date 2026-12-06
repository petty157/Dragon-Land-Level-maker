using UnityEngine;

public class CameraRotateXAxisTrigger : MonoBehaviour
{
	public float TiltDegrees = 33f;

	public float TimeTransition = 2f;

	private CameraForwardElasticity _cFE;

	private void Start()
	{
	}

	private void ActivateTrigger()
	{
		_cFE.RotationXAxis(TimeTransition, TiltDegrees);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			_cFE = CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_FORWARD_ELASTICITY) as CameraForwardElasticity;
			ActivateTrigger();
		}
	}
}
