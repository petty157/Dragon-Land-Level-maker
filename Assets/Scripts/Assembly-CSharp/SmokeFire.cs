using UnityEngine;

public class SmokeFire : MonoBehaviour
{
	private float _timeDesappear = 3f;

	private float _deltaTime;

	private bool _firstEnter = true;

	private void Update()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _timeDesappear && _firstEnter)
		{
			_firstEnter = false;
			GetComponent<ParticleSystem>().Stop();
			Object.Destroy(base.gameObject, 1f);
		}
	}
}
