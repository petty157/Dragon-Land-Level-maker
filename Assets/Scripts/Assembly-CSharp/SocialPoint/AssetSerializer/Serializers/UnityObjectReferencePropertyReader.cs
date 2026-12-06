using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class UnityObjectReferencePropertyReader : AbstractPropertyReader
	{
		public UnityObjectReferencePropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			if (value == null)
			{
				return null;
			}
			return (int)value;
		}
	}
}
