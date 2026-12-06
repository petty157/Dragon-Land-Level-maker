using System.Collections;
using UnityEngine;

public class UpgradeDragonProgressBar : MonoBehaviour
{
	public UISprite ForeGroundBase;

	public UISprite ForeGroundLevelUp;

	private float _incrementEveryLevel = 1f;

	private float _baseBonus = 1f;

	private float _barAmount;

	private float _bonusToApply;

	private float _valuePercent;

	private float _amountToFill;

	private bool _useBase;

	private int _iterations;

	private FullScreenDragonUpgrade _parentScreen;

	private int _barwidth;

	[HideInInspector]
	public int LevelToShowStats;

	[HideInInspector]
	public bool CleanBar;

	private float _timeToUpdateStatsProgress = 0.2f;

	public void SetValues(int dragonLevel, bool paintBar = true, bool paintLevelBar = true)
	{
		if (_useBase)
		{
			_iterations = (int)(_bonusToApply * (float)(int)((float)dragonLevel / _incrementEveryLevel) / _barAmount);
			_amountToFill = (_baseBonus + _bonusToApply * (float)(int)((float)dragonLevel / _incrementEveryLevel)) % _barAmount / _barAmount;
		}
		else
		{
			_iterations = (int)(_bonusToApply * (float)dragonLevel / _barAmount);
			_amountToFill = Mathf.Round(_bonusToApply * (float)dragonLevel * 100f) / 100f % _barAmount / _barAmount;
		}
		if (paintBar)
		{
			ForeGroundBase.width = returnFillAmount(_amountToFill);
		}
		if (paintLevelBar)
		{
			ForeGroundLevelUp.width = returnFillAmount(_amountToFill);
		}
	}

	public void InitProgressBar(float barAmount, float baseBonus, float bonusToApply, int dragonLevel, float _incrementEvery, bool usePercent, bool useBase)
	{
		_barwidth = ForeGroundBase.width;
		_valuePercent = ((!usePercent) ? 1f : 100f);
		_bonusToApply = bonusToApply * _valuePercent;
		_barAmount = barAmount;
		_baseBonus = baseBonus;
		_incrementEveryLevel = _incrementEvery;
		_useBase = useBase;
		SetValues(dragonLevel);
	}

	private int returnFillAmount(float value)
	{
		return (int)Mathf.Clamp(value * (float)_barwidth, 0f, _barwidth);
	}

	public void IncrementLevelValue(int actualLevel)
	{
		int num = ((!_useBase) ? ((int)(_bonusToApply * (float)actualLevel / _barAmount)) : ((int)(_bonusToApply * (float)(int)((float)actualLevel / _incrementEveryLevel) / _barAmount)));
		if (_iterations - num == 0)
		{
			SetValues(actualLevel, false);
			return;
		}
		ForeGroundLevelUp.width = _barwidth;
		CleanBar = true;
	}

	public IEnumerator UpgradeLevelProgressBar(int actualLevel)
	{
		float t = 0f;
		int initialFill = ForeGroundBase.width;
		int finalFill = ForeGroundLevelUp.width;
		while (t < _timeToUpdateStatsProgress)
		{
			int fill = (int)Mathf.Lerp(initialFill, finalFill, t / _timeToUpdateStatsProgress);
			ForeGroundBase.width = fill;
			t += Time.deltaTime;
			yield return null;
		}
		ForeGroundBase.width = finalFill;
		if (CleanBar)
		{
			SetValues(actualLevel);
			CleanBar = false;
		}
	}
}
