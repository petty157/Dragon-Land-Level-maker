using UnityEngine;

public class CameraStartNetwork : MonoBehaviour
{
	private GameObject _player;

	private void Update()
	{
		if (!_player)
		{
			_player = IGameController.IGCInstance.gameObject;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && other.gameObject == _player && !Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			CameraHelper.ChangeCameraToThirdCamera();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" && other.gameObject == _player && !Camera.main.GetComponent<CameraOrientativeTrigger>().enabled)
		{
			Camera.main.GetComponent<CameraThirdPerson>().changeCameraToOrientativeTrigger();
		}
	}
}
