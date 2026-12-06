namespace SocialPoint.Attributes
{
	public class AttrInt : AttrValue
	{
		protected int value;

		public AttrInt(int v)
			: base(AttrValueType.INT)
		{
			value = v;
		}

		public AttrInt(AttrInt attr)
			: this(attr.ToInt())
		{
		}

		public override string ToString()
		{
			return value.ToString();
		}

		public override int ToInt()
		{
			return value;
		}

		public override void SetInt(int val)
		{
			value = val;
		}

		public override void SetString(string val)
		{
			int.TryParse(val, out value);
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrInt attrInt = obj as AttrInt;
			if ((object)attrInt == null)
			{
				return false;
			}
			return this == attrInt;
		}

		public override int GetHashCode()
		{
			return (int)base.AttrType ^ value.GetHashCode();
		}

		protected override object GetValue()
		{
			return value;
		}

		public static bool operator ==(AttrInt la, AttrInt ra)
		{
			return la.value == ra.value;
		}

		public static bool operator !=(AttrInt la, AttrInt ra)
		{
			return !(la == ra);
		}
	}
}
