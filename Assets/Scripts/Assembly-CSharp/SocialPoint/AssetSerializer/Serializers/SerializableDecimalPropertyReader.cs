using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class SerializableDecimalPropertyReader : AbstractPropertyReader
	{
		public SerializableDecimalPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			decimal result;
			if (decimal.TryParse((string)value, out result))
			{
				SerializableDecimal serializableDecimal = new SerializableDecimal();
				serializableDecimal.value = result;
				return serializableDecimal;
			}
			throw new Exception("SerailizableDecimal could not be deserialized");
		}
	}
}
