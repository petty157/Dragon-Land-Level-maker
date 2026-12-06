using UnityEngine;

public class RotateSinCos : MonoBehaviour
{
	public float SinK = 1f;

	public float CosK = 1f;

	private void Start()
	{
		if (ScreenResolution.Instance.IsLowResolution)
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		base.transform.rotation = Quaternion.Euler(new Vector3(360f * Mathf.Sin(Time.time * SinK), 360f * Mathf.Cos(Time.time * CosK), 0f));
	}
}
