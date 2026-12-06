using System;
using SocialPoint.Attributes;

namespace SocialPoint.AssetSerializer.Utils.JsonSerialization
{
	public class JsonData
	{
		private Attr attr;

		public JsonData this[int index]
		{
			get
			{
				if (IsAttrNull(attr.AsList[index]))
				{
					return null;
				}
				return (JsonData)attr.AsList[index];
			}
			set
			{
				attr.AsList.Set((Attr)value, index);
			}
		}

		public int Count
		{
			get
			{
				return attr.AsList.Count;
			}
		}

		public JsonData this[string key]
		{
			get
			{
				if (IsAttrNull(attr.AsDic[key]))
				{
					return null;
				}
				return (JsonData)attr.AsDic[key];
			}
			set
			{
				attr.AsDic[key] = (Attr)value;
			}
		}

		public JsonData()
		{
			attr = new Attr();
		}

		public JsonData(Attr _attr)
		{
			attr = _attr;
		}

		public static JsonData Parse(string data, IAttrParser attrParser = null)
		{
			IAttrParser attrParser2 = attrParser ?? new JsonAttrParser();
			Attr attr = attrParser2.ParseString(data);
			return (JsonData)attr;
		}

		public bool ContainsKey(string key)
		{
			if (!IsAttrNull(attr))
			{
				return attr.AsDic.ContainsKey(key);
			}
			return false;
		}

		public override string ToString()
		{
			return attr.ToString();
		}

		public static bool IsAttrNull(Attr attr)
		{
			return attr == null || attr.AttrType == AttrType.EMPTY;
		}

		public static explicit operator bool(JsonData data)
		{
			if (!data.attr.IsValue || data.attr.AsValue.AttrValueType != AttrValueType.BOOL)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a boolean");
			}
			return data.attr.AsValue.ToBool();
		}

		public static explicit operator string(JsonData data)
		{
			if (!data.attr.IsValue || data.attr.AsValue.AttrValueType != AttrValueType.STRING)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a string");
			}
			return data.attr.AsValue.ToString();
		}

		public static explicit operator double(JsonData data)
		{
			if (!data.attr.IsValue || (data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE && data.attr.AsValue.AttrValueType != AttrValueType.FLOAT && data.attr.AsValue.AttrValueType != AttrValueType.LONG && data.attr.AsValue.AttrValueType != AttrValueType.INT))
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a double");
			}
			if (data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE)
			{
				double result;
				if (!double.TryParse(data.attr.AsValue.ToString(), out result))
				{
					throw new InvalidCastException(string.Format("Instance of JsonData holds a {0} but not a double", result.GetType()));
				}
				return result;
			}
			return data.attr.AsValue.ToLong();
		}

		public static explicit operator long(JsonData data)
		{
			if (!data.attr.IsValue || (data.attr.AsValue.AttrValueType != AttrValueType.LONG && data.attr.AsValue.AttrValueType != AttrValueType.INT && data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE && data.attr.AsValue.AttrValueType != AttrValueType.FLOAT))
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a long");
			}
			if (data.attr.AsValue.AttrValueType != AttrValueType.LONG)
			{
				long result;
				if (!long.TryParse(data.attr.AsValue.ToString(), out result))
				{
					throw new InvalidCastException(string.Format("Instance of JsonData holds a {0} but not a long", result.GetType()));
				}
				return result;
			}
			return data.attr.AsValue.ToLong();
		}

		public static explicit operator int(JsonData data)
		{
			if (!data.attr.IsValue || (data.attr.AsValue.AttrValueType != AttrValueType.INT && data.attr.AsValue.AttrValueType != AttrValueType.LONG && data.attr.AsValue.AttrValueType != AttrValueType.DOUBLE && data.attr.AsValue.AttrValueType != AttrValueType.FLOAT))
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold an int");
			}
			if (data.attr.AsValue.AttrValueType != AttrValueType.INT)
			{
				int result;
				if (!int.TryParse(data.attr.AsValue.ToString(), out result))
				{
					throw new InvalidCastException(string.Format("Instance of JsonData holds a {0} but not an int", result.GetType()));
				}
				return result;
			}
			return data.attr.AsValue.ToInt();
		}

		public static explicit operator JsonData(Attr data)
		{
			return new JsonData(data);
		}

		public static explicit operator Attr(JsonData data)
		{
			return data.attr;
		}
	}
}
