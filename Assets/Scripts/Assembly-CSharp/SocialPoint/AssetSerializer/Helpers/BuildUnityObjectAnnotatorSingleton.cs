using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SocialPoint.AssetSerializer.Utils;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Helpers
{
	public static class BuildUnityObjectAnnotatorSingleton
	{
		private static Dictionary<int, UnityEngine.Object> assetidmapperDict;

		private static List<LinkActionArguments> linkActionsList;

		public static bool IsBuilding { get; private set; }

		static BuildUnityObjectAnnotatorSingleton()
		{
			assetidmapperDict = new Dictionary<int, UnityEngine.Object>();
			linkActionsList = new List<LinkActionArguments>();
			Clear();
		}

		public static void Clear()
		{
			IsBuilding = false;
			assetidmapperDict.Clear();
			linkActionsList.Clear();
		}

		public static void BeginBuilding()
		{
			if (IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton instance is already building.");
			}
			IsBuilding = true;
		}

		public static void EndBuilding()
		{
			if (!IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton instance wasn't building.");
			}
			IsBuilding = false;
		}

		public static void AddObject(UnityEngine.Object obj)
		{
			if (!IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton - AddObject. instance is not building.");
			}
			int instanceID = obj.GetInstanceID();
			assetidmapperDict[instanceID] = obj;
		}

		public static void AddObjectAndID(UnityEngine.Object obj, int objId)
		{
			if (!IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton - AddObject. instance is not building.");
			}
			assetidmapperDict[objId] = obj;
		}

		public static void PrepareSceneForSerialization(ref UnityEngine.Object[] serializedAssets, ref int[] serializedAssetIDs)
		{
			List<UnityEngine.Object> list = new List<UnityEngine.Object>();
			List<int> list2 = new List<int>();
			foreach (KeyValuePair<int, UnityEngine.Object> item in assetidmapperDict)
			{
				list.Add(item.Value);
				list2.Add(item.Key);
			}
			serializedAssets = list.ToArray();
			serializedAssetIDs = list2.ToArray();
		}

		public static void ReadMapperFromSceneContainer(UnityEngine.Object[] serializedAssets, int[] serializedAssetIDs)
		{
			if (IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton instance is building.");
			}
			for (int i = 0; i < serializedAssets.Length; i++)
			{
				int key = serializedAssetIDs[i];
				UnityEngine.Object value = serializedAssets[i];
				assetidmapperDict[key] = value;
			}
		}

		public static void AddLinkAction(LinkActionArguments linkAction)
		{
			linkActionsList.Add(linkAction);
		}

		public static void LinkActions()
		{
			foreach (LinkActionArguments linkActions in linkActionsList)
			{
				UnityEngine.Object value;
				assetidmapperDict.TryGetValue(linkActions.refObjectId, out value);
				if (TypeUtils.CompareToNull(value))
				{
					throw new Exception("BuildUnityObjectAnnotatorSingleton referenced object not in the map.");
				}
				switch (linkActions.actionType)
				{
				case LinkActionArguments.LinkActionType.LINK_OBJECT_TO_FIELD:
				{
					object instanceObject2 = linkActions.instanceObject;
					FieldInfo fieldInfo = linkActions.fieldInfo;
					fieldInfo.SetValue(instanceObject2, value);
					break;
				}
				case LinkActionArguments.LinkActionType.LINK_OBJECT_TO_ARRAY:
				{
					IList list = (IList)linkActions.instanceObject;
					list[linkActions.containerPosition] = value;
					break;
				}
				case LinkActionArguments.LinkActionType.LINK_OBJECT_TO_LIST:
				{
					object instanceObject = linkActions.instanceObject;
					Type type = instanceObject.GetType();
					PropertyInfo property = type.GetProperty("Item");
					property.SetValue(instanceObject, value, new object[1] { linkActions.containerPosition });
					break;
				}
				default:
					throw new Exception("BuildUnityObjectAnnotatorSingleton link action type not supported.");
				}
			}
			linkActionsList.Clear();
		}
	}
}
