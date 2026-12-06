using System;

namespace SocialPoint.Attributes
{
	public class Attr : IDisposable
	{
		public AttrType AttrType { get; private set; }

		public virtual AttrValue AsValue
		{
			get
			{
				return AttrValue.Invalid;
			}
		}

		public virtual AttrDic AsDic
		{
			get
			{
				return AttrDic.Invalid;
			}
		}

		public virtual AttrList AsList
		{
			get
			{
				return AttrList.Invalid;
			}
		}

		public bool IsValue
		{
			get
			{
				return AttrType == AttrType.VALUE;
			}
		}

		public bool IsDic
		{
			get
			{
				return AttrType == AttrType.DICTIONARY;
			}
		}

		public bool IsList
		{
			get
			{
				return AttrType == AttrType.LIST;
			}
		}

		public AttrValue AssertValue
		{
			get
			{
				return AsValue;
			}
		}

		public AttrDic AssertDic
		{
			get
			{
				return AsDic;
			}
		}

		public AttrList AssertList
		{
			get
			{
				return AsList;
			}
		}

		public Attr(AttrType type = AttrType.UNKNOWN)
		{
			AttrType = type;
		}

		public static Attr Copy(Attr attr)
		{
			switch (attr.AttrType)
			{
			case AttrType.EMPTY:
				return new AttrEmpty();
			case AttrType.DICTIONARY:
				return new AttrDic((AttrDic)attr);
			case AttrType.LIST:
				return new AttrList((AttrList)attr);
			case AttrType.VALUE:
				return AttrValue.Copy((AttrValue)attr);
			default:
				return new Attr(attr.AttrType);
			}
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Attr attr = obj as Attr;
			if ((object)attr == null)
			{
				return false;
			}
			return this == attr;
		}

		public override int GetHashCode()
		{
			return (int)AttrType;
		}

		public override string ToString()
		{
			return string.Empty;
		}

		public virtual void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		public static bool operator ==(Attr la, Attr ra)
		{
			if (object.ReferenceEquals(la, ra))
			{
				return true;
			}
			if ((object)la == null || (object)ra == null)
			{
				return false;
			}
			if (la.AttrType != ra.AttrType)
			{
				return false;
			}
			switch (la.AttrType)
			{
			case AttrType.EMPTY:
				return (AttrEmpty)la == (AttrEmpty)ra;
			case AttrType.DICTIONARY:
				return (AttrDic)la == (AttrDic)ra;
			case AttrType.LIST:
				return (AttrList)la == (AttrList)ra;
			case AttrType.VALUE:
				return (AttrValue)la == (AttrValue)ra;
			default:
				return false;
			}
		}

		public static bool operator !=(Attr la, Attr ra)
		{
			return !(la == ra);
		}
	}
}
