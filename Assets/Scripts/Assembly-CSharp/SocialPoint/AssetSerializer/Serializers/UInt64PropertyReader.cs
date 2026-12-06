using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class UInt64PropertyReader : AbstractPropertyReader
	{
		public UInt64PropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			string message = string.Format("<color=yellow>UInt64 is not currently suported for serialization. Consider using Int32 instead.");
			Debug.LogWarning(message);
			return ulong.Parse(value.ToString());
		}
	}
}
