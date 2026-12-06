using System;
using System.Collections.Generic;
using SocialPoint.Utils;

namespace SocialPoint.AppEvents
{
	public class AppSource
	{
		public const string LocalNotificationScheme = "local";

		public const string PushNotificationScheme = "push";

		public const string WidgetScheme = "widget";

		public const string FacebookScheme = "facebook";

		public const string OthersScheme = "others";

		public const string SchemeSeparator = "://";

		public const string QuerySeparator = "?";

		private const string SourceKeyLocalNotification = "sp_notification";

		private const string SourceKeyWidget = "widget";

		private const string SourceKeyFacebookLink = "applink_data";

		private static readonly List<string> CustomSchemes = new List<string> { "local", "push", "widget", "facebook", "others" };

		private static readonly Dictionary<string, string> SourceMapping = new Dictionary<string, string>
		{
			{ "sp_notification", "local" },
			{ "widget", "widget" },
			{ "applink_data", "facebook" }
		};

		private static readonly Dictionary<string, string[]> SourceFilters = new Dictionary<string, string[]>
		{
			{
				"local",
				new string[0]
			},
			{
				"widget",
				new string[0]
			},
			{
				"facebook",
				new string[0]
			},
			{
				"others",
				new string[1] { "profile" }
			}
		};

		private Uri _uri;

		public string Uri
		{
			get
			{
				return (!(_uri != null)) ? string.Empty : _uri.ToString();
			}
		}

		public string Scheme
		{
			get
			{
				return (!(_uri != null)) ? string.Empty : _uri.Scheme;
			}
		}

		public string QueryString
		{
			get
			{
				return (!(_uri != null)) ? string.Empty : _uri.Query;
			}
		}

		public Dictionary<string, string> Parameters
		{
			get
			{
				return StringUtils.QueryToDictionary(QueryString);
			}
		}

		public bool Empty
		{
			get
			{
				return Uri == null || Uri.Length == 0;
			}
		}

		public AppSource()
		{
		}

		public AppSource(string sourceString)
		{
			try
			{
				_uri = new Uri(sourceString);
			}
			catch (UriFormatException)
			{
				_uri = CreateUriFromSource(sourceString);
			}
		}

		public AppSource(IDictionary<string, string> sourceParameters)
		{
			_uri = CreateUriFromSource(sourceParameters);
		}

		private static bool IsCustomScheme(string scheme)
		{
			return CustomSchemes.Contains(scheme);
		}

		public bool IsCustomScheme()
		{
			return IsCustomScheme(Scheme);
		}

		private Uri CreateUriFromSource(string sourceString)
		{
			return CreateUriFromSource(StringUtils.QueryToDictionary(sourceString));
		}

		private Uri CreateUriFromSource(IDictionary<string, string> sourceParameters)
		{
			string text = "others";
			foreach (KeyValuePair<string, string> item in SourceMapping)
			{
				if (sourceParameters.ContainsKey(item.Key))
				{
					text = item.Value;
					break;
				}
			}
			string[] value;
			if (SourceFilters.TryGetValue(text, out value))
			{
				string[] array = value;
				foreach (string key in array)
				{
					sourceParameters.Remove(key);
				}
			}
			Uri result = null;
			if (sourceParameters.Count > 0)
			{
				result = new Uri(text + "://?" + StringUtils.DictionaryToQuery(sourceParameters));
			}
			return result;
		}

		public override string ToString()
		{
			if (Uri == null)
			{
				return string.Empty;
			}
			return Uri.ToString();
		}
	}
}
