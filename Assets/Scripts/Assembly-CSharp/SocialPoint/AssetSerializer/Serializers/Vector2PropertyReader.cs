using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class Vector2PropertyReader : AbstractPropertyReader
	{
		public Vector2PropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return new Vector2((float)(double)value["x"], (float)(double)value["y"]);
		}
	}
}
