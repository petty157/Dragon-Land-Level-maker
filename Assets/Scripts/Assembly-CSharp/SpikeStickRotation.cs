using UnityEngine;

public class SpikeStickRotation : MonoBehaviour
{
	[HideInInspector]
	public float TimeRotation = 3f;

	[HideInInspector]
	public float _signRotation = 1f;

	private void Update()
	{
		base.transform.Rotate(_signRotation * Vector3.right * 360f / TimeRotation * Time.deltaTime);
	}
}
