using System;
using System.Collections.Generic;
using System.Reflection;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	public class ArrayPropertyReader : AbstractPropertyReader
	{
		public ArrayPropertyReader(JsonData propDef)
			: base(propDef)
		{
		}

		public override object ReadValueObject()
		{
			Type elementType = propType.GetElementType();
			Type typeFromHandle = typeof(List<>);
			Type type = typeFromHandle.MakeGenericType(elementType);
			object obj = Activator.CreateInstance(type);
			MethodInfo method = type.GetMethod("Add");
			MethodInfo method2 = type.GetMethod("ToArray");
			JsonData jsonData = value;
			List<LinkActionArguments> list = new List<LinkActionArguments>();
			for (int i = 0; i < jsonData.Count; i++)
			{
				AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(elementType, jsonData[i]);
				object obj2 = propertyReader.ReadValueObject();
				if (propertyReader is UnityObjectReferencePropertyReader && obj2 != null)
				{
					LinkActionArguments linkActionArguments = new LinkActionArguments();
					linkActionArguments.actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_ARRAY;
					linkActionArguments.containerPosition = i;
					linkActionArguments.refObjectId = (int)obj2;
					list.Add(linkActionArguments);
					method.Invoke(obj, new object[1]);
				}
				else
				{
					method.Invoke(obj, new object[1] { obj2 });
				}
			}
			object obj3 = method2.Invoke(obj, null);
			foreach (LinkActionArguments item in list)
			{
				item.instanceObject = obj3;
				BuildUnityObjectAnnotatorSingleton.AddLinkAction(item);
			}
			return obj3;
		}
	}
}
