using UnityEngine;

public class OpenDoor : MonoBehaviour
{
	private Transform _oldPosition;

	private void OnPositionCamera()
	{
		_oldPosition = Camera.main.transform;
		Transform transform = base.transform.Find("PivotCamera");
		GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>().GetInputController()
			.IgnoreInput = true;
		Camera.main.transform.position = transform.position;
		Camera.main.transform.rotation = transform.rotation;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
	}

	private void OnRestoreCamera()
	{
		Camera.main.transform.position = _oldPosition.position;
		Camera.main.transform.rotation = _oldPosition.rotation;
		GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>().GetInputController()
			.IgnoreInput = false;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
		foreach (Transform item in base.transform)
		{
			if (item.name.Contains("mobile"))
			{
				item.gameObject.SetActive(false);
			}
		}
	}
}
