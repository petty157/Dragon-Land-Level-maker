using System;

namespace SocialPoint.Attributes
{
	public static class StreamReaderExtensions
	{
		public static void SkipElement(this IStreamReader reader)
		{
			int num = 0;
			do
			{
				switch (reader.Token)
				{
				case StreamToken.ObjectStart:
				case StreamToken.ArrayStart:
					num++;
					break;
				case StreamToken.ObjectEnd:
				case StreamToken.ArrayEnd:
					num--;
					break;
				}
			}
			while (num > 0 && reader.Read());
		}

		public static void SkipToObjectEnd(this IStreamReader reader)
		{
			while (reader.Read() && reader.Token != StreamToken.ObjectEnd)
			{
				reader.SkipElement();
			}
		}

		public static int GetIntValue(this IStreamReader reader, int defaultValue = 0)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Int)
			{
				return (int)value;
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			int result;
			if (int.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public static double GetDoubleValue(this IStreamReader reader, double defaultValue = 0.0)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Double)
			{
				return (double)value;
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			double result;
			if (double.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public static long GetLongValue(this IStreamReader reader, long defaultValue = 0)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Long)
			{
				return (long)value;
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			long result;
			if (long.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public static float GetFloatValue(this IStreamReader reader, float defaultValue = 0f)
		{
			object value = reader.Value;
			if (reader.Token == StreamToken.Long)
			{
				return (long)value;
			}
			if (value == null || reader.Token == StreamToken.Null)
			{
				return defaultValue;
			}
			float result;
			if (float.TryParse(value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public static bool GetBoolValue(this IStreamReader reader)
		{
			if (reader.Token == StreamToken.Boolean)
			{
				return (bool)reader.Value;
			}
			return false;
		}

		public static string GetStringValue(this IStreamReader reader)
		{
			object value = reader.Value;
			if (value != null)
			{
				return value.ToString();
			}
			return string.Empty;
		}

		private static AttrDic ParseObject(this IStreamReader reader)
		{
			AttrDic attrDic = new AttrDic();
			while (reader.Read() && reader.Token != StreamToken.ObjectEnd)
			{
				if (reader.Token != StreamToken.PropertyName)
				{
					throw new InvalidOperationException("Trying to parse object without property name.");
				}
				string key = (string)reader.Value;
				reader.Read();
				attrDic.Set(key, reader.ParseElement());
			}
			return attrDic;
		}

		private static AttrList ParseArray(this IStreamReader reader)
		{
			AttrList attrList = new AttrList();
			while (reader.Read() && reader.Token != StreamToken.ArrayEnd)
			{
				attrList.Add(reader.ParseElement());
			}
			return attrList;
		}

		private static Attr ParseValue(this IStreamReader reader)
		{
			if (reader.Token == StreamToken.Boolean)
			{
				return new AttrBool((bool)reader.Value);
			}
			if (reader.Token == StreamToken.Int)
			{
				return new AttrInt((int)reader.Value);
			}
			if (reader.Token == StreamToken.Long)
			{
				return new AttrLong((long)reader.Value);
			}
			if (reader.Token == StreamToken.Double)
			{
				return new AttrDouble((double)reader.Value);
			}
			if (reader.Token == StreamToken.String)
			{
				return new AttrString((string)reader.Value);
			}
			if (reader.Token == StreamToken.Null)
			{
				return new AttrEmpty();
			}
			throw new InvalidOperationException("Unsupported attr value.");
		}

		public static Attr ParseElement(this IStreamReader reader)
		{
			if (reader.Token == StreamToken.ObjectStart)
			{
				return reader.ParseObject();
			}
			if (reader.Token == StreamToken.ArrayStart)
			{
				return reader.ParseArray();
			}
			if (reader.Token == StreamToken.None)
			{
				return null;
			}
			return reader.ParseValue();
		}
	}
}
