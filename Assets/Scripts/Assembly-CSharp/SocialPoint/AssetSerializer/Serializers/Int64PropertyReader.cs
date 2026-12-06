using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class Int64PropertyReader : AbstractPropertyReader
	{
		public Int64PropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			string message = string.Format("<color=yellow>Int64 is not currently suported for serialization.");
			Debug.LogWarning(message);
			return long.Parse(value.ToString());
		}
	}
}
