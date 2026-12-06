using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class QuaternionPropertyReader : AbstractPropertyReader
	{
		public QuaternionPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return new Quaternion((float)(double)value["x"], (float)(double)value["y"], (float)(double)value["z"], (float)(double)value["w"]);
		}
	}
}
