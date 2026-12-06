using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class SinglePropertyReader : AbstractPropertyReader
	{
		public SinglePropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			return float.Parse(value.ToString());
		}
	}
}
