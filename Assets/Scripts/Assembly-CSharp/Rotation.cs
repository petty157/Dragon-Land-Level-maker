using UnityEngine;

public class Rotation : MonoBehaviour
{
	public float rotation = 360f;

	private void Update()
	{
		base.transform.Rotate(Vector3.forward * (0f - rotation) * Time.deltaTime);
	}
}
