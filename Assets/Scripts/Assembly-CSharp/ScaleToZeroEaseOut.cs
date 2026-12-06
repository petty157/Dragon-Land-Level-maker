using UnityEngine;

public class ScaleToZeroEaseOut : MonoBehaviour
{
	[HideInInspector]
	public bool destroyParent;

	public float Duration = 2f;

	private float _timeCounter;

	private Vector3 DefaultScale;

	private void Start()
	{
		DefaultScale = base.transform.localScale;
	}

	private void Update()
	{
		_timeCounter += Time.deltaTime;
		float f = _timeCounter / Duration;
		base.transform.localScale = Vector3.Lerp(DefaultScale, Vector3.zero, Mathf.Sqrt(f));
		if (destroyParent && _timeCounter >= Duration)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
