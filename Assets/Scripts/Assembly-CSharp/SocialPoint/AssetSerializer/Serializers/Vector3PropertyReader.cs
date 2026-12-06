using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class Vector3PropertyReader : AbstractPropertyReader
	{
		public Vector3PropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return new Vector3((float)(double)value["x"], (float)(double)value["y"], (float)(double)value["z"]);
		}
	}
}
