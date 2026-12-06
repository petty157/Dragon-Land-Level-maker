namespace SocialPoint.Attributes
{
	public class AttrString : AttrValue
	{
		protected string value;

		public AttrString(string v = null)
			: base(AttrValueType.STRING)
		{
			if (v == null)
			{
				v = string.Empty;
			}
			value = v;
		}

		public AttrString(AttrString attr)
			: this(attr.ToString())
		{
		}

		public override string ToString()
		{
			return value.ToString();
		}

		public override float ToFloat()
		{
			float result = 0f;
			if (float.TryParse(value, out result))
			{
				return result;
			}
			return 0f;
		}

		public override int ToInt()
		{
			int result = 0;
			if (int.TryParse(value, out result))
			{
				return result;
			}
			return 0;
		}

		public override long ToLong()
		{
			long result = 0L;
			if (long.TryParse(value, out result))
			{
				return result;
			}
			return 0L;
		}

		public override double ToDouble()
		{
			double result = 0.0;
			if (double.TryParse(value, out result))
			{
				return result;
			}
			return 0.0;
		}

		public override bool ToBool()
		{
			bool result = false;
			if (bool.TryParse(value, out result))
			{
				return result;
			}
			return false;
		}

		public override void SetFloat(float val)
		{
			value = val.ToString();
		}

		public override void SetInt(int val)
		{
			value = val.ToString();
		}

		public override void SetBool(bool val)
		{
			value = val.ToString();
		}

		public override void SetLong(long val)
		{
			value = val.ToString();
		}

		public override void SetDouble(double val)
		{
			value = val.ToString();
		}

		public override void SetString(string val)
		{
			value = val.ToString();
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrString attrString = obj as AttrString;
			if ((object)attrString == null)
			{
				return false;
			}
			return this == attrString;
		}

		public override int GetHashCode()
		{
			return (int)base.AttrType ^ value.GetHashCode();
		}

		protected override object GetValue()
		{
			return value;
		}

		public static bool operator ==(AttrString la, AttrString ra)
		{
			return la.value == ra.value;
		}

		public static bool operator !=(AttrString la, AttrString ra)
		{
			return !(la == ra);
		}
	}
}
