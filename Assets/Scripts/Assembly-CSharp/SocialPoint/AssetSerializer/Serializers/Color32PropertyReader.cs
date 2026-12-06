using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class Color32PropertyReader : AbstractPropertyReader
	{
		public Color32PropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return new Color32((byte)(int)value["r"], (byte)(int)value["g"], (byte)(int)value["b"], (byte)(int)value["a"]);
		}
	}
}
