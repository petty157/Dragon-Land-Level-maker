using System.Collections.Generic;
using SocialPoint.Base;
using SocialPoint.Hardware;
using SocialPoint.Locale;
using SocialPoint.Network;
using UnityEngine;

public class DLLocalizationManager : LocalizationManager
{
	public delegate void LanguageFinishedChanging();

	public delegate void LanguageChanged();

	private const string LongEnglishIdentifier = "tid_language_english";

	private const string LongSpanishIdentifier = "tid_language_spanish";

	private const string LongGermanIdentifier = "tid_language_german";

	private const string LongFrenchIdentifier = "tid_language_french";

	private const string LongTurkishIdentifier = "tid_language_turkish";

	private const string LongItalianIdentifier = "tid_language_italian";

	private const string LongPortugueseIdentifier = "tid_language_portuguese";

	private const string LongRussianIdentifier = "tid_language_russian";

	private const string LongJapaneseIdentifier = "tid_language_japanese";

	private const string LongKoreanIdentifier = "tid_language_korean";

	private const string LongChineseIdentifier = "tid_language_chinese";

	private const string LongTradicionalChineseIdentifier = "tid_language_tradicional_chinese";

	private const string LanguageKey = "LANGUAGE";

	private string CurrentLanguageTID = "tid_language_english";

	public Dictionary<string, string> SupportedLanguagesList = new Dictionary<string, string>();

	public static string ISO2LettersLanguage
	{
		get
		{
			switch (Application.systemLanguage)
			{
			case SystemLanguage.Spanish:
				return "ES";
			case SystemLanguage.English:
				return "EN";
			case SystemLanguage.Catalan:
				return "CA";
			case SystemLanguage.French:
				return "FR";
			case SystemLanguage.German:
				return "DE";
			case SystemLanguage.Japanese:
				return "JA";
			case SystemLanguage.Chinese:
				return "ZH";
			default:
				return Application.systemLanguage.ToString().Substring(0, 2);
			}
		}
	}

	public UIFont CurrentNormalFontUsed { get; private set; }

	public event LanguageFinishedChanging LanguageFinishedChangingEvent;

	public event LanguageChanged LanguageChangedEvent;

	public DLLocalizationManager(IHttpClient httpClient, IAppInfo appInfo)
		: base(httpClient, appInfo, null, CsvMode.NoCsv)
	{
		Loaded += FinishDownloadingCurrentLanguage;
		SupportedLanguages = new string[13]
		{
			"en", "es", "de", "fr", "tr", "it", "pt", "br", "ja", "ko",
			"zh", "ru", "zh_Hant"
		};
		Localization.Debug = false;
	}

	public void SetSupportedLanguagesNameList()
	{
		string[] supportedLanguages = SupportedLanguages;
		foreach (string text in supportedLanguages)
		{
			string languageNameToShow = GetLanguageNameToShow(text);
			if (!SupportedLanguagesList.ContainsKey(languageNameToShow))
			{
				SupportedLanguagesList.Add(languageNameToShow, text);
			}
		}
	}

	public void SetLanguageNameTID(string language)
	{
		CurrentLanguageTID = GetLanguageNameToShow(language);
	}

	public void ChangeLanguage(string language)
	{
		SetLanguageNameTID(language);
		PlayerPrefs.SetString("LANGUAGE", language);
		PlayerPrefs.Save();
		CurrentLanguage = language;
	}

	public void FinishDownloadingCurrentLanguage()
	{
		SetLanguageFont(CurrentLanguage);
		if (this.LanguageChangedEvent != null)
		{
			this.LanguageChangedEvent();
		}
		if (this.LanguageFinishedChangingEvent != null)
		{
			this.LanguageFinishedChangingEvent();
		}
	}

	public string[] GetWord(string[] keys)
	{
		string[] array = new string[keys.Length];
		for (int i = 0; i < keys.Length; i++)
		{
			array[i] = GetWord(keys[i], keys[i]);
		}
		return array;
	}

	public UIFont GetLanguageFont(string lang)
	{
		switch (lang)
		{
		case "tw":
			return Resources.Load("Chinese/TradicionalChinese", typeof(UIFont)) as UIFont;
		case "zh":
			return Resources.Load("Chinese/Chinese", typeof(UIFont)) as UIFont;
		case "ja":
			return Resources.Load("Japanese/Japanese", typeof(UIFont)) as UIFont;
		case "ko":
			return Resources.Load("Korean/Korean", typeof(UIFont)) as UIFont;
		default:
			return Resources.Load("Latin/Latin", typeof(UIFont)) as UIFont;
		}
	}

	public UIFont GetLanguageNameFont(string lang)
	{
		switch (lang)
		{
		case "zh_Hant":
			return Resources.Load("TradicionalChineseName", typeof(UIFont)) as UIFont;
		case "zh":
			return Resources.Load("ChineseName", typeof(UIFont)) as UIFont;
		case "ja":
			return Resources.Load("JapaneseName", typeof(UIFont)) as UIFont;
		case "ko":
			return Resources.Load("KoreanName", typeof(UIFont)) as UIFont;
		default:
			return Resources.Load("LatinNames", typeof(UIFont)) as UIFont;
		}
	}

	private void SetLanguageFont(string lang)
	{
		CurrentNormalFontUsed = GetLanguageFont(lang);
	}

	public string GetLanguageNameToShow(string lang)
	{
		switch (lang)
		{
		case "tw":
		case "zh_Hant":
			return "tid_language_tradicional_chinese";
		case "zh":
			return "tid_language_chinese";
		case "en":
			return "tid_language_english";
		case "fr":
			return "tid_language_french";
		case "tr":
			return "tid_language_turkish";
		case "it":
			return "tid_language_italian";
		case "ja":
			return "tid_language_japanese";
		case "ko":
			return "tid_language_korean";
		case "ru":
			return "tid_language_russian";
		case "es":
			return "tid_language_spanish";
		case "de":
			return "tid_language_german";
		case "pt":
		case "br":
			return "tid_language_portuguese";
		default:
			return "tid_language_english";
		}
	}

	public string GetWord(Error err, string defaultString = null)
	{
		string text = Localization.Get((string)(object)err, defaultString);
		if (string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrEmpty((string)(object)err) || !((string)(object)err).StartsWith("tid_"))
			{
				return (string)(object)err;
			}
			return string.Empty;
		}
		return text;
	}

	public string GetWord(string key, string defaultString = null)
	{
		string text = Localization.Get(key, defaultString);
		return (!string.IsNullOrEmpty(text)) ? text : string.Empty;
	}

	public string GetCurrentLanguageLocalized()
	{
		return CurrentLanguageTID;
	}

	public void InitializeCurrentLanguage()
	{
		if (PlayerPrefs.HasKey("LANGUAGE"))
		{
			string currentSupportedLang = PlayerPrefs.GetString("LANGUAGE");
			SetCurrentSupportedLang(currentSupportedLang);
		}
		SetLanguageNameTID(CurrentLanguage);
	}
}
