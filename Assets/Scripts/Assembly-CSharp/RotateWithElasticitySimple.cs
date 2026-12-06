using UnityEngine;

public class RotateWithElasticitySimple : MonoBehaviour
{
	public Vector3 direction;

	private void Update()
	{
		base.transform.Rotate(direction * Time.deltaTime);
	}
}
