using System;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class DecimalPropertyReader : AbstractPropertyReader
	{
		public DecimalPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			string message = string.Format("<color=yellow>decimal is not currently suported for serialization. Consider using custom class SerializableDecimal instead.");
			Debug.LogWarning(message);
			decimal result;
			if (decimal.TryParse((string)value, out result))
			{
				return result;
			}
			throw new Exception("Decimal could not be deserialized");
		}
	}
}
