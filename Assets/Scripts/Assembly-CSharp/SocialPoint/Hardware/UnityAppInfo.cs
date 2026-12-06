using System;
using UnityEngine;

namespace SocialPoint.Hardware
{
	public class UnityAppInfo : IAppInfo
	{
		private string _seedId;

		private string _id;

		private string _version;

		private string _shortVersion;

		private string _language;

		private string _country = "ES";

		public string SeedId
		{
			get
			{
				return _seedId;
			}
			set
			{
				_seedId = value;
			}
		}

		public string Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
			}
		}

		public string Version
		{
			get
			{
				if (_version == null)
				{
					return DateTime.UtcNow.ToString("yyMMddHHmm");
				}
				return _version;
			}
			set
			{
				_version = value;
			}
		}

		public string ShortVersion
		{
			get
			{
				return _shortVersion;
			}
			set
			{
				_shortVersion = value;
			}
		}

		public string Language
		{
			get
			{
				if (_language == null)
				{
					switch (Application.systemLanguage)
					{
					case SystemLanguage.Afrikaans:
						_language = "af";
						break;
					case SystemLanguage.Arabic:
						_language = "ar";
						break;
					case SystemLanguage.Basque:
						_language = "eu";
						break;
					case SystemLanguage.Belarusian:
						_language = "be";
						break;
					case SystemLanguage.Bulgarian:
						_language = "bg";
						break;
					case SystemLanguage.Catalan:
						_language = "ca";
						break;
					case SystemLanguage.Chinese:
						_language = "zh";
						break;
					case SystemLanguage.Czech:
						_language = "cs";
						break;
					case SystemLanguage.Danish:
						_language = "da";
						break;
					case SystemLanguage.Dutch:
						_language = "nl";
						break;
					case SystemLanguage.English:
						_language = "en";
						break;
					case SystemLanguage.Estonian:
						_language = "et";
						break;
					case SystemLanguage.Faroese:
						_language = "fo";
						break;
					case SystemLanguage.Finnish:
						_language = "fi";
						break;
					case SystemLanguage.French:
						_language = "fr";
						break;
					case SystemLanguage.German:
						_language = "de";
						break;
					case SystemLanguage.Greek:
						_language = "el";
						break;
					case SystemLanguage.Hebrew:
						_language = "he";
						break;
					case SystemLanguage.Icelandic:
						_language = "is";
						break;
					case SystemLanguage.Indonesian:
						_language = "id";
						break;
					case SystemLanguage.Italian:
						_language = "it";
						break;
					case SystemLanguage.Japanese:
						_language = "ja";
						break;
					case SystemLanguage.Korean:
						_language = "ko";
						break;
					case SystemLanguage.Latvian:
						_language = "lv";
						break;
					case SystemLanguage.Lithuanian:
						_language = "lo";
						break;
					case SystemLanguage.Norwegian:
						_language = "no";
						break;
					case SystemLanguage.Polish:
						_language = "pl";
						break;
					case SystemLanguage.Portuguese:
						_language = "pt";
						break;
					case SystemLanguage.Romanian:
						_language = "ro";
						break;
					case SystemLanguage.Russian:
						_language = "ru";
						break;
					case SystemLanguage.SerboCroatian:
						_language = "sr";
						break;
					case SystemLanguage.Slovak:
						_language = "sk";
						break;
					case SystemLanguage.Slovenian:
						_language = "sl";
						break;
					case SystemLanguage.Spanish:
						_language = "es";
						break;
					case SystemLanguage.Swedish:
						_language = "sv";
						break;
					case SystemLanguage.Thai:
						_language = "th";
						break;
					case SystemLanguage.Turkish:
						_language = "tr";
						break;
					case SystemLanguage.Ukrainian:
						_language = "uk";
						break;
					case SystemLanguage.Vietnamese:
						_language = "vi";
						break;
					case SystemLanguage.Hungarian:
						_language = "hu";
						break;
					default:
						_language = string.Empty;
						break;
					}
				}
				return _language;
			}
			set
			{
				_language = value;
			}
		}

		public string Country
		{
			get
			{
				return _country;
			}
			set
			{
				_country = value;
			}
		}

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
