using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace SocialPoint.Attributes
{
	public class AttrList : Attr, IEnumerable, IEnumerable<Attr>
	{
		public List<Attr> List = new List<Attr>();

		public bool AllowDuplicates { get; set; }

		public int Count
		{
			get
			{
				return List.Count;
			}
		}

		public static AttrList Invalid
		{
			get
			{
				return new AttrList();
			}
		}

		public Attr this[int index]
		{
			get
			{
				return List[index];
			}
			set
			{
				List[index] = value;
			}
		}

		public override AttrDic AsDic
		{
			get
			{
				return new AttrDic(this);
			}
		}

		public override AttrList AsList
		{
			get
			{
				return this;
			}
		}

		public AttrList(List<Attr> val = null)
			: base(AttrType.LIST)
		{
			AllowDuplicates = true;
			if (val == null)
			{
				return;
			}
			foreach (Attr item in val)
			{
				Add(Attr.Copy(item));
			}
		}

		public AttrList(AttrDic otherDic)
			: this()
		{
			foreach (KeyValuePair<string, Attr> item in otherDic)
			{
				Add(item.Value);
			}
		}

		public AttrList(AttrList otherList)
			: this(otherList.List)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			int num = 0;
			using (IEnumerator<Attr> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Attr current = enumerator.Current;
					stringBuilder.Append(current);
					if (num != List.Count - 1)
					{
						stringBuilder.Append(",");
					}
					num++;
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		public IEnumerator<Attr> GetEnumerator()
		{
			return List.GetEnumerator();
		}

		public bool Set(Attr attr, int idx)
		{
			if (AllowDuplicates || (!AllowDuplicates && !Contains(attr)))
			{
				List[idx] = attr;
				return true;
			}
			return false;
		}

		public bool Add(Attr attr)
		{
			if (AllowDuplicates || (!AllowDuplicates && !Contains(attr)))
			{
				List.Add(attr);
				return true;
			}
			return false;
		}

		public bool AddValue(string key, bool val)
		{
			return Add(new AttrBool(val));
		}

		public bool AddValue(int val)
		{
			return Add(new AttrInt(val));
		}

		public bool AddValue(short val)
		{
			return Add(new AttrInt(val));
		}

		public bool AddValue(float val)
		{
			return Add(new AttrFloat(val));
		}

		public bool AddValue(double val)
		{
			return Add(new AttrDouble(val));
		}

		public bool AddValue(long val)
		{
			return Add(new AttrLong(val));
		}

		public bool AddValue(string val)
		{
			return Add(new AttrString(val));
		}

		public bool AddValue(bool val)
		{
			return Add(new AttrBool(val));
		}

		public void Clear()
		{
			List.Clear();
		}

		public Attr Get(int idx)
		{
			return List[idx];
		}

		public AttrValue GetValue(int idx)
		{
			return List[idx].AsValue;
		}

		public int IndexOf(Attr attr)
		{
			return List.IndexOf(attr);
		}

		public bool Contains(Attr attr)
		{
			return List.Contains(attr);
		}

		public bool Remove(Attr attr)
		{
			return List.Remove(attr);
		}

		public void RemoveAt(int idx)
		{
			List.RemoveAt(idx);
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrList attrList = obj as AttrList;
			if ((object)attrList == null)
			{
				return false;
			}
			return this == attrList;
		}

		public bool Equals(AttrList list)
		{
			if ((object)list == null)
			{
				return false;
			}
			return this == list;
		}

		public override int GetHashCode()
		{
			return List.GetHashCode();
		}

		public List<T> ToList<T>()
		{
			List<T> list = new List<T>();
			using (IEnumerator<Attr> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Attr current = enumerator.Current;
					list.Add(current.AsValue.ToValue<T>());
				}
				return list;
			}
		}

		public override void Dispose()
		{
			using (IEnumerator<Attr> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Attr current = enumerator.Current;
					if (current != null)
					{
						current.Dispose();
					}
				}
			}
			GC.SuppressFinalize(this);
		}

		public static bool operator ==(AttrList la, AttrList ra)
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
			using (IEnumerator<Attr> enumerator = ra.GetEnumerator())
			{
				foreach (Attr item in la)
				{
					if (item != enumerator.Current)
					{
						return false;
					}
					enumerator.MoveNext();
				}
			}
			return true;
		}

		public static bool operator !=(AttrList la, AttrList ra)
		{
			return !(la == ra);
		}
	}
}
