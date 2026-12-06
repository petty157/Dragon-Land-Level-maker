using System.Collections.Generic;

public static class StringConversionExtensions
{
	public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
	{
		TValue value;
		dictionary.TryGetValue(key, out value);
		return value;
	}

	public static int ToInt(this string str, int defaultValue = 0)
	{
		int result;
		if (int.TryParse(str, out result))
		{
			return result;
		}
		return defaultValue;
	}

	public static float ToFloat(this string str, float defaultValue = 0f)
	{
		float result;
		if (float.TryParse(str, out result))
		{
			return result;
		}
		return defaultValue;
	}

	public static bool ToBool(this string str)
	{
		bool result;
		if (bool.TryParse(str, out result))
		{
			return result;
		}
		return false;
	}
}
