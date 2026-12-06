using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class EnumPropertyReader : AbstractPropertyReader
	{
		public EnumPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return Enum.Parse(propType, (string)value);
		}
	}
}
