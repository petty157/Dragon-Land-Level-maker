namespace SocialPoint.Attributes
{
	public class AttrFloat : AttrValue
	{
		protected float value;

		public AttrFloat(float v)
			: base(AttrValueType.FLOAT)
		{
			value = v;
		}

		public AttrFloat(AttrFloat attr)
			: this(attr.ToFloat())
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

		public override void SetString(string val)
		{
			float.TryParse(val, out value);
		}

		public override void SetInt(int val)
		{
			value = val;
		}

		public override void SetFloat(float val)
		{
			value = val;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrFloat attrFloat = obj as AttrFloat;
			if ((object)attrFloat == null)
			{
				return false;
			}
			return this == attrFloat;
		}

		public override int GetHashCode()
		{
			return (int)base.AttrType ^ value.GetHashCode();
		}

		protected override object GetValue()
		{
			return value;
		}

		public static bool operator ==(AttrFloat la, AttrFloat ra)
		{
			return la.value == ra.value;
		}

		public static bool operator !=(AttrFloat la, AttrFloat ra)
		{
			return !(la == ra);
		}
	}
}
