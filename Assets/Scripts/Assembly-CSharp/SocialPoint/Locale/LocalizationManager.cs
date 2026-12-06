using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Hardware;
using SocialPoint.IO;
using SocialPoint.Network;

namespace SocialPoint.Locale
{
	public class LocalizationManager : IDisposable, ILocalizationManager
	{
		public class LocationData
		{
			public const string DevEnvironmentId = "dev";

			public const string ProdEnvironmentId = "prod";

			public const string DefaultProjectId = "dc";

			public const string DefaultPlatform = "ios";

			public const string DefaultEnvironmentId = "prod";

			public const string DefaultSecretKey = "";

			private const string UrlFormat = "http://127.0.0.1:8080/deploy/<PROJ>/<PLAT>/<ENV>/<PROJ>_<PLAT>_<LANG>_<ENV>_<KEY>.json";

			private const string ProjectIdPlaceholder = "<PROJ>";

			private const string PlatformPlaceholder = "<PLAT>";

			private const string EnvionmentIdPlaceholder = "<ENV>";

			private const string SecretKeyPlaceholder = "<KEY>";

			private const string LanguagePlaceholder = "<LANG>";

			public string ProjectId = "dc";

			public string EnvironmentId = "prod";

			public string SecretKey = "";

			public string Platform = "ios";

			public string Format(string pattern, string lang)
			{
				pattern = pattern.Replace("<PROJ>", ProjectId);
				pattern = pattern.Replace("<PLAT>", Platform);
				pattern = pattern.Replace("<ENV>", EnvironmentId);
				pattern = pattern.Replace("<KEY>", SecretKey);
				pattern = pattern.Replace("<LANG>", lang);
				return pattern;
			}

			public string GetUrl(string lang)
			{
				return Format("http://127.0.0.1:8080/deploy/<PROJ>/<PLAT>/<ENV>/<PROJ>_<PLAT>_<LANG>_<ENV>_<KEY>.json", lang);
			}
		}

		public enum CsvMode
		{
			WriteCsv = 0,
			WriteCsvWithAllSupportedLanguages = 1,
			NoCsv = 2
		}

		public delegate void CsvLoadedDelegate(byte[] bytes);

		private const string JsonExtension = ".json";

		private const string EtagHeader = "Etag";

		private const string IfNoneMatchHeader = "If-None-Match";

		private const string FilePrefixFormat = "<PROJ>_localization_<PLAT>_<ENV>_<LANG>_";

		private const string CsvSeparator = ",";

		public const string SimplifiedChineseServerIdentifier = "zh";

		public const string TraditionalChineseServerIdentifier = "tw";

		public const string EnglishUSIdentifier = "en-US";

		public const string SpanishESIdentifier = "es-ES";

		public const string PortugueseBRIdentifier = "pt-BR";

		public const string PortuguesePTIdentifier = "pt-PT";

		public const string FrenchFRIdentifier = "fr-FR";

		public const string TurkishTRIdentifier = "tr-TR";

		public const string ItalianITIdentifier = "it-IT";

		public const string JapaneseJPIdentifier = "ja-JP";

		public const string KoreanKRIdentifier = "ko-KR";

		public const string RussianRUIdentifier = "ru-RU";

		public const string GermanDEIdentifier = "de-DE";

		public const string ChineseCNIdentifier = "zh-CN";

		public const float DefaultTimeout = 20f;

		public const string DefaultBundleDir = "localization";

		private string _cachePath;

		private string _bundlePath;

		private IHttpClient _httpClient;

		private IAppInfo _appInfo;

		private bool _running;

		private IHttpConnection _httpConn;

		private bool _writeCsv = true;

		private bool _loadAllSupportedLanguagesCsv = true;

		public float Timeout = 20f;

		public string BundleDir = "localization";

		private string _fallbackLanguage;

		public static readonly string[] DefaultSupportedLanguages = new string[16]
		{
			"en", "es", "de", "fr", "tr", "it", "pt", "br", "ja", "ko",
			"zh", "zh_Hant", "ru", "ca", "gl", "eu"
		};

		private string[] _supportedLanguages = DefaultSupportedLanguages;

		private CsvLoadedDelegate CsvLoaded;

		private LocationData _location;

		private Localization _localization;

		private string _currentLanguage;

		private string _selectedLanguage;

		private IAppEvents _appEvents;

		public string FallbackLanguage
		{
			get
			{
				if (string.IsNullOrEmpty(_fallbackLanguage) && Location.EnvironmentId == "prod")
				{
					return "en";
				}
				return _fallbackLanguage;
			}
			set
			{
				_fallbackLanguage = value;
			}
		}

		public string[] SupportedLanguages
		{
			get
			{
				return _supportedLanguages;
			}
			set
			{
				_supportedLanguages = value;
			}
		}

		public CultureInfo CurrentCultureInfo { get; private set; }

		public CultureInfo SelectedCultureInfo { get; private set; }

		public LocationData Location
		{
			get
			{
				if (_location == null)
				{
					_location = new LocationData();
				}
				return _location;
			}
		}

		public Localization Localization
		{
			get
			{
				if (_localization == null)
				{
					_localization = Localization.Default;
				}
				return _localization;
			}
			set
			{
				if (_localization != value)
				{
					_localization = value;
					UpdateCurrentLanguage();
				}
			}
		}

		public string CurrentLanguage
		{
			get
			{
				return _currentLanguage;
			}
			set
			{
				string currentLanguage = _currentLanguage;
				SetCurrentSupportedLang(value);
				if (currentLanguage != _currentLanguage)
				{
					UpdateCurrentLanguage();
				}
			}
		}

		public string SelectedLanguage
		{
			get
			{
				return _selectedLanguage;
			}
		}

		public IAppEvents AppEvents
		{
			get
			{
				return _appEvents;
			}
			set
			{
				if (_appEvents != null)
				{
					_appEvents.UnregisterGameWasLoaded(OnGameWasLoaded);
				}
				_appEvents = value;
				if (_appEvents != null)
				{
					_appEvents.RegisterGameWasLoaded(0, OnGameWasLoaded);
				}
			}
		}

		public bool SaveCSVFile { get; set; }

		public bool CopyAllFilesToBundleFolder { get; set; }

		public event Action Loaded = delegate
		{
		};

		public LocalizationManager(IHttpClient httpClient, IAppInfo appInfo, Localization locale = null, CsvMode csvMode = CsvMode.WriteCsvWithAllSupportedLanguages, CsvLoadedDelegate csvLoaded = null)
		{
			_httpClient = httpClient;
			_appInfo = appInfo;
			_writeCsv = csvMode == CsvMode.WriteCsv || csvMode == CsvMode.WriteCsvWithAllSupportedLanguages;
			_loadAllSupportedLanguagesCsv = csvMode == CsvMode.WriteCsvWithAllSupportedLanguages;
			CsvLoaded = csvLoaded;
			if (_httpClient == null)
			{
				throw new ArgumentNullException("httpClient", "httpClient cannot be null or empty!");
			}
			if (_appInfo == null)
			{
				throw new ArgumentNullException("appInfo", "appInfo cannot be null or empty!");
			}
			_localization = locale;
			if (_localization == null)
			{
				_localization = Localization.Default;
			}
			SetCurrentSupportedLang(_currentLanguage);
			PathsManager.CallOnLoaded(Init);
		}

		private void OnGameWasLoaded()
		{
			Load();
		}

		protected void SetCurrentSupportedLang(string lang)
		{
			_currentLanguage = GetSupportedLanguage(lang);
		}

		public virtual void Dispose()
		{
			if (_httpConn != null)
			{
				_httpConn.Cancel();
				_httpConn = null;
			}
			_running = false;
			if (_appEvents != null)
			{
				_appEvents.UnregisterGameWasLoaded(OnGameWasLoaded);
			}
		}

		private void Init()
		{
			_cachePath = Path.Combine(PathsManager.PersistentDataPath, "localization");
			FileUtils.CreateDirectory(_cachePath);
			_bundlePath = Path.Combine(PathsManager.StreamingAssetsPath, BundleDir);
		}

		public void Load()
		{
			if (!_running)
			{
				_running = true;
				LoadCurrentLanguage();
				CopyAllFilesToBundleFolder = false;
				if (CopyAllFilesToBundleFolder)
				{
					DownloadSupportedLanguages(LoadCurrentLanguage);
				}
				else
				{
					DownloadCurrentLanguage();
				}
			}
		}

		private void UpdateCurrentLanguage()
		{
			if (_running)
			{
				DownloadCurrentLanguage();
			}
			else
			{
				LoadCurrentLanguage();
			}
		}

		private void DownloadSupportedLanguages(Action finish, IDictionary<string, Localization> locales = null)
		{
			if (locales == null)
			{
				locales = new Dictionary<string, Localization>();
			}
			if (!_running || locales.Count >= _supportedLanguages.Length)
			{
				OnLanguagesLoaded(locales);
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string lang = _supportedLanguages[locales.Count];
			string orglang = lang;
			lang = FixLanguage(lang);
			DownloadLocalization(lang, delegate
			{
				Localization localization = new Localization();
				LoadLocalizationData(localization, lang);
				locales[orglang] = localization;
				DownloadSupportedLanguages(finish, locales);
			});
		}

		private void OnLanguagesLoaded(IDictionary<string, Localization> locales)
		{
			if (_writeCsv)
			{
				if (_loadAllSupportedLanguagesCsv)
				{
					string[] supportedLanguages = SupportedLanguages;
					foreach (string text in supportedLanguages)
					{
						if (!locales.ContainsKey(text))
						{
							Localization localization = new Localization();
							if (LoadLocalizationData(localization, text))
							{
								locales[text] = localization;
							}
						}
					}
				}
				string s = LocalizationsToCsv(locales);
				if (CsvLoaded != null)
				{
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					CsvLoaded(bytes);
				}
			}
			this.Loaded();
		}

		private void DownloadCurrentLanguage()
		{
#if UNITY_EDITOR
            if (DL_LocalGameplayData.Active) { LoadCurrentLanguage(); return; }
            if (DL_LevelMakerNativeSession.Active && System.IO.File.Exists(System.IO.Path.Combine(Application.streamingAssetsPath, "localization/" + CurrentLanguage + ".json")))
            {
                LoadCurrentLanguage();
                return;
            }
#endif
			if (_localization != null)
			{
				DownloadLocalization(FallbackLanguage, delegate
				{
					DownloadLocalization(CurrentLanguage, LoadCurrentLanguage);
				});
			}
		}

		private void LoadCurrentLanguage()
		{
			if (_localization != null)
			{
				string fallbackLanguage = FallbackLanguage;
				if (!string.IsNullOrEmpty(fallbackLanguage))
				{
					_localization.Fallback = new Localization();
					LoadLocalizationData(_localization.Fallback, fallbackLanguage);
				}
				LoadLocalizationData(_localization, CurrentLanguage);
				Dictionary<string, Localization> dictionary = new Dictionary<string, Localization>();
				dictionary[CurrentLanguage] = _localization;
				OnLanguagesLoaded(dictionary);
			}
		}

		private static string LocalizationsToCsv(IDictionary<string, Localization> locales)
		{
			HashSet<string> hashSet = null;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("KEY");
			stringBuilder.Append(",");
			foreach (KeyValuePair<string, Localization> locale in locales)
			{
				string key = locale.Key;
				stringBuilder.Append(key);
				stringBuilder.Append(",");
				if (hashSet != null)
				{
					continue;
				}
				hashSet = new HashSet<string>(locale.Value.Strings.Keys);
				if (locale.Value.Fallback == null)
				{
					continue;
				}
				foreach (string key2 in locale.Value.Fallback.Strings.Keys)
				{
					if (!hashSet.Contains(key2))
					{
						hashSet.Add(key2);
					}
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.AppendLine();
			foreach (string item in hashSet)
			{
				stringBuilder.Append(item);
				stringBuilder.Append(",");
				foreach (KeyValuePair<string, Localization> locale2 in locales)
				{
					string text = locale2.Value.Get(item, string.Empty);
					text = text.Replace("\n", "\\n");
					text = text.Replace("\t", "\\t");
					stringBuilder.Append("\"" + text + "\"");
					stringBuilder.Append(",");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.AppendLine();
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.AppendLine();
			return stringBuilder.ToString();
		}

		private bool LoadLocalizationData(Localization locale, string lang)
		{
			locale.Clear();
			locale.Language = lang;
			bool flag = true;
            string text;
#if UNITY_EDITOR
            if (DL_LocalGameplayData.Active)
            {
                // Use genuine packaged strings, never account cache or a server fallback.
                text = Path.Combine(Application.streamingAssetsPath, "localization/" + lang + ".json");
                if (!File.Exists(text)) throw new FileNotFoundException("Required offline localization is missing", text);
                flag = false;
                DL_PrivateRuntimeAudit.PackagedLocalization(text);
            }
            else
#endif
                text = FindLocalizationFile(lang);
			if (string.IsNullOrEmpty(text) || !FileUtils.Exists(text))
			{
				if (string.IsNullOrEmpty(_bundlePath))
				{
					_bundlePath = Path.Combine(Application.streamingAssetsPath, BundleDir ?? "localization");
				}
				text = Path.Combine(_bundlePath, lang + ".json");
				flag = false;
			}
			if (!FileUtils.Exists(text))
			{
				string alt1 = Path.Combine(Application.dataPath, "StreamingAssets/localization/" + lang + ".json");
				if (File.Exists(alt1)) text = alt1;
				else
				{
					string alt2 = Path.Combine(Application.dataPath, "Resources/localization/" + lang + ".json");
					if (File.Exists(alt2)) text = alt2;
				}
			}
			if (!FileUtils.Exists(text))
			{
				Debug.LogWarning("[LocalizationManager] Localization file NOT found for lang '" + lang + "' at: " + text);
				return false;
			}
			byte[] array = FileUtils.ReadAllBytes(text);
			AttrList attrList = null;
			try
			{
				attrList = new JsonAttrParser().Parse(array).AssertList;
			}
			catch (SerializationException error)
			{
#if UNITY_EDITOR
                if (DL_LocalGameplayData.Active) throw new InvalidOperationException("Packaged offline localization could not be parsed: " + text, error);
#endif
				if (flag)
				{
					FileUtils.Delete(text);
				}
			}
			if (attrList == null)
			{
				return false;
			}
			int parsedCount = 0;
			foreach (Attr item in attrList)
			{
				foreach (KeyValuePair<string, Attr> item2 in item.AssertDic)
				{
					string text2 = item2.Value.AsValue.ToString();
					text2 = text2.Replace("\\n", "\n");
					text2 = text2.Replace("\\t", "\t");
					locale.Set(item2.Key, text2);
					parsedCount++;
				}
			}
			Debug.Log(string.Format("[LocalizationManager] Successfully loaded {0} strings for lang '{1}' from {2}", parsedCount, lang, text));
			if (CopyAllFilesToBundleFolder)
			{
				string path = Path.Combine(_bundlePath, lang + ".json");
				FileUtils.WriteAllBytes(path, array);
			}
			return true;
		}

		private string GetLocalizationPathPrefix(string lang)
		{
			return Path.Combine(_cachePath, _location.Format("<PROJ>_localization_<PLAT>_<ENV>_<LANG>_", lang));
		}

		private string FindLocalizationFile(string lang)
		{
			string[] filesInDirectory = FileUtils.GetFilesInDirectory(_cachePath);
			if (filesInDirectory == null)
			{
				return string.Empty;
			}
			string localizationPathPrefix = GetLocalizationPathPrefix(lang);
			string[] array = filesInDirectory;
			foreach (string text in array)
			{
				string text2 = Path.GetExtension(text).ToLower();
				if (!(".json" != text2) && text.Contains(localizationPathPrefix))
				{
					return text;
				}
			}
			return string.Empty;
		}

		private void DownloadLocalization(string lang, Action finish)
		{
			if (string.IsNullOrEmpty(lang))
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string url = _location.GetUrl(lang);
			HttpRequest httpRequest = new HttpRequest(url);
			string etag = FindLanguageEtag(lang);
			if (!string.IsNullOrEmpty(etag))
			{
				httpRequest.AddHeader("If-None-Match", "\"" + etag + "\"");
			}
			httpRequest.AcceptCompressed = true;
			httpRequest.Timeout = Timeout;
			_httpConn = _httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnLocalizationDownload(resp, lang, etag, finish);
			});
		}

		private void OnLocalizationDownload(HttpResponse resp, string lang, string oldEtag, Action finish)
		{
			_httpConn = null;
			if (resp.StatusCode == 304 || resp.HasError)
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string value;
			if (resp.Headers.TryGetValue("Etag", out value))
			{
				value = value.Replace("\"", string.Empty);
			}
			byte[] body = resp.Body;
			if (body == null || body.Length == 0 || string.IsNullOrEmpty(value))
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			string localizationPathPrefix = GetLocalizationPathPrefix(lang);
			string text = localizationPathPrefix + value + ".json";
			string path = localizationPathPrefix + oldEtag + ".json";
			FileUtils.WriteAllBytes(text, body);
			if (!string.IsNullOrEmpty(oldEtag) && oldEtag != text && FileUtils.Exists(path))
			{
				FileUtils.Delete(path);
			}
			if (finish != null)
			{
				finish();
			}
		}

		private static string FixLanguage(string lang)
		{
			switch (lang)
			{
			case "ca":
			case "eu":
			case "gl":
				return "es";
			case "pt":
				return "br";
			case "zh_Hant":
				return "tw";
			case "zh":
				return "zh";
			default:
				return lang;
			}
		}

		private string GetSupportedLanguage(string lang = null)
		{
			string text = null;
			if (string.IsNullOrEmpty(lang))
			{
				lang = _appInfo.Language;
				lang = lang.ToLower();
			}
			List<string> list = new List<string>(_supportedLanguages);
			_selectedLanguage = lang;
			SelectedCultureInfo = GetCultureInfo(_selectedLanguage);
			string text2 = FixLanguage(lang);
			if (list.Contains(lang) || list.Contains(text2))
			{
				text = text2;
			}
			if (string.IsNullOrEmpty(text))
			{
				int num = lang.LastIndexOf('-');
				if (num >= 0)
				{
					string text3 = lang.Substring(0, num);
					text2 = FixLanguage(text3);
					if (list.Contains(text3) || list.Contains(text2))
					{
						text = text2;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "en";
			}
			CurrentCultureInfo = GetCultureInfo(text);
			return text;
		}

		private static CultureInfo GetCultureInfo(string lang)
		{
			switch (lang)
			{
			case "en":
				return new CultureInfo("en-US");
			case "fr":
				return new CultureInfo("fr-FR");
			case "tr":
				return new CultureInfo("tr-TR");
			case "it":
				return new CultureInfo("it-IT");
			case "ja":
				return new CultureInfo("ja-JP");
			case "ko":
				return new CultureInfo("ko-KR");
			case "ru":
				return new CultureInfo("ru-RU");
			case "es":
			case "ca":
			case "gl":
			case "eu":
				return new CultureInfo("es-ES");
			case "de":
				return new CultureInfo("de-DE");
			case "pt":
				return new CultureInfo("pt-PT");
			case "br":
				return new CultureInfo("pt-BR");
			case "zh":
			case "zh_Hant":
			case "tw":
				return new CultureInfo("zh-CN");
			default:
				return CultureInfo.CurrentCulture;
			}
		}

		private string FindLanguageEtag(string lang)
		{
			string text = FindLocalizationFile(lang);
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.LastIndexOf("_");
				int num2 = text.LastIndexOf(".");
				if (num != -1 && num2 != -1)
				{
					return text.Substring(num + 1, num2 - num - 1);
				}
			}
			return string.Empty;
		}
	}
}
