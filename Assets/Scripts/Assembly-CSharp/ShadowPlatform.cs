using UnityEngine;

public class ShadowPlatform : MonoBehaviour
{
	public GameObject platform;

	private void LateUpdate()
	{
		float y = base.transform.position.y;
		Vector3 position = platform.transform.position;
		position.y = y;
		base.transform.position = position;
	}
}
