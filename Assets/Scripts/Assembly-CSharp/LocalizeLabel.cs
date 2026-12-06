using System;
using System.Text;
using UnityEngine;

public class LocalizeLabel : MonoBehaviour
{
	public string key;

	public string[] parameters;

	[SerializeField]
	private bool _changeLocalization = true;

	public bool _toUp;

	private UILabel _label;

	private string _text = string.Empty;

	public bool ChangeLocalization
	{
		get
		{
			return _changeLocalization;
		}
		set
		{
			if (value)
			{
				RegisterChangeFont();
			}
			else
			{
				UnregisterChangeFont();
			}
			_changeLocalization = value;
		}
	}

	private void Awake()
	{
		RegisterChangeFont();
	}

	private void OnDestroy()
	{
		UnregisterChangeFont();
	}

	private void RegisterChangeFont()
	{
		if (ChangeLocalization && ServiceLocator.IsValid && ServiceLocator.Instance.LocalizationManager != null)
		{
			ServiceLocator.Instance.LocalizationManager.LanguageChangedEvent += ChangeLanguage;
			ChangeLanguage();
		}
	}

	private void UnregisterChangeFont()
	{
		if (ChangeLocalization && ServiceLocator.IsValid && ServiceLocator.Instance.LocalizationManager != null)
		{
			ServiceLocator.Instance.LocalizationManager.LanguageChangedEvent -= ChangeLanguage;
		}
	}

	private void OnEnable()
	{
		FormatLabel();
	}

	private void SetLabel()
	{
		if (_label == null)
		{
			_label = GetComponent<UILabel>();
		}
	}

	public void SetText(string text, bool toUp)
	{
		_toUp = toUp;
		_text = text;
		key = string.Empty;
		FormatLabel();
	}

	public void SetKey(string _key, bool toUp)
	{
		_toUp = toUp;
		key = _key;
		FormatLabel();
	}

	public void SetKey(string _key, bool toUp, string[] _parameters)
	{
		_toUp = toUp;
		key = _key;
		parameters = _parameters;
		FormatLabel();
	}

	public void SetKey(string[] _parameters)
	{
		parameters = _parameters;
		FormatLabel();
	}

	private void ChangeLanguage()
	{
		if (!(this == null))
		{
			SetLabel();
			if (ChangeLocalization && _label != null && ServiceLocator.IsValid && ServiceLocator.Instance.LocalizationManager != null && ServiceLocator.Instance.LocalizationManager.CurrentNormalFontUsed != null)
			{
				_label.bitmapFont = ServiceLocator.Instance.LocalizationManager.CurrentNormalFontUsed;
			}
			FormatLabel();
		}
	}

	private void FormatLabel()
	{
		SetLabel();
		if (_label != null)
		{
			// Preserve prefab-baked text when localization is not ready / returns empty.
			string previous = _label.text;
			string empty = string.Empty;
			string getWordRaw = null;
			if (string.IsNullOrEmpty(key))
			{
				empty = (string.IsNullOrEmpty(_text) ? previous : _text);
			}
			else if (ServiceLocator.IsValid && ServiceLocator.Instance.LocalizationManager != null)
			{
				try
				{
					if (parameters != null && parameters.Length > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendFormat(ServiceLocator.Instance.LocalizationManager.GetWord(key), ServiceLocator.Instance.LocalizationManager.GetWord(parameters));
						empty = stringBuilder.ToString();
						getWordRaw = empty;
					}
					else
					{
						empty = ServiceLocator.Instance.LocalizationManager.GetWord(key);
						getWordRaw = empty;
					}
				}
				catch
				{
					empty = key;
				}
			}
			else
			{
				empty = key;
			}
			if (empty == null)
			{
				empty = string.Empty;
			}
			// Do not wipe authentic prefab mText when GetWord returns "" (fresh Gacha intro).
			if (string.IsNullOrEmpty(empty) && !string.IsNullOrEmpty(previous) && previous != key)
			{
				empty = previous;
			}
			else if (string.IsNullOrEmpty(empty) && !string.IsNullOrEmpty(key))
			{
				empty = key;
			}
			string finalText = (!_toUp) ? empty : empty.ToUpper();
			DL_GachaAuditLog.OnIntroLabel(key, previous, finalText, getWordRaw ?? string.Empty);
			_label.text = finalText;
		}
	}

	public void Clear()
	{
		_text = string.Empty;
		key = string.Empty;
		SetLabel();
		if (_label != null)
		{
			_label.text = string.Empty;
		}
	}
}
