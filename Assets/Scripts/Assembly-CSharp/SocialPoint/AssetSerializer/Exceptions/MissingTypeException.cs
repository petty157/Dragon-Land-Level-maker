using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class MissingTypeException : Exception
	{
		public string MissingType;

		public MissingTypeException(string missingType)
		{
			MissingType = missingType;
		}

		public override string ToString()
		{
			return "DeserializationException - MissingType: " + MissingType;
		}
	}
}
