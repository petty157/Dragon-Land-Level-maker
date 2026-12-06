using UnityEngine;

public class CircleExplosion : MonoBehaviour
{
	[HideInInspector]
	public float timeExplosion = 3f;

	[HideInInspector]
	public float ScaleF = 14f;

	private Vector3 _defaultScale;

	private float _deltaTime;

	private void Start()
	{
		Object.Destroy(base.gameObject, timeExplosion);
		base.transform.localScale = Vector3.one;
		base.transform.localPosition = Vector3.zero + Vector3.up * 0.2f;
		_defaultScale = base.transform.localScale;
		_defaultScale.z = 0.1f;
	}

	private void Update()
	{
		_deltaTime += Time.deltaTime;
		Vector3 localScale = Vector3.Lerp(_defaultScale, _defaultScale * ScaleF * 2f, _deltaTime / timeExplosion);
		localScale.z = 0.1f;
		base.transform.localScale = localScale;
	}
}
