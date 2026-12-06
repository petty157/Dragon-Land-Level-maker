using System;
using System.Collections.Generic;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class DeserializationException : Exception
	{
		public List<string> MissingComponents;

		public List<string> MissingFields;

		public List<string> MissingReaders;

		public List<string> MissingTypes;

		public DeserializationException()
		{
			MissingComponents = new List<string>();
			MissingFields = new List<string>();
			MissingReaders = new List<string>();
			MissingTypes = new List<string>();
		}

		public override string ToString()
		{
			return "DeserializationException - MissingComponents: " + string.Join(", ", MissingComponents.ToArray()) + " MissingFields: " + string.Join(", ", MissingFields.ToArray()) + " MissingReaders: " + string.Join(", ", MissingReaders.ToArray()) + " MissingTypes: " + string.Join(", ", MissingTypes.ToArray());
		}
	}
}
