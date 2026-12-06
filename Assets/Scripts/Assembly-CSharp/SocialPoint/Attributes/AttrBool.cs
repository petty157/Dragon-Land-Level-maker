namespace SocialPoint.Attributes
{
	public class AttrBool : AttrValue
	{
		protected bool value;

		public AttrBool(bool v)
			: base(AttrValueType.BOOL)
		{
			value = v;
		}

		public AttrBool(AttrBool attr)
			: this(attr.ToBool())
		{
		}

		public override bool ToBool()
		{
			return value;
		}

		public override string ToString()
		{
			return value.ToString();
		}

		public override float ToFloat()
		{
			return (!value) ? 0f : 1f;
		}

		public override int ToInt()
		{
			return value ? 1 : 0;
		}

		public override long ToLong()
		{
			return (!value) ? 0 : 1;
		}

		public override double ToDouble()
		{
			return (!value) ? 0.0 : 1.0;
		}

		public override void SetFloat(float val)
		{
			value = val != 0f;
		}

		public override void SetInt(int val)
		{
			value = ((val != 0) ? true : false);
		}

		public override void SetBool(bool val)
		{
			value = val;
		}

		public override void SetString(string val)
		{
			string text = val.Trim();
			switch (text)
			{
			case "true":
				value = true;
				break;
			case "false":
				value = false;
				break;
			default:
				if (text.Length != 0)
				{
					value = true;
					break;
				}
				goto case "0";
			case "0":
				value = false;
				break;
			}
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrBool attrBool = obj as AttrBool;
			if ((object)attrBool == null)
			{
				return false;
			}
			return this == attrBool;
		}

		public override int GetHashCode()
		{
			return (int)base.AttrType ^ value.GetHashCode();
		}

		protected override object GetValue()
		{
			return value;
		}

		public static bool operator ==(AttrBool la, AttrBool ra)
		{
			return la.value == ra.value;
		}

		public static bool operator !=(AttrBool la, AttrBool ra)
		{
			return !(la == ra);
		}
	}
}
