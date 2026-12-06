using UnityEngine;

public class BehindCamera : MonoBehaviour
{
	public Camera TheCamera;

	public GameObject Pivot;

	public float BehindUnits = 1f;

	private void Start()
	{
		base.transform.position = Pivot.transform.position + (Pivot.transform.position - TheCamera.transform.position).normalized * BehindUnits;
	}

	private void Update()
	{
		base.transform.position = Pivot.transform.position + (Pivot.transform.position - TheCamera.transform.position).normalized * BehindUnits;
	}
}
