using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class DuplicatedChildNameException : Exception
	{
		public string name;

		public string prefix = string.Empty;

		public DuplicatedChildNameException(string _name)
		{
			name = _name;
		}

		public DuplicatedChildNameException(string _name, string _prefix)
		{
			name = _name;
			prefix = _prefix;
		}

		public override string ToString()
		{
			return "DeserializationException - DuplicatedChildNameException: " + prefix + name;
		}
	}
}
