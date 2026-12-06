using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class StringPropertyReader : AbstractPropertyReader
	{
		public StringPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return (string)value;
		}
	}
}
