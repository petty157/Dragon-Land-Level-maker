using System;
using System.Reflection;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class ClassPropertyReader : AbstractPropertyReader
	{
		public ClassPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			JsonData jsonData = value["fields"];
			object obj;
			if (jsonData == null || propType == null)
			{
				obj = null;
			}
			else
			{
				obj = Activator.CreateInstance(propType);
				for (int i = 0; i < jsonData.Count; i++)
				{
					JsonData jsonData2 = jsonData[i];
					string text = (string)jsonData2["type"];
					AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(text, jsonData2);
					if (propertyReader != null)
					{
						string name = (string)jsonData2["name"];
						object obj2 = propertyReader.ReadValueObject();
						FieldInfo field = propType.GetField(name);
						if (propertyReader is UnityObjectReferencePropertyReader && obj2 != null)
						{
							LinkActionArguments linkActionArguments = new LinkActionArguments();
							linkActionArguments.actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_FIELD;
							linkActionArguments.instanceObject = obj;
							linkActionArguments.fieldInfo = field;
							linkActionArguments.refObjectId = (int)obj2;
							BuildUnityObjectAnnotatorSingleton.AddLinkAction(linkActionArguments);
							field.SetValue(obj, null);
						}
						else
						{
							field.SetValue(obj, obj2);
						}
					}
				}
			}
			return obj;
		}
	}
}
