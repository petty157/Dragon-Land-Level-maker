using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class SerializationPurePrefabNotSupported : Exception
	{
		public string field;

		public string name;

		public string message;

		public SerializationPurePrefabNotSupported(string objName, string fieldName, string msg = "")
		{
			field = fieldName;
			name = objName;
			if (!msg.Equals(string.Empty))
			{
				message = msg;
			}
			else
			{
				message = string.Format("Pure prefab as property is not supported: {0}, {1}(field, value)", field, name);
			}
		}

		public override string ToString()
		{
			return "SerializationPurePrefabNotSupported - Error: " + message;
		}
	}
}
