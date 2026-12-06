using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
	private void Start()
	{
		FaceToScreen(Camera.main.transform);
	}

	private void FaceToScreen(Transform target)
	{
		if (target != null)
		{
			base.transform.LookAt(base.transform.position + target.forward * 2f);
		}
	}

	private void Update()
	{
		FaceToScreen(Camera.main.transform);
	}
}
