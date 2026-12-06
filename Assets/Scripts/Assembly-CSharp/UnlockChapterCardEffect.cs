using System;
using UnityEngine;

public class UnlockChapterCardEffect : MonoBehaviour
{
	public Action OnCardInFinished;

	public Action OnCardOutFinished;

	private int Rolls;

	private Transform OutDest;

	private Vector3 _initialPosition;

	private float EffectTime;

	private float _time;

	private bool _cardInEffect;

	private bool _cardOutEffect;

	public void InitCardIn(float time, int rolls)
	{
		EffectTime = time;
		Rolls = rolls;
		_time = 0f;
		_cardInEffect = true;
	}

	public void InitCardOut(float time, Transform outDest)
	{
		EffectTime = time;
		OutDest = outDest;
		_initialPosition = base.transform.position;
		_time = 0f;
		_cardOutEffect = true;
	}

	private void Update()
	{
		_time += Time.deltaTime;
		if (_cardInEffect)
		{
			float t = Mathf.Pow(_time / EffectTime, 0.4f);
			base.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
			base.transform.rotation = Quaternion.Euler(Vector3.Lerp(Vector3.zero, Rolls * Vector3.forward * 360f, t));
			if (_time >= EffectTime)
			{
				_cardInEffect = false;
				if (OnCardInFinished != null)
				{
					OnCardInFinished();
				}
			}
		}
		if (!_cardOutEffect)
		{
			return;
		}
		float t2 = Mathf.Pow(_time / EffectTime, 0.5f);
		base.transform.position = Vector3.Lerp(_initialPosition, OutDest.position, t2);
		base.transform.localScale = Vector3.Lerp(Vector3.one, OutDest.localScale, t2);
		if (_time >= EffectTime)
		{
			_cardOutEffect = false;
			if (OnCardOutFinished != null)
			{
				OnCardOutFinished();
			}
		}
	}
}
