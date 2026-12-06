using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class SerializationTypeNotSupportedException : Exception
	{
		private Type sType;

		public string message;

		public SerializationTypeNotSupportedException(Type tp, string msg = "")
		{
			sType = tp;
			if (!msg.Equals(string.Empty))
			{
				message = msg;
			}
			else
			{
				message = string.Format("Serializable type not supported: {0}", sType.AssemblyQualifiedName);
			}
		}

		public override string ToString()
		{
			return "SerializationTypeNotSupportedException - Error: " + message;
		}
	}
}
