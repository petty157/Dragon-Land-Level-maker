namespace SocialPoint.Json
{
	public abstract class JsonStreamReader
	{
		public abstract JsonToken Token { get; }

		public abstract object Value { get; }

		public abstract bool Read();

		public void SkipToken()
		{
			int num = 0;
			do
			{
				if (Token == JsonToken.ArrayStart || Token == JsonToken.ObjectStart)
				{
					num++;
				}
				else if (Token == JsonToken.ArrayEnd || Token == JsonToken.ObjectEnd)
				{
					num--;
				}
			}
			while (num > 0 && Read());
		}

		public void SkipToObjectEnd()
		{
			while (Read() && Token != JsonToken.ObjectEnd)
			{
				SkipToken();
			}
		}

		public int GetIntValue(int defaultValue = 0)
		{
			if (Token == JsonToken.Int)
			{
				return (int)Value;
			}
			if (Value == null || Token == JsonToken.Null)
			{
				return defaultValue;
			}
			int result;
			if (int.TryParse(Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public double GetDoubleValue(double defaultValue = 0.0)
		{
			if (Token == JsonToken.Double)
			{
				return (double)Value;
			}
			if (Value == null || Token == JsonToken.Null)
			{
				return defaultValue;
			}
			double result;
			if (double.TryParse(Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public long GetLongValue(long defaultValue = 0)
		{
			if (Token == JsonToken.Long)
			{
				return (long)Value;
			}
			if (Value == null || Token == JsonToken.Null)
			{
				return defaultValue;
			}
			long result;
			if (long.TryParse(Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public float GetFloatValue(float defaultValue = 0f)
		{
			if (Value == null || Token == JsonToken.Null)
			{
				return defaultValue;
			}
			float result;
			if (float.TryParse(Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		public bool GetBoolValue()
		{
			if (Token == JsonToken.Boolean)
			{
				return (bool)Value;
			}
			return false;
		}

		public string GetStringValue()
		{
			if (Value != null)
			{
				return Value.ToString();
			}
			return string.Empty;
		}
	}
}
