using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class SerializationMissingReferenceException : Exception
	{
		public string message = string.Empty;

		public SerializationMissingReferenceException(string msg)
		{
			message = msg;
		}

		public override string ToString()
		{
			return "SerializationMissingReferenceException - Error: " + message;
		}
	}
}
