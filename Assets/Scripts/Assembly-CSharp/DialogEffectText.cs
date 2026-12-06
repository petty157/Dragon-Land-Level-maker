using System;
using UnityEngine;

public class DialogEffectText : MonoBehaviour
{
	private const float kTimeText = 0.0075f;

	public UISprite PeackTop;

	public UISprite PeackBottom;

	public UILabel Text;

	public UILabel TextSize;

	public Action EndCallback;

	private string _allText = string.Empty;

	private string _currentText = string.Empty;

	private int _maxChars;

	private bool _started;

	private float _deltaTime;

	private bool _end;

	private bool _isHD = true;

	public void EnableTopPeack()
	{
		DisableAllPeack();
		if ((bool)PeackTop)
		{
			PeackTop.alpha = 1f;
		}
	}

	public void DisableAllPeack()
	{
		if ((bool)PeackTop)
		{
			PeackTop.alpha = 0f;
		}
		if ((bool)PeackBottom)
		{
			PeackBottom.alpha = 0f;
		}
	}

	public void EnableBottomPeack()
	{
		DisableAllPeack();
		if ((bool)PeackBottom)
		{
			PeackBottom.alpha = 1f;
		}
	}

	public void InitEffectText(string text)
	{
		_isHD = RenderData.FixedStepMult == 1f;
		_end = false;
		_allText = text;
		_started = true;
		_maxChars = 0;
		Text.Clear();
		if ((bool)TextSize)
		{
			TextSize.SetText(text);
			TextSize.alpha = 0f;
		}
	}

	public void InitEffectKeyText(string text)
	{
		_started = true;
		_end = false;
		_maxChars = 0;
		Text.Clear();
		if ((bool)TextSize)
		{
			TextSize.SetKey(text);
			TextSize.alpha = 0f;
		}
		_allText = TextSize.text;
	}

	private void Update()
	{
		if (_end)
		{
			return;
		}
		if (_started && _maxChars != _allText.Length)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime >= 0.0075f)
			{
				_deltaTime = 0f;
				if (_isHD)
				{
					_maxChars++;
				}
				else
				{
					_maxChars += 2;
				}
				_maxChars = Mathf.Min(_maxChars, _allText.Length);
			}
			_currentText = string.Empty;
			for (int i = 0; i < _allText.Length; i++)
			{
				if (i < _maxChars)
				{
					_currentText += _allText[i];
				}
				else if (_allText[i] == '\n')
				{
					_currentText += "\n";
				}
				else
				{
					_currentText += " ";
				}
			}
			Text.SetText(_currentText);
		}
		else if (_started && _maxChars == _allText.Length)
		{
			if (_maxChars == _allText.Length)
			{
				_started = false;
			}
			Text.SetText(_allText);
			_end = true;
			if (EndCallback != null)
			{
				EndCallback();
				EndCallback = null;
			}
		}
	}
}
