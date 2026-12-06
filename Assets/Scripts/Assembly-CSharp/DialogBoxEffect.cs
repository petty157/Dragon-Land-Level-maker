using UnityEngine;

public class DialogBoxEffect : MonoBehaviour
{
	private const float kTimeEffect = 0.125f;

	private const float kOffsetEffect = 10f;

	private bool _reverse;

	private bool _startEffect;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private UIWidget _widget;

	private float _deltaTime;

	private void Start()
	{
		if ((bool)_widget)
		{
			Init();
		}
	}

	public void StartEffect(bool isReverse)
	{
		_reverse = isReverse;
		base.transform.localPosition = ((!isReverse) ? _startPosition : _endPosition);
		_startEffect = true;
		_deltaTime = 0f;
	}

	private void Init()
	{
		_widget = GetComponent<UIWidget>();
		_widget.alpha = 0f;
	}

	public void InitPosition()
	{
		_startPosition = base.transform.localPosition - Vector3.up * 10f;
		_endPosition = base.transform.localPosition;
		if (!_widget)
		{
			Init();
		}
		_widget.alpha = 0f;
	}

	private void Update()
	{
		if (_startEffect)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime > 0.125f)
			{
				EndEffect();
			}
			else
			{
				UpdateEffect();
			}
		}
	}

	private void UpdateEffect()
	{
		float t = ((!_reverse) ? (_deltaTime / 0.125f) : (1f - _deltaTime / 0.125f));
		_widget.alpha = Mathf.Lerp(0f, 1f, t);
		base.transform.localPosition = Vector3.Lerp(_startPosition, _endPosition, t);
	}

	private void EndEffect()
	{
		_deltaTime = 0f;
		_startEffect = false;
		base.transform.localPosition = ((!_reverse) ? _endPosition : _startPosition);
		_widget.alpha = ((!_reverse) ? 1f : 0f);
	}
}
