using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class DoublePropertyReader : AbstractPropertyReader
	{
		public DoublePropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return double.Parse(value.ToString());
		}
	}
}
