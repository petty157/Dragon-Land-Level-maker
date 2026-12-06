namespace SocialPoint.Attributes
{
	public class AttrEmpty : Attr
	{
		private const string NullString = "NULL";

		public AttrEmpty()
			: base(AttrType.EMPTY)
		{
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			AttrEmpty attrEmpty = obj as AttrEmpty;
			if ((object)attrEmpty == null)
			{
				return false;
			}
			return this == attrEmpty;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override string ToString()
		{
			return "NULL";
		}

		public static bool operator ==(AttrEmpty la, AttrEmpty ra)
		{
			return true;
		}

		public static bool operator !=(AttrEmpty la, AttrEmpty ra)
		{
			return false;
		}
	}
}
