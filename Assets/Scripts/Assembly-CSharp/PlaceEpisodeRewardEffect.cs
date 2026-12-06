using System;
using UnityEngine;

public class PlaceEpisodeRewardEffect : MonoBehaviour
{
	public Action OnFinishAction;

	private bool _finished;

	private Vector3 _initialPos;

	private Vector3 _initialRotation;

	private Vector3 _initialScale;

	private Transform _dest;

	private float _effectTime;

	private Vector3 _finalRotation;

	private float _time;

	public void Init(Transform dest, float time, int rolls)
	{
		_dest = dest;
		_effectTime = time;
		_finalRotation = dest.rotation.eulerAngles + rolls * Vector3.up * 360f;
	}

	private void Start()
	{
		_initialPos = base.transform.position;
		_initialRotation = base.transform.rotation.eulerAngles;
		_initialScale = base.transform.localScale;
	}

	private void Update()
	{
		if (!_finished)
		{
			_time += Time.deltaTime;
			float t = Mathf.Pow(_time / _effectTime, 0.4f);
			base.transform.position = Vector3.Lerp(_initialPos, _dest.position, t);
			base.transform.rotation = Quaternion.Euler(Vector3.Lerp(_initialRotation, _finalRotation, t));
			base.transform.localScale = Vector3.Lerp(_initialScale, _dest.localScale, t);
			if (_time >= _effectTime)
			{
				OnFinishAction();
				_finished = true;
				UnityEngine.Object.Destroy(this);
			}
		}
	}
}
