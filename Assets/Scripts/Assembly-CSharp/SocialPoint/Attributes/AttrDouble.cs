namespace SocialPoint.Attributes
{
	public class AttrDouble : AttrValue
	{
		protected double value;

		public AttrDouble(double v)
			: base(AttrValueType.DOUBLE)
		{
			value = v;
		}

		public AttrDouble(AttrDouble attr)
			: this(attr.ToDouble())
		{
		}

		public override string ToString()
		{
			return value.ToString();
		}

		public override float ToFloat()
		{
			return (float)value;
		}

		public override int ToInt()
		{
			return (int)value;
		}

		public override long ToLong()
		{
			return (long)value;
		}

		public override double ToDouble()
		{
			return value;
		}

		public override void SetFloat(float val)
		{
			value = val;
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
			value = val;
		}

		public override void SetString(string val)
		{
			double.TryParse(val, out value);
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrDouble attrDouble = obj as AttrDouble;
			if ((object)attrDouble == null)
			{
				return false;
			}
			return this == attrDouble;
		}

		public override int GetHashCode()
		{
			return (int)base.AttrType ^ value.GetHashCode();
		}

		protected override object GetValue()
		{
			return value;
		}

		public static bool operator ==(AttrDouble la, AttrDouble ra)
		{
			return la.value == ra.value;
		}

		public static bool operator !=(AttrDouble la, AttrDouble ra)
		{
			return !(la == ra);
		}
	}
}
