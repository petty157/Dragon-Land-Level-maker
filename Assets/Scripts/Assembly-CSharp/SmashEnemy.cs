using UnityEngine;

public class SmashEnemy : MonoBehaviour
{
	private bool _smashingDown;

	private bool _smashingUp;

	private float _timeCounter;

	private float _smashTime;

	private float _startScale;

	private float _destScale;

	private void Update()
	{
		if (_smashingDown)
		{
			_timeCounter += Time.deltaTime;
			float y = Mathf.Lerp(_startScale, _destScale, _timeCounter / _smashTime);
			Vector3 localScale = base.transform.localScale;
			localScale.y = y;
			base.transform.localScale = localScale;
			if (_timeCounter >= _smashTime)
			{
				_smashingDown = false;
				_timeCounter = 0f;
			}
		}
		else if (_smashingUp)
		{
			_timeCounter += Time.deltaTime;
			float y2 = Mathf.Lerp(_destScale, _startScale, _timeCounter / _smashTime);
			Vector3 localScale2 = base.transform.localScale;
			localScale2.y = y2;
			base.transform.localScale = localScale2;
			if (_timeCounter >= _smashTime)
			{
				_smashingUp = false;
				_timeCounter = 0f;
			}
		}
		else
		{
			Object.Destroy(this);
		}
	}

	public void Smash(float seconds)
	{
		_smashTime = seconds / 2f;
		_startScale = base.transform.localScale.y;
		_destScale = _startScale * 0.3f;
		_smashingDown = true;
		_smashingUp = true;
	}
}
