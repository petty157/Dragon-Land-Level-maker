using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SocialPoint.Utils
{
	public class StringUtils
	{
		private const char QuerySeparator = '&';

		private const char QueryAssign = '=';

		public const char WildcardMultiChar = '*';

		public const string WildcardDeep = "**";

		public const char WildcardOneChar = '?';

		private const string DefaultJoinSeparator = ", ";

		public static string DictToString<T, V>(IEnumerable<KeyValuePair<T, V>> items, string format = "")
		{
			format = ((!string.IsNullOrEmpty(format)) ? format : "{0}='{1}' ");
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < items.Count(); i++)
			{
				KeyValuePair<T, V> keyValuePair = items.ElementAt(i);
				stringBuilder.AppendFormat(format, keyValuePair.Key, keyValuePair.Value);
			}
			return stringBuilder.ToString();
		}

		public static void InitCapacity(ref string str, int capacity)
		{
			str = string.Empty;
			while (capacity > 0)
			{
				str += " ";
				capacity--;
			}
		}

		public static string DictionaryToQuery(IDictionary<string, string> parms)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (KeyValuePair<string, string> parm in parms)
			{
				string text3 = text;
				text = text3 + text2 + parm.Key + '=' + parm.Value;
				text2 = string.Empty + '&';
			}
			return text;
		}

		public static Dictionary<string, string> QueryToDictionary(string query)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (string.IsNullOrEmpty(query))
			{
				return dictionary;
			}
			string[] array = query.Split('&');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length > 1)
				{
					dictionary[Uri.UnescapeDataString(array2[0])] = Uri.UnescapeDataString(array2[1]);
				}
				else if (!string.IsNullOrEmpty(array2[0]))
				{
					dictionary[Uri.UnescapeDataString(array2[0])] = string.Empty;
				}
			}
			return dictionary;
		}

		public static string GetIsoTimeStr(DateTime dt)
		{
			return dt.ToString("yyyyMMddTHHmmssZ");
		}

		public static string GetIsoTimeStr(string dts)
		{
			DateTime dateTime = DateTime.ParseExact(dts, "yyyyMMdd", null);
			return GetIsoTimeStr(new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0));
		}

		public static string GetJoinedUrlParams(KeyValuePair<string, string>[] parms)
		{
			string text = string.Empty;
			for (int i = 0; i < parms.Length; i++)
			{
				KeyValuePair<string, string> keyValuePair = parms[i];
				string text2 = text;
				text = text2 + "&" + keyValuePair.Key + "=" + Uri.EscapeDataString(keyValuePair.Value);
			}
			return text;
		}

		public static byte[] GetBytes(string str)
		{
			byte[] array = new byte[str.Length * 2];
			Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}

		public static string GetString(byte[] bytes)
		{
			char[] array = new char[bytes.Length / 2];
			Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
			return new string(array);
		}

		public static bool IsWildcard(string path)
		{
			int num = path.IndexOfAny(new char[2] { '?', '*' });
			return num != -1;
		}

		public static string Join<T>(IEnumerable<T> objs, string sep = null)
		{
			if (objs == null)
			{
				return string.Empty;
			}
			if (sep == null)
			{
				sep = ", ";
			}
			List<string> list = new List<string>();
			foreach (T obj in objs)
			{
				if (obj != null)
				{
					list.Add(obj.ToString());
				}
			}
			return string.Join(sep, list.ToArray());
		}

		public static bool GlobMatch(string pattern, string value)
		{
			if (pattern.Contains("**"))
			{
				pattern = pattern.Replace("**", '*'.ToString());
			}
			else if (value.Split(Path.DirectorySeparatorChar).Length != pattern.Split(Path.DirectorySeparatorChar).Length)
			{
				return false;
			}
			int i;
			for (i = 0; pattern.Length != i; i++)
			{
				switch (pattern[i])
				{
				case '*':
				{
					for (int num = value.Length; num >= i; num--)
					{
						if (GlobMatch(pattern.Substring(i + 1), value.Substring(num)))
						{
							return true;
						}
					}
					return false;
				}
				default:
					if (value.Length == i || char.ToUpper(pattern[i]) != char.ToUpper(value[i]))
					{
						return false;
					}
					break;
				case '?':
					break;
				}
			}
			return value.Length == i;
		}

		public static bool StartsWith(string a, string b)
		{
			int length = a.Length;
			int length2 = b.Length;
			int num = 0;
			int num2 = 0;
			while (num < length && num2 < length2 && a[num] == b[num2])
			{
				num++;
				num2++;
			}
			return (num2 == length2 && length >= length2) || (num == length && length2 >= length);
		}

		public static bool EndsWith(string a, string b)
		{
			int num = a.Length - 1;
			int num2 = b.Length - 1;
			while (num >= 0 && num2 >= 0 && a[num] == b[num2])
			{
				num--;
				num2--;
			}
			return (num2 < 0 && a.Length >= b.Length) || (num < 0 && b.Length >= a.Length);
		}
	}
}
