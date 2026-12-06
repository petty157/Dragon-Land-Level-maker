using System;
using SocialPoint.AssetSerializer.Exceptions;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public abstract class AbstractPropertyReader
	{
		protected string propName;

		protected string propTypeName;

		protected JsonData value;

		protected Type propType;

		public AbstractPropertyReader(JsonData propDef)
		{
			propType = Type.GetType((string)propDef["fullType"]);
			if (propType == null)
			{
				throw new MissingTypeException((string)propDef["fullType"]);
			}
			propName = (string)propDef["name"];
			propTypeName = (string)propDef["type"];
			value = propDef["value"];
		}

		public abstract object ReadValueObject();
	}
}
