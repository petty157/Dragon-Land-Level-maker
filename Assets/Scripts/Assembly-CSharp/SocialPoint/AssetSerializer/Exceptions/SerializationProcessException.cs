using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class SerializationProcessException : UnityException
	{
		private const string errMessage = "Serialization process finished with errors";

		public string[] serialization_errors;

		public SerializationProcessException(List<string> errors)
			: base("Serialization process finished with errors")
		{
			serialization_errors = new string[errors.Count];
			for (int i = 0; i < errors.Count; i++)
			{
				serialization_errors[i] = errors[i];
			}
		}

		public override string ToString()
		{
			return "SerializationProcessException - " + Message;
		}
	}
}
