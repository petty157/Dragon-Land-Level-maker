using UnityEngine;

public class CrystalEffectGoDown : MonoBehaviour
{
	public float Duration = 1f;

	private float _initialYPos;

	private float _time;

	private void Start()
	{
		_initialYPos = base.transform.localPosition.y;
	}

	private void Update()
	{
		_time += Time.deltaTime;
		float y = Mathf.Lerp(_initialYPos, 0f, Mathf.Pow(_time / Duration, 3f));
		Vector3 localPosition = base.transform.localPosition;
		localPosition.y = y;
		base.transform.localPosition = localPosition;
		if (_time >= Duration)
		{
			Object.Destroy(this);
		}
	}
}
