using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SocialPoint.Attributes
{
	public class AttrDic : Attr, IEnumerable, IEnumerable<KeyValuePair<string, Attr>>
	{
		public Dictionary<string, Attr> Dic = new Dictionary<string, Attr>();

		public int Count
		{
			get
			{
				return Dic.Count;
			}
		}

		public static AttrDic Invalid
		{
			get
			{
				return new AttrDic();
			}
		}

		public ICollection<string> Keys
		{
			get
			{
				return Dic.Keys;
			}
		}

		public override AttrDic AsDic
		{
			get
			{
				return this;
			}
		}

		public override AttrList AsList
		{
			get
			{
				return new AttrList(this);
			}
		}

		public Attr this[string key]
		{
			get
			{
				return Get(key);
			}
			set
			{
				Set(key, value);
			}
		}

		public AttrDic(Dictionary<string, Attr> val = null)
			: base(AttrType.DICTIONARY)
		{
			if (val == null)
			{
				return;
			}
			foreach (KeyValuePair<string, Attr> item in val)
			{
				Set(item.Key, Attr.Copy(item.Value));
			}
		}

		public AttrDic(AttrDic other)
			: this(other.Dic)
		{
		}

		public AttrDic(Dictionary<string, string> val)
			: this()
		{
			if (val == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> item in val)
			{
				Set(item.Key, new AttrString(item.Value));
			}
		}

		public AttrDic(AttrList other)
			: this()
		{
			if (!(other != null))
			{
				return;
			}
			int num = 0;
			foreach (Attr item in other)
			{
				Set(num.ToString(), Attr.Copy(item));
				num++;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public bool ContainsValue(Attr value)
		{
			return Dic.ContainsValue(value);
		}

		public bool ContainsValue(string value)
		{
			return ContainsValue(new AttrString((value == null) ? string.Empty : value));
		}

		public IEnumerator<KeyValuePair<string, Attr>> GetEnumerator()
		{
			return Dic.GetEnumerator();
		}

		public KeyValuePair<string, Attr> ElementAt(int index)
		{
			return Dic.ElementAt(index);
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			int num = 0;
			using (IEnumerator<KeyValuePair<string, Attr>> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, Attr> current = enumerator.Current;
					stringBuilder.Append(current.Key);
					stringBuilder.Append(" = ");
					stringBuilder.Append(current.Value);
					if (num < Count - 1)
					{
						stringBuilder.Append(", ");
					}
					num++;
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		public void Clear()
		{
			Dic.Clear();
		}

		public bool Set(string key, Attr attr)
		{
			if (!ContainsKey(key))
			{
				Dic.Add(key, attr);
			}
			else
			{
				Dic[key] = attr;
			}
			return true;
		}

		public bool SetValue(string key, bool val)
		{
			return Set(key, new AttrBool(val));
		}

		public bool SetValue(string key, int val)
		{
			return Set(key, new AttrInt(val));
		}

		public bool SetValue(string key, short val)
		{
			return Set(key, new AttrInt(val));
		}

		public bool SetValue(string key, float val)
		{
			return Set(key, new AttrFloat(val));
		}

		public bool SetValue(string key, double val)
		{
			return Set(key, new AttrDouble(val));
		}

		public bool SetValue(string key, long val)
		{
			return Set(key, new AttrLong(val));
		}

		public bool SetValue(string key, string val)
		{
			return Set(key, new AttrString(val));
		}

		public bool ContainsKey(string key)
		{
			return Dic.ContainsKey(key);
		}

		public Attr Get(string key)
		{
			if (!ContainsKey(key))
			{
				return new Attr();
			}
			return Dic[key];
		}

		public AttrValue GetValue(string key)
		{
			return Get(key).AsValue;
		}

		public bool Remove(string key)
		{
			return Dic.Remove(key);
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrDic attrDic = obj as AttrDic;
			if ((object)attrDic == null)
			{
				return false;
			}
			return this == attrDic;
		}

		public bool Equals(AttrDic dic)
		{
			if ((object)dic == null)
			{
				return false;
			}
			return this == dic;
		}

		public override int GetHashCode()
		{
			return Dic.GetHashCode();
		}

		public Dictionary<string, V> ToDictionary<V>()
		{
			Dictionary<string, V> dictionary = new Dictionary<string, V>();
			using (IEnumerator<KeyValuePair<string, Attr>> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, Attr> current = enumerator.Current;
					dictionary.Add(current.Key, current.Value.AsValue.ToValue<V>());
				}
				return dictionary;
			}
		}

		public override void Dispose()
		{
			using (IEnumerator<KeyValuePair<string, Attr>> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, Attr> current = enumerator.Current;
					if (current.Value != null)
					{
						current.Value.Dispose();
					}
				}
			}
			GC.SuppressFinalize(this);
		}

		public static bool operator ==(AttrDic la, AttrDic ra)
		{
			if (object.ReferenceEquals(la, ra))
			{
				return true;
			}
			if ((object)la == null || (object)ra == null)
			{
				return false;
			}
			if (la.Count != ra.Count)
			{
				return false;
			}
			foreach (KeyValuePair<string, Attr> item in la)
			{
				if (!ra.ContainsKey(item.Key) || !item.Value.Equals(ra.Get(item.Key)))
				{
					return false;
				}
			}
			return true;
		}

		public static bool operator !=(AttrDic la, AttrDic ra)
		{
			return !(la == ra);
		}
	}
}
