using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class BooleanPropertyReader : AbstractPropertyReader
	{
		public BooleanPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return (bool)value;
		}
	}
}
