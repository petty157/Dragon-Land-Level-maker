using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using SocialPoint.AssetSerializer.Exceptions;
using SocialPoint.AssetSerializer.Serializers;
using SocialPoint.AssetSerializer.Utils;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using SocialPoint.Attributes;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Helpers
{
	public class ComponentHelper
	{
		public static string[] AssembliesExcluded = new string[5] { "UnityEngine", "ProBuilderCore", "ProBuilderCore-Unity5", "PlayMaker", "DOTweenPro" };

		public static string[] ComponentsExcluded = new string[0];

		public static List<Component> GetComponentsFromObject(UnityEngine.Object obj, bool excludeComponents = true)
		{
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				List<Component> list = gameObject.GetComponents<Component>().ToList();
				for (int num = list.Count - 1; num >= 0; num--)
				{
					Component component = list[num];
					if (TypeUtils.CompareToNull(component))
					{
						SerializerLogger.LogError("Missing Component. Please relink or remove it to continue.");
						list.RemoveAt(num);
					}
					else if (!excludeComponents || (excludeComponents && IsExcludedComponent(component)))
					{
						list.RemoveAt(num);
					}
				}
				return list;
			}
			return new List<Component>();
		}

		public static List<Component> GetSortedRemovableComponentsFromObject(UnityEngine.Object obj, bool excludeComponents = true)
		{
			List<Component> componentsFromObject = GetComponentsFromObject(obj, excludeComponents);
			List<KeyValuePair<Component, HashSet<Type>>> list = new List<KeyValuePair<Component, HashSet<Type>>>();
			foreach (Component item2 in componentsFromObject)
			{
				Type type = item2.GetType();
				HashSet<Type> hashSet = new HashSet<Type>();
				object[] customAttributes = type.GetCustomAttributes(true);
				foreach (object obj2 in customAttributes)
				{
					if (obj2.GetType() == typeof(RequireComponent))
					{
						RequireComponent requireComponent = obj2 as RequireComponent;
						Type type2 = requireComponent.m_Type0;
						if (type2 != null)
						{
							hashSet.Add(type2);
						}
						type2 = requireComponent.m_Type1;
						if (type2 != null)
						{
							hashSet.Add(type2);
						}
						type2 = requireComponent.m_Type2;
						if (type2 != null)
						{
							hashSet.Add(type2);
						}
					}
				}
				KeyValuePair<Component, HashSet<Type>> item = new KeyValuePair<Component, HashSet<Type>>(item2, hashSet);
				list.Add(item);
			}
			list.Sort(delegate(KeyValuePair<Component, HashSet<Type>> compA, KeyValuePair<Component, HashSet<Type>> compB)
			{
				if (compA.Value.Count == 0 && compB.Value.Count == 0)
				{
					return 0;
				}
				if (compA.Value.Count == 0)
				{
					return 1;
				}
				if (compB.Value.Count == 0)
				{
					return -1;
				}
				return (!compA.Value.Contains(compB.Key.GetType())) ? 1 : (-1);
			});
			List<Component> list2 = new List<Component>();
			foreach (KeyValuePair<Component, HashSet<Type>> item3 in list)
			{
				list2.Add(item3.Key);
			}
			return list2;
		}

		private static bool IsExcludedComponent(Component comp)
		{
			string name = comp.GetType().Assembly.GetName().Name;
			return AssembliesExcluded.Contains(name);
		}

		private static bool AreAllExcludedComponents(IEnumerable<Component> components)
		{
			foreach (Component component in components)
			{
				if (!IsExcludedComponent(component))
				{
					return false;
				}
			}
			return true;
		}

		public static Dictionary<string, KeyValuePair<Type, object>> GetFieldsFromComponent(Component comp, BindingFlags flags = BindingFlags.Instance | BindingFlags.Public)
		{
			Dictionary<string, KeyValuePair<Type, object>> dictionary = new Dictionary<string, KeyValuePair<Type, object>>();
			FieldInfo[] fields = comp.GetType().GetFields(flags);
			foreach (FieldInfo fieldInfo in fields)
			{
				if ((fieldInfo.Attributes & FieldAttributes.Literal) == 0)
				{
					object[] customAttributes = fieldInfo.GetCustomAttributes(true);
					if (AllowFieldInfo(customAttributes))
					{
						object value = fieldInfo.GetValue(comp);
						dictionary.Add(fieldInfo.Name, new KeyValuePair<Type, object>(fieldInfo.FieldType, value));
					}
				}
			}
			PropertyInfo[] properties = comp.GetType().GetProperties(flags);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.GetGetMethod() == null)
				{
					object[] customAttributes2 = propertyInfo.GetCustomAttributes(true);
					if (AllowFieldInfo(customAttributes2) && propertyInfo.CanWrite && propertyInfo.CanRead)
					{
						dictionary.Add(propertyInfo.Name, new KeyValuePair<Type, object>(propertyInfo.PropertyType, GetPropertyValue(comp, propertyInfo)));
					}
				}
			}
			return dictionary;
		}

		public static void RemoveAllBehaviorFromList(UnityEngine.Object[] objArr, bool destroyImmediate = false)
		{
			for (int i = 0; i < objArr.Length; i++)
			{
				RemoveAllBehaviours(objArr[i], destroyImmediate);
			}
		}

		public static void RemoveAllBehaviours(UnityEngine.Object obj, bool destroyImmediate = false)
		{
			if (!obj)
			{
				return;
			}
			List<Component> sortedRemovableComponentsFromObject = GetSortedRemovableComponentsFromObject(obj);
			foreach (Component item in sortedRemovableComponentsFromObject)
			{
				if (!(item is Behaviour))
				{
					continue;
				}
				try
				{
					if (destroyImmediate)
					{
						UnityEngine.Object.DestroyImmediate(item, true);
					}
					else
					{
						UnityEngine.Object.Destroy(item);
					}
				}
				catch (Exception ex)
				{
					Debug.Log("CATCH EXCEPTION " + ex);
				}
			}
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
					RemoveAllBehaviours(gameObject2, destroyImmediate);
				}
			}
		}

		public static void RemoveAllComponents(UnityEngine.Object obj, bool excludeComponents = true)
		{
			if (!obj)
			{
				return;
			}
			List<Component> sortedRemovableComponentsFromObject = GetSortedRemovableComponentsFromObject(obj, excludeComponents);
			bool flag = false;
			int num = sortedRemovableComponentsFromObject.Count - 1;
			while (!flag)
			{
				Component component = sortedRemovableComponentsFromObject[num];
				if (component != null)
				{
					Debug.Log("PRE " + component.name + " / TYPE: " + component.GetType());
					if (!component.GetType().Equals(typeof(Transform)))
					{
						try
						{
							UnityEngine.Object.DestroyImmediate(component);
						}
						catch (Exception ex)
						{
							Debug.Log("CATCH EXCEPTION " + ex);
						}
					}
					if (component != null)
					{
						Debug.Log("POST " + component.name + " / TYPE: " + component.GetType());
					}
					else
					{
						Debug.Log("COMPONENT HAS BEEN DESTROYED");
					}
				}
				else
				{
					Debug.Log("COMPONENT IS NULL!");
				}
				sortedRemovableComponentsFromObject = GetSortedRemovableComponentsFromObject(obj, excludeComponents);
				Debug.Log("COMPONENTS: " + sortedRemovableComponentsFromObject.Count);
				foreach (Component item in sortedRemovableComponentsFromObject)
				{
					Debug.Log("EXIST COMPONENT " + item.name + " -> TYPE: " + item.GetType());
				}
				num--;
				if (num < 0)
				{
					num = sortedRemovableComponentsFromObject.Count - 1;
				}
				if (sortedRemovableComponentsFromObject.Count == 0 || (sortedRemovableComponentsFromObject.Count == 1 && sortedRemovableComponentsFromObject[0].GetType().Equals(typeof(Transform))) || AreAllExcludedComponents(sortedRemovableComponentsFromObject))
				{
					flag = true;
				}
			}
		}

		private static bool AllowFieldInfo(object[] attributes)
		{
			if (attributes == null)
			{
				return true;
			}
			foreach (object obj in attributes)
			{
				if (obj.GetType() == typeof(HideInInspector) || obj.GetType() == typeof(ObsoleteAttribute))
				{
					return false;
				}
			}
			return true;
		}

		public static void DeserializeScene(JSONSceneContainer jsonSceneContainer)
		{
			IAttrParser attrParser = new JsonAttrParser();
			JsonData jsonData = JsonData.Parse(jsonSceneContainer.serializationJSONData.text, attrParser);
			for (int i = 0; i < jsonData.Count; i++)
			{
				JsonData jsonData2 = jsonData[i];
				int instanceID = (int)jsonData2["instanceID"];
				GameObject gameObjectByInstanceID = GetGameObjectByInstanceID(jsonSceneContainer.rootGameObjects, jsonSceneContainer.rootGameObjectIDs, instanceID);
				if (gameObjectByInstanceID != null)
				{
					DeserializeObject(gameObjectByInstanceID, jsonData2);
				}
			}
			BuildUnityObjectAnnotatorSingleton.Clear();
		}

		private static GameObject GetGameObjectByInstanceID(GameObject[] rootGameObjects, int[] rootGameObjectIDs, int instanceID)
		{
			for (int i = 0; i < rootGameObjectIDs.Length; i++)
			{
				if (rootGameObjectIDs[i] == instanceID)
				{
					return rootGameObjects[i];
				}
			}
			return null;
		}

		public static void DeserializeObject(UnityEngine.Object obj, string data, IAttrParser attrParser = null)
		{
			JsonData jsonData = JsonData.Parse(data, attrParser);
			DeserializeObject(obj, jsonData);
		}

		public static void DeserializeObject(UnityEngine.Object obj, JsonData jsonData)
		{
			BuildUnityObjectAnnotatorSingleton.BeginBuilding();
			DeserializeObjectRec(obj, jsonData);
			BuildUnityObjectAnnotatorSingleton.EndBuilding();
			BuildUnityObjectAnnotatorSingleton.LinkActions();
		}

		private static void DeserializeObjectRec(UnityEngine.Object obj, JsonData jsonData, bool allowAllAttributres = true)
		{
			if (!(obj is GameObject))
			{
				return;
			}
			GameObject gameObject = (GameObject)obj;
			bool activeSelf = gameObject.activeSelf;
			gameObject.SetActive(false);
			int objId = (int)jsonData["instanceID"];
			BuildUnityObjectAnnotatorSingleton.AddObjectAndID(gameObject, objId);
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			JsonData jsonData2 = jsonData["components"];
			for (int i = 0; i < jsonData2.Count; i++)
			{
				string text = (string)jsonData2[i]["name"];
				int objId2 = (int)jsonData2[i]["instanceID"];
				bool enabled = (bool)jsonData2[i]["active"];
				Type type = GetType(text);
				if (type == null)
				{
					list.Add(text);
					continue;
				}
				Component component = gameObject.AddComponent(type);
				if (!(component != null))
				{
					continue;
				}
				if (component is Behaviour)
				{
					(component as Behaviour).enabled = enabled;
				}
				BuildUnityObjectAnnotatorSingleton.AddObjectAndID(component, objId2);
				JsonData jsonData3 = jsonData2[i]["props"];
				for (int j = 0; j < jsonData3.Count; j++)
				{
					JsonData jsonData4 = jsonData3[j];
					string text2 = (string)jsonData4["name"];
					string text3 = (string)jsonData4["type"];
					object obj2 = null;
					AbstractPropertyReader abstractPropertyReader = null;
					try
					{
						abstractPropertyReader = ReaderSerializerFactory.GetPropertyReader(text3, jsonData4);
					}
					catch (Exception ex)
					{
						list4.Add(ex.ToString());
					}
					if (abstractPropertyReader != null)
					{
						obj2 = abstractPropertyReader.ReadValueObject();
						FieldInfo field = type.GetField(text2);
						if (field != null)
						{
							if (abstractPropertyReader is UnityObjectReferencePropertyReader && obj2 != null)
							{
								LinkActionArguments linkActionArguments = new LinkActionArguments();
								linkActionArguments.actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_FIELD;
								linkActionArguments.instanceObject = component;
								linkActionArguments.fieldInfo = field;
								linkActionArguments.refObjectId = (int)obj2;
								BuildUnityObjectAnnotatorSingleton.AddLinkAction(linkActionArguments);
								field.SetValue(component, null);
							}
							else if (allowAllAttributres || AllowFieldInfo(field.GetCustomAttributes(true)))
							{
								field.SetValue(component, obj2);
							}
							continue;
						}
						PropertyInfo property = type.GetProperty(text2);
						if (property != null)
						{
							if (allowAllAttributres || AllowFieldInfo(property.GetCustomAttributes(true)))
							{
								property.SetValue(component, obj2, null);
							}
						}
						else
						{
							list2.Add(text + "." + text2);
						}
					}
					else
					{
						list3.Add(text3);
					}
				}
			}
			if (list.Count > 0 || list2.Count > 0 || list3.Count > 0)
			{
				DeserializationException ex2 = new DeserializationException();
				ex2.MissingFields = list2;
				ex2.MissingComponents = list;
				ex2.MissingReaders = list3;
				ex2.MissingTypes = list4;
				Debug.LogError(ex2.ToString());
			}
			JsonData jsonData5 = jsonData["children"];
			Dictionary<string, GameObject> dictionary = null;
			for (int k = 0; k < jsonData5.Count; k++)
			{
				JsonData jsonData6 = jsonData5[k];
				string text4 = (string)jsonData6["type"];
				bool flag = jsonData6.ContainsKey("childID");
				if (!(text4 == "UnityEngine.GameObject"))
				{
					continue;
				}
				if (flag)
				{
					int index = (int)jsonData6["childID"];
					Transform child = gameObject.transform.GetChild(index);
					if (child != null)
					{
						DeserializeObjectRec(child.gameObject, jsonData6);
					}
					continue;
				}
				if (dictionary == null)
				{
					dictionary = GetChildDict(gameObject.transform);
				}
				string key = (string)jsonData6["prefab"];
				GameObject value;
				if (dictionary.TryGetValue(key, out value))
				{
					DeserializeObjectRec(value, jsonData6);
				}
			}
			if (activeSelf)
			{
				gameObject.SetActive(true);
			}
		}

		private static Dictionary<string, GameObject> GetChildDict(Transform parent)
		{
			Dictionary<string, GameObject> dictionary = new Dictionary<string, GameObject>();
			StringBuilder stringBuilder = new StringBuilder(string.Empty);
			foreach (Transform item in parent)
			{
				if (!(item != null))
				{
					continue;
				}
				GameObject gameObject = item.gameObject;
				if (dictionary.ContainsKey(gameObject.name))
				{
					if (stringBuilder.ToString() == string.Empty)
					{
						Transform transform2 = parent;
						stringBuilder.Append(transform2.name + " - ");
						while (transform2.parent != null)
						{
							transform2 = transform2.parent;
							stringBuilder.Insert(0, transform2.name + " - ");
						}
					}
					DuplicatedChildNameException ex = new DuplicatedChildNameException(gameObject.name, stringBuilder.ToString());
					Debug.LogError(ex.ToString());
				}
				else
				{
					dictionary.Add(gameObject.name, gameObject);
				}
			}
			return dictionary;
		}

		private static object ReadValueObject(JsonData propDef)
		{
			string propType = (string)propDef["type"];
			AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(propType, propDef);
			if (propertyReader != null)
			{
				return propertyReader.ReadValueObject();
			}
			throw new Exception(string.Concat("No reader found for property of type '", propDef["type"], "'"));
		}

		public static Type GetType(string TypeName)
		{
			Type type = Type.GetType(TypeName);
			if (type != null)
			{
				return type;
			}
			Debug.LogError(TypeName);
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			Assembly[] array = assemblies;
			foreach (Assembly assembly in array)
			{
				AssemblyName[] referencedAssemblies = assembly.GetReferencedAssemblies();
				AssemblyName[] array2 = referencedAssemblies;
				foreach (AssemblyName assemblyName in array2)
				{
					try
					{
						Assembly assembly2 = Assembly.Load(assemblyName);
						if (assembly2 != null)
						{
							type = assembly2.GetType(TypeName);
							if (type != null)
							{
								return type;
							}
						}
					}
					catch
					{
						Debug.LogError("Component Helper : Missing assembly for " + assemblyName);
					}
				}
			}
			return null;
		}

		public static bool IsCustomGameObject(UnityEngine.Object obj)
		{
			if (GetComponentsFromObject(obj).Count > 0)
			{
				return true;
			}
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
					if (IsCustomGameObject(gameObject2))
					{
						return true;
					}
				}
			}
			return false;
		}

		private static object GetPropertyValue(Component comp, PropertyInfo pi)
		{
			object value = pi.GetValue(comp, null);
			if (value != null)
			{
				return value;
			}
			return null;
		}
	}
}
