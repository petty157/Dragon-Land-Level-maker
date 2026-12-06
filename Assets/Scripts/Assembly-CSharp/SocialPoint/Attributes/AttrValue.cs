using System;
using System.Globalization;

namespace SocialPoint.Attributes
{
	public class AttrValue : Attr
	{
		public AttrValueType AttrValueType { get; private set; }

		public static AttrValue Invalid
		{
			get
			{
				return new AttrValue(AttrValueType.UNKNOWN);
			}
		}

		public override AttrValue AsValue
		{
			get
			{
				return this;
			}
		}

		public AttrValue(AttrValueType type)
			: base(AttrType.VALUE)
		{
			AttrValueType = type;
		}

		public AttrValue(AttrValue attr)
			: this(attr.AttrValueType)
		{
		}

		public virtual float ToFloat()
		{
			return ToInt();
		}

		public virtual int ToInt()
		{
			return 0;
		}

		public virtual bool ToBool()
		{
			return ToInt() != 0;
		}

		public virtual long ToLong()
		{
			return ToInt();
		}

		public virtual double ToDouble()
		{
			return ToFloat();
		}

		public virtual void SetFloat(float val)
		{
			SetInt((int)val);
		}

		public virtual void SetInt(int val)
		{
		}

		public virtual void SetBool(bool val)
		{
			SetInt(val ? 1 : 0);
		}

		public virtual void SetLong(long val)
		{
			SetInt((int)val);
		}

		public virtual void SetDouble(double val)
		{
			SetFloat((float)val);
		}

		public virtual void SetString(string val)
		{
		}

		public static AttrValue Copy(AttrValue attr)
		{
			switch (attr.AttrValueType)
			{
			case AttrValueType.BOOL:
				return new AttrBool((AttrBool)attr);
			case AttrValueType.INT:
				return new AttrInt((AttrInt)attr);
			case AttrValueType.LONG:
				return new AttrLong((AttrLong)attr);
			case AttrValueType.FLOAT:
				return new AttrFloat((AttrFloat)attr);
			case AttrValueType.DOUBLE:
				return new AttrDouble((AttrDouble)attr);
			case AttrValueType.STRING:
				return new AttrString((AttrString)attr);
			default:
				return new AttrValue(attr.AttrValueType);
			}
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrValue attrValue = obj as AttrValue;
			if ((object)attrValue == null)
			{
				return false;
			}
			return this == attrValue;
		}

		public override int GetHashCode()
		{
			return (int)AttrValueType ^ ToInt();
		}

		protected virtual object GetValue()
		{
			return null;
		}

		public T ToValue<T>()
		{
			if (typeof(T) == typeof(int))
			{
				return (T)Convert.ChangeType(ToInt(), typeof(T), CultureInfo.CurrentCulture);
			}
			if (typeof(T) == typeof(bool))
			{
				return (T)Convert.ChangeType(ToBool(), typeof(T), CultureInfo.CurrentCulture);
			}
			if (typeof(T) == typeof(float))
			{
				return (T)Convert.ChangeType(ToFloat(), typeof(T), CultureInfo.CurrentCulture);
			}
			if (typeof(T) == typeof(double))
			{
				return (T)Convert.ChangeType(ToDouble(), typeof(T), CultureInfo.CurrentCulture);
			}
			if (typeof(T) == typeof(long))
			{
				return (T)Convert.ChangeType(ToLong(), typeof(T), CultureInfo.CurrentCulture);
			}
			if (typeof(T) == typeof(string))
			{
				return (T)Convert.ChangeType(ToString(), typeof(T), CultureInfo.CurrentCulture);
			}
			return (T)Convert.ChangeType(GetValue(), typeof(T), CultureInfo.CurrentCulture);
		}

		public static bool operator ==(AttrValue la, bool ra)
		{
			return la.ToBool() == ra;
		}

		public static bool operator ==(AttrValue la, int ra)
		{
			return la.ToInt() == ra;
		}

		public static bool operator ==(AttrValue la, long ra)
		{
			return la.ToLong() == ra;
		}

		public static bool operator ==(AttrValue la, float ra)
		{
			return la.ToFloat() == ra;
		}

		public static bool operator ==(AttrValue la, double ra)
		{
			return la.ToDouble() == ra;
		}

		public static bool operator ==(AttrValue la, string ra)
		{
			return la.ToString() == ra;
		}

		public static bool operator !=(AttrValue la, bool ra)
		{
			return !(la == ra);
		}

		public static bool operator !=(AttrValue la, int ra)
		{
			return !(la == ra);
		}

		public static bool operator !=(AttrValue la, long ra)
		{
			return !(la == ra);
		}

		public static bool operator !=(AttrValue la, float ra)
		{
			return !(la == ra);
		}

		public static bool operator !=(AttrValue la, double ra)
		{
			return !(la == ra);
		}

		public static bool operator !=(AttrValue la, string ra)
		{
			return !(la == ra);
		}

		public static bool operator ==(AttrValue la, AttrValue ra)
		{
			if (object.ReferenceEquals(la, ra))
			{
				return true;
			}
			if ((object)la == null || (object)ra == null)
			{
				return false;
			}
			if (la.AttrValueType != ra.AttrValueType)
			{
				return false;
			}
			switch (la.AttrValueType)
			{
			case AttrValueType.BOOL:
				return (AttrBool)la == (AttrBool)ra;
			case AttrValueType.INT:
				return (AttrInt)la == (AttrInt)ra;
			case AttrValueType.LONG:
				return (AttrLong)la == (AttrLong)ra;
			case AttrValueType.FLOAT:
				return (AttrFloat)la == (AttrFloat)ra;
			case AttrValueType.DOUBLE:
				return (AttrDouble)la == (AttrDouble)ra;
			case AttrValueType.STRING:
				return (AttrString)la == (AttrString)ra;
			default:
				return false;
			}
		}

		public static bool operator !=(AttrValue la, AttrValue ra)
		{
			return !(la == ra);
		}
	}
}
