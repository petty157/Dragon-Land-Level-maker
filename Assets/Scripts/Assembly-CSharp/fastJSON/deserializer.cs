using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.Serialization;

namespace fastJSON
{
	internal class deserializer
	{
		private JSONParameters _params;

		private bool _usingglobals;

		private Dictionary<object, int> _circobj = new Dictionary<object, int>();

		private Dictionary<int, object> _cirrev = new Dictionary<int, object>();

		public deserializer(JSONParameters param)
		{
			_params = param;
		}

		public T ToObject<T>(string json)
		{
			Type typeFromHandle = typeof(T);
			object obj = ToObject(json, typeFromHandle);
			if (typeFromHandle.IsArray)
			{
				if ((obj as ICollection).Count == 0)
				{
					Type elementType = typeFromHandle.GetElementType();
					object obj2 = Array.CreateInstance(elementType, 0);
					return (T)obj2;
				}
				return (T)obj;
			}
			return (T)obj;
		}

		public object ToObject(string json)
		{
			return ToObject(json, null);
		}

		public object ToObject(string json, Type type)
		{
			_params.FixValues();
			Type type2 = null;
			if (type != null && type.IsGenericType)
			{
				type2 = Reflection.Instance.GetGenericTypeDefinition(type);
			}
			if (type2 == typeof(Dictionary<, >) || type2 == typeof(List<>))
			{
				_params.UsingGlobalTypes = false;
			}
			_usingglobals = _params.UsingGlobalTypes;
			object obj = new JsonParser(json).Decode();
			if (obj == null)
			{
				return null;
			}
			if (obj is IDictionary)
			{
				if (type != null && type2 == typeof(Dictionary<, >))
				{
					return RootDictionary(obj, type);
				}
				return ParseDictionary(obj as Dictionary<string, object>, null, type, null);
			}
			if (obj is List<object>)
			{
				if (type != null && type2 == typeof(Dictionary<, >))
				{
					return RootDictionary(obj, type);
				}
				if (type != null && type2 == typeof(List<>))
				{
					return RootList(obj, type);
				}
				if (type == typeof(Hashtable))
				{
					return RootHashTable((List<object>)obj);
				}
				return (obj as List<object>).ToArray();
			}
			if (type != null && obj.GetType() != type)
			{
				return ChangeType(obj, type);
			}
			return obj;
		}

		private object RootHashTable(List<object> o)
		{
			Hashtable hashtable = new Hashtable();
			foreach (Dictionary<string, object> item in o)
			{
				object obj = item["k"];
				object obj2 = item["v"];
				if (obj is Dictionary<string, object>)
				{
					obj = ParseDictionary((Dictionary<string, object>)obj, null, typeof(object), null);
				}
				if (obj2 is Dictionary<string, object>)
				{
					obj2 = ParseDictionary((Dictionary<string, object>)obj2, null, typeof(object), null);
				}
				hashtable.Add(obj, obj2);
			}
			return hashtable;
		}

		private object ChangeType(object value, Type conversionType)
		{
			if (conversionType == typeof(int))
			{
				return (int)(long)value;
			}
			if (conversionType == typeof(long))
			{
				return (long)value;
			}
			if (conversionType == typeof(string))
			{
				return (string)value;
			}
			if (conversionType.IsEnum)
			{
				return CreateEnum(conversionType, value);
			}
			if (conversionType == typeof(DateTime))
			{
				return CreateDateTime((string)value);
			}
			if (Reflection.Instance.IsTypeRegistered(conversionType))
			{
				return Reflection.Instance.CreateCustom((string)value, conversionType);
			}
			if (IsNullable(conversionType))
			{
				if (value == null)
				{
					return value;
				}
				conversionType = UnderlyingTypeOf(conversionType);
			}
			if (conversionType == typeof(Guid))
			{
				return CreateGuid((string)value);
			}
			return Convert.ChangeType(value, conversionType, CultureInfo.InvariantCulture);
		}

		private bool IsNullable(Type t)
		{
			if (!t.IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = t.GetGenericTypeDefinition();
			return genericTypeDefinition.Equals(typeof(Nullable<>));
		}

		private Type UnderlyingTypeOf(Type t)
		{
			return t.GetGenericArguments()[0];
		}

		private object RootList(object parse, Type type)
		{
			Type[] genericArguments = Reflection.Instance.GetGenericArguments(type);
			IList list = (IList)Reflection.Instance.FastCreateInstance(type);
			foreach (object item in (IList)parse)
			{
				_usingglobals = false;
				object obj = item;
				obj = ((!(item is Dictionary<string, object>)) ? ChangeType(item, genericArguments[0]) : ParseDictionary(item as Dictionary<string, object>, null, genericArguments[0], null));
				list.Add(obj);
			}
			return list;
		}

		private object RootDictionary(object parse, Type type)
		{
			Type[] genericArguments = Reflection.Instance.GetGenericArguments(type);
			Type type2 = null;
			Type type3 = null;
			if (genericArguments != null)
			{
				type2 = genericArguments[0];
				type3 = genericArguments[1];
			}
			if (parse is Dictionary<string, object>)
			{
				IDictionary dictionary = (IDictionary)Reflection.Instance.FastCreateInstance(type);
				{
					foreach (KeyValuePair<string, object> item in (Dictionary<string, object>)parse)
					{
						object key = ChangeType(item.Key, type2);
						object value = ((!(item.Value is Dictionary<string, object>)) ? ((!type3.IsArray) ? ((!(item.Value is IList)) ? ChangeType(item.Value, type3) : CreateGenericList((List<object>)item.Value, type3, type2, null)) : CreateArray((List<object>)item.Value, type3, type3.GetElementType(), null)) : ParseDictionary(item.Value as Dictionary<string, object>, null, type3, null));
						dictionary.Add(key, value);
					}
					return dictionary;
				}
			}
			if (parse is List<object>)
			{
				return CreateDictionary(parse as List<object>, type, genericArguments, null);
			}
			return null;
		}

		internal object ParseDictionary(Dictionary<string, object> d, Dictionary<string, object> globaltypes, Type type, object input)
		{
			object value = string.Empty;
			if (type == typeof(NameValueCollection))
			{
				return CreateNV(d);
			}
			if (type == typeof(StringDictionary))
			{
				return CreateSD(d);
			}
			if (d.TryGetValue("$i", out value))
			{
				object value2 = null;
				_cirrev.TryGetValue((int)(long)value, out value2);
				return value2;
			}
			if (d.TryGetValue("$types", out value))
			{
				_usingglobals = true;
				globaltypes = new Dictionary<string, object>();
				foreach (KeyValuePair<string, object> item in (Dictionary<string, object>)value)
				{
					globaltypes.Add((string)item.Value, item.Key);
				}
			}
			if (d.TryGetValue("$type", out value))
			{
				if (_usingglobals)
				{
					object value3 = string.Empty;
					if (globaltypes != null && globaltypes.TryGetValue((string)value, out value3))
					{
						value = value3;
					}
				}
				type = Reflection.Instance.GetTypeFromCache((string)value);
			}
			if (type == null)
			{
				throw new Exception("Cannot determine type");
			}
			string fullName = type.FullName;
			object obj = input;
			if (obj == null)
			{
				obj = ((!_params.ParametricConstructorOverride) ? Reflection.Instance.FastCreateInstance(type) : FormatterServices.GetUninitializedObject(type));
			}
			int value4 = 0;
			if (!_circobj.TryGetValue(obj, out value4))
			{
				value4 = _circobj.Count + 1;
				_circobj.Add(obj, value4);
				_cirrev.Add(value4, obj);
			}
			Dictionary<string, myPropInfo> dictionary = Reflection.Instance.Getproperties(type, fullName, Reflection.Instance.IsTypeRegistered(type));
			foreach (KeyValuePair<string, object> item2 in d)
			{
				string key = item2.Key;
				object value5 = item2.Value;
				string text = key.ToLower();
				if (text == "$map")
				{
					ProcessMap(obj, dictionary, (Dictionary<string, object>)d[text]);
				}
				else
				{
					myPropInfo value6;
					if (!dictionary.TryGetValue(text, out value6) || !value6.CanWrite || value5 == null)
					{
						continue;
					}
					object value7 = null;
					switch (value6.Type)
					{
					case myPropInfoType.Int:
						value7 = (int)(long)value5;
						break;
					case myPropInfoType.Long:
						value7 = (long)value5;
						break;
					case myPropInfoType.String:
						value7 = (string)value5;
						break;
					case myPropInfoType.Bool:
						value7 = (bool)value5;
						break;
					case myPropInfoType.DateTime:
						value7 = CreateDateTime((string)value5);
						break;
					case myPropInfoType.Enum:
						value7 = CreateEnum(value6.pt, value5);
						break;
					case myPropInfoType.Guid:
						value7 = CreateGuid((string)value5);
						break;
					case myPropInfoType.Array:
						if (!value6.IsValueType)
						{
							value7 = CreateArray((List<object>)value5, value6.pt, value6.bt, globaltypes);
						}
						break;
					case myPropInfoType.ByteArray:
						value7 = Convert.FromBase64String((string)value5);
						break;
					case myPropInfoType.Dictionary:
						value7 = CreateDictionary((List<object>)value5, value6.pt, value6.GenericTypes, globaltypes);
						break;
					case myPropInfoType.StringKeyDictionary:
						value7 = CreateStringKeyDictionary((Dictionary<string, object>)value5, value6.pt, value6.GenericTypes, globaltypes);
						break;
					case myPropInfoType.NameValue:
						value7 = CreateNV((Dictionary<string, object>)value5);
						break;
					case myPropInfoType.StringDictionary:
						value7 = CreateSD((Dictionary<string, object>)value5);
						break;
					case myPropInfoType.Custom:
						value7 = Reflection.Instance.CreateCustom((string)value5, value6.pt);
						break;
					default:
						value7 = ((value6.IsGenericType && !value6.IsValueType && value5 is List<object>) ? CreateGenericList((List<object>)value5, value6.pt, value6.bt, globaltypes) : (((value6.IsClass || value6.IsStruct) && value5 is Dictionary<string, object>) ? ParseDictionary((Dictionary<string, object>)value5, globaltypes, value6.pt, value6.getter(obj)) : ((!(value5 is List<object>)) ? ((!value6.IsValueType) ? value5 : ChangeType(value5, value6.changeType)) : CreateArray((List<object>)value5, value6.pt, typeof(object), globaltypes))));
						break;
					}
					obj = value6.setter(obj, value7);
				}
			}
			return obj;
		}

		private StringDictionary CreateSD(Dictionary<string, object> d)
		{
			StringDictionary stringDictionary = new StringDictionary();
			foreach (KeyValuePair<string, object> item in d)
			{
				stringDictionary.Add(item.Key, (string)item.Value);
			}
			return stringDictionary;
		}

		private NameValueCollection CreateNV(Dictionary<string, object> d)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			foreach (KeyValuePair<string, object> item in d)
			{
				nameValueCollection.Add(item.Key, (string)item.Value);
			}
			return nameValueCollection;
		}

		private void ProcessMap(object obj, Dictionary<string, myPropInfo> props, Dictionary<string, object> dic)
		{
			foreach (KeyValuePair<string, object> item in dic)
			{
				myPropInfo myPropInfo2 = props[item.Key];
				object obj2 = myPropInfo2.getter(obj);
				Type type = Type.GetType((string)item.Value);
				if (type == typeof(Guid))
				{
					myPropInfo2.setter(obj, CreateGuid((string)obj2));
				}
			}
		}

		private int CreateInteger(string s, int index, int count)
		{
			int num = 0;
			bool flag = false;
			int num2 = 0;
			while (num2 < count)
			{
				char c = s[index];
				switch (c)
				{
				case '-':
					flag = true;
					break;
				case '+':
					flag = false;
					break;
				default:
					num *= 10;
					num += c - 48;
					break;
				}
				num2++;
				index++;
			}
			if (flag)
			{
				num = -num;
			}
			return num;
		}

		private object CreateEnum(Type pt, object v)
		{
			return Enum.Parse(pt, v.ToString(), true);
		}

		private Guid CreateGuid(string s)
		{
			if (s.Length > 30)
			{
				return new Guid(s);
			}
			return new Guid(Convert.FromBase64String(s));
		}

		private DateTime CreateDateTime(string value)
		{
			bool flag = false;
			int millisecond = 0;
			int year = CreateInteger(value, 0, 4);
			int month = CreateInteger(value, 5, 2);
			int day = CreateInteger(value, 8, 2);
			int hour = CreateInteger(value, 11, 2);
			int minute = CreateInteger(value, 14, 2);
			int second = CreateInteger(value, 17, 2);
			if (value.Length > 21 && value[19] == '.')
			{
				millisecond = CreateInteger(value, 20, 3);
			}
			if (value[value.Length - 1] == 'Z')
			{
				flag = true;
			}
			if (!_params.UseUTCDateTime && !flag)
			{
				return new DateTime(year, month, day, hour, minute, second, millisecond);
			}
			return new DateTime(year, month, day, hour, minute, second, millisecond, DateTimeKind.Utc).ToLocalTime();
		}

		private object CreateArray(List<object> data, Type pt, Type bt, Dictionary<string, object> globalTypes)
		{
			Array array = Array.CreateInstance(bt, data.Count);
			for (int i = 0; i < data.Count; i++)
			{
				object obj = data[i];
				if (obj != null)
				{
					if (obj is IDictionary)
					{
						array.SetValue(ParseDictionary((Dictionary<string, object>)obj, globalTypes, bt, null), i);
					}
					else if (obj is ICollection)
					{
						array.SetValue(CreateArray((List<object>)obj, bt, bt.GetElementType(), globalTypes), i);
					}
					else
					{
						array.SetValue(ChangeType(obj, bt), i);
					}
				}
			}
			return array;
		}

		private object CreateGenericList(List<object> data, Type pt, Type bt, Dictionary<string, object> globalTypes)
		{
			IList list = (IList)Reflection.Instance.FastCreateInstance(pt);
			foreach (object datum in data)
			{
				if (datum is IDictionary)
				{
					list.Add(ParseDictionary((Dictionary<string, object>)datum, globalTypes, bt, null));
				}
				else if (datum is List<object>)
				{
					if (bt.IsGenericType)
					{
						list.Add((List<object>)datum);
					}
					else
					{
						list.Add(((List<object>)datum).ToArray());
					}
				}
				else
				{
					list.Add(ChangeType(datum, bt));
				}
			}
			return list;
		}

		private object CreateStringKeyDictionary(Dictionary<string, object> reader, Type pt, Type[] types, Dictionary<string, object> globalTypes)
		{
			IDictionary dictionary = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
			Type bt = null;
			Type type = null;
			if (types != null)
			{
				bt = types[0];
				type = types[1];
			}
			foreach (KeyValuePair<string, object> item in reader)
			{
				string key = item.Key;
				object obj = null;
				obj = ((!(item.Value is Dictionary<string, object>)) ? ((types != null && type.IsArray) ? ((!(item.Value is Array)) ? CreateArray((List<object>)item.Value, type, type.GetElementType(), globalTypes) : item.Value) : ((!(item.Value is IList)) ? ChangeType(item.Value, type) : CreateGenericList((List<object>)item.Value, type, bt, globalTypes))) : ParseDictionary((Dictionary<string, object>)item.Value, globalTypes, type, null));
				dictionary.Add(key, obj);
			}
			return dictionary;
		}

		private object CreateDictionary(List<object> reader, Type pt, Type[] types, Dictionary<string, object> globalTypes)
		{
			IDictionary dictionary = (IDictionary)Reflection.Instance.FastCreateInstance(pt);
			Type type = null;
			Type type2 = null;
			if (types != null)
			{
				type = types[0];
				type2 = types[1];
			}
			foreach (Dictionary<string, object> item in reader)
			{
				object obj = item["k"];
				object obj2 = item["v"];
				obj = ((!(obj is Dictionary<string, object>)) ? ChangeType(obj, type) : ParseDictionary((Dictionary<string, object>)obj, globalTypes, type, null));
				obj2 = ((!(obj2 is Dictionary<string, object>)) ? ChangeType(obj2, type2) : ParseDictionary((Dictionary<string, object>)obj2, globalTypes, type2, null));
				dictionary.Add(obj, obj2);
			}
			return dictionary;
		}
	}
}
