namespace SocialPoint.Attributes
{
	public class AttrLong : AttrValue
	{
		protected long value;

		public AttrLong(long v)
			: base(AttrValueType.LONG)
		{
			value = v;
		}

		public AttrLong(AttrLong attr)
			: this(attr.ToLong())
		{
		}

		public override string ToString()
		{
			return value.ToString();
		}

		public override float ToFloat()
		{
			return value;
		}

		public override int ToInt()
		{
			return (int)value;
		}

		public override long ToLong()
		{
			return value;
		}

		public override double ToDouble()
		{
			return value;
		}

		public override void SetFloat(float val)
		{
			value = (long)val;
		}

		public override void SetInt(int val)
		{
			value = val;
		}

		public override void SetLong(long val)
		{
			value = val;
		}

		public override void SetDouble(double val)
		{
			value = (long)val;
		}

		public override void SetString(string val)
		{
			long.TryParse(val, out value);
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrLong attrLong = obj as AttrLong;
			if ((object)attrLong == null)
			{
				return false;
			}
			return this == attrLong;
		}

		public override int GetHashCode()
		{
			return (int)base.AttrType ^ value.GetHashCode();
		}

		protected override object GetValue()
		{
			return value;
		}

		public static bool operator ==(AttrLong la, AttrLong ra)
		{
			return la.value == ra.value;
		}

		public static bool operator !=(AttrLong la, AttrLong ra)
		{
			return !(la == ra);
		}
	}
}
