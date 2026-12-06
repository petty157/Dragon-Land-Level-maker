using System;
using System.Collections.Generic;
using System.Globalization;

public class GlobalData
{
	public string Name;

	public string Value;

	public bool AsBool
	{
		get
		{
			if (string.IsNullOrEmpty(Value)) return false;
			string v = Value.Trim().ToLowerInvariant();
			if (v == "1" || v == "true" || v == "yes" || v == "on") return true;
			if (v == "0" || v == "false" || v == "no" || v == "off") return false;
			bool result;
			if (bool.TryParse(Value, out result)) return result;
			return false;
		}
	}

	public float AsFloat
	{
		get
		{
			if (string.IsNullOrEmpty(Value)) return 0f;
			float result;
			if (float.TryParse(Value, NumberStyles.Any, CultureInfo.InvariantCulture, out result)) return result;
			if (float.TryParse(Value, out result)) return result;
			return 0f;
		}
	}

	public int AsInt
	{
		get
		{
			if (string.IsNullOrEmpty(Value)) return 0;
			int result;
			if (int.TryParse(Value, NumberStyles.Any, CultureInfo.InvariantCulture, out result)) return result;
			if (int.TryParse(Value, out result)) return result;
			return 0;
		}
	}

	public long AsLong
	{
		get
		{
			if (string.IsNullOrEmpty(Value)) return 0L;
			long result;
			if (long.TryParse(Value, NumberStyles.Any, CultureInfo.InvariantCulture, out result)) return result;
			if (long.TryParse(Value, out result)) return result;
			return 0L;
		}
	}

	public string AsString
	{
		get
		{
			return Value ?? string.Empty;
		}
	}

	public double AsDouble
	{
		get
		{
			if (string.IsNullOrEmpty(Value)) return 0.0;
			double result;
			if (double.TryParse(Value, NumberStyles.Any, CultureInfo.InvariantCulture, out result)) return result;
			if (double.TryParse(Value, out result)) return result;
			return 0.0;
		}
	}

	public List<int> AsIntList
	{
		get
		{
			List<int> list2 = new List<int>();
			if (string.IsNullOrEmpty(Value)) return list2;
			string[] array = Value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				int val;
				if (int.TryParse(array[i].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out val))
				{
					list2.Add(val);
				}
			}
			return list2;
		}
	}

	public GlobalData(string name, string value)
	{
		Name = name;
		Value = value;
	}
}
