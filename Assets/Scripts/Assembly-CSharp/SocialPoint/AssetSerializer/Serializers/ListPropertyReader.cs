using System;
using System.Reflection;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class ListPropertyReader : AbstractPropertyReader
	{
		public ListPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			Type type = propType.GetGenericArguments()[0];
			object obj = Activator.CreateInstance(propType);
			MethodInfo method = propType.GetMethod("Add");
			JsonData jsonData = value;
			for (int i = 0; i < jsonData.Count; i++)
			{
				AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(type, jsonData[i]);
				object obj2 = propertyReader.ReadValueObject();
				if (propertyReader is UnityObjectReferencePropertyReader && obj2 != null)
				{
					LinkActionArguments linkActionArguments = new LinkActionArguments();
					linkActionArguments.actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_LIST;
					linkActionArguments.instanceObject = obj;
					linkActionArguments.containerPosition = i;
					linkActionArguments.refObjectId = (int)obj2;
					BuildUnityObjectAnnotatorSingleton.AddLinkAction(linkActionArguments);
					method.Invoke(obj, new object[1]);
				}
				else
				{
					method.Invoke(obj, new object[1] { obj2 });
				}
			}
			return obj;
		}
	}
}
