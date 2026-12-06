using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SocialPoint.Base
{
	public static class GameObjectExtension
	{
		public static T AddComponentIfNotFound<T>(this GameObject target) where T : Component
		{
			return target.AddComponentIfNotFound<T>(null);
		}

		public static T AddComponentIfNotFound<T>(this GameObject target, Action<T> configurator) where T : Component
		{
			T val = target.GetComponent<T>();
			if (val == null)
			{
				val = target.AddComponent<T>();
			}
			if (configurator != null)
			{
				configurator(val);
			}
			return val;
		}

		public static I GetInterfaceComponent<I>(this GameObject obj) where I : class
		{
			return obj.GetComponent(typeof(I)) as I;
		}

		public static GameObject GetParentWithInterfaceComponent<I>(this GameObject obj) where I : class
		{
			GameObject gameObject = obj;
			while (gameObject != null)
			{
				if (gameObject.GetInterfaceComponent<I>() != null)
				{
					return gameObject;
				}
				if (gameObject.transform.parent == null)
				{
					break;
				}
				gameObject = gameObject.transform.parent.gameObject;
			}
			return null;
		}

		public static I GetParentInterfaceComponent<I>(this GameObject obj) where I : class
		{
			GameObject gameObject = obj;
			while (gameObject != null)
			{
				I interfaceComponent = gameObject.GetInterfaceComponent<I>();
				if (interfaceComponent != null)
				{
					return interfaceComponent;
				}
				if (gameObject.transform.parent == null)
				{
					break;
				}
				gameObject = gameObject.transform.parent.gameObject;
			}
			return (I)null;
		}

		public static GameObject GetParentWithComponent<I>(this GameObject obj) where I : Component
		{
			GameObject gameObject = obj;
			while (gameObject != null)
			{
				if (gameObject.GetComponent<I>() != null)
				{
					return gameObject;
				}
				if (gameObject.transform.parent == null)
				{
					break;
				}
				gameObject = gameObject.transform.parent.gameObject;
			}
			return null;
		}

		public static List<I> GetInterfaceComponentsInChildren<I>(this GameObject obj) where I : class
		{
			MonoBehaviour[] componentsInChildren = obj.GetComponentsInChildren<MonoBehaviour>();
			List<I> list = new List<I>();
			for (int i = 0; i < componentsInChildren.Count(); i++)
			{
				MonoBehaviour monoBehaviour = componentsInChildren.ElementAt(i);
				I val = monoBehaviour.GetComponent(typeof(I)) as I;
				if (val != null)
				{
					list.Add(val);
				}
			}
			return list;
		}

		public static List<I> FindObjectsOfInterface<I>() where I : class
		{
			MonoBehaviour[] source = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>();
			List<I> list = new List<I>();
			for (int i = 0; i < source.Count(); i++)
			{
				MonoBehaviour monoBehaviour = source.ElementAt(i);
				I val = monoBehaviour.GetComponent(typeof(I)) as I;
				if (val != null)
				{
					list.Add(val);
				}
			}
			return list;
		}

		public static T GetSafeComponent<T>(this GameObject obj) where T : MonoBehaviour
		{
			T component = obj.GetComponent<T>();
			if (component == null)
			{
				Debug.LogError(string.Concat("Expected to find component of type ", typeof(T), " but found none"), obj);
			}
			return component;
		}

		public static void SetRecursiveActive(this GameObject obj, bool active)
		{
			obj.SetActive(active);
			for (int i = 0; i < obj.transform.childCount; i++)
			{
				Transform child = obj.transform.GetChild(i);
				child.gameObject.SetRecursiveActive(active);
			}
		}

		public static void SetRecursiveColliderActive(this GameObject obj, bool active)
		{
			BoxCollider component = obj.transform.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.enabled = active;
			}
			for (int i = 0; i < obj.transform.childCount; i++)
			{
				Transform child = obj.transform.GetChild(i);
				child.gameObject.SetRecursiveColliderActive(active);
			}
		}

		public static void GetObjectsOfTypeRecursiveUp<I>(this GameObject obj, List<I> outList) where I : class
		{
			if (!(obj == null))
			{
				I val = obj.GetComponent(typeof(I)) as I;
				if (val != null)
				{
					outList.Add(val);
				}
				if (obj.transform.parent != null)
				{
					obj.transform.parent.gameObject.GetObjectsOfTypeRecursiveUp(outList);
				}
			}
		}

		public static I GetObjectOfTypeRecursiveUp<I>(this GameObject obj) where I : class
		{
			if (obj == null)
			{
				return (I)null;
			}
			I val = obj.GetComponent(typeof(I)) as I;
			if (val != null)
			{
				return val;
			}
			if (obj.transform.parent != null)
			{
				return obj.transform.parent.gameObject.GetObjectOfTypeRecursiveUp<I>();
			}
			return val;
		}

		public static void GetObjectsOfTypeRecursiveDown<I>(this GameObject obj, List<I> outList) where I : class
		{
			I val = obj.GetComponent(typeof(I)) as I;
			if (val != null)
			{
				outList.Add(val);
			}
			for (int i = 0; i < obj.transform.childCount; i++)
			{
				Transform child = obj.transform.GetChild(i);
				child.gameObject.GetObjectsOfTypeRecursiveDown(outList);
			}
		}

		public static I GetObjectOfTypeRecursiveDown<I>(this GameObject obj) where I : class
		{
			I val = obj.GetComponent(typeof(I)) as I;
			if (val != null)
			{
				return val;
			}
			for (int i = 0; i < obj.transform.childCount; i++)
			{
				Transform child = obj.transform.GetChild(i);
				val = child.gameObject.GetObjectOfTypeRecursiveDown<I>();
				if (val != null)
				{
					break;
				}
			}
			return val;
		}

		public static GameObject GetChildRecursive(this GameObject gameObject, string name)
		{
			Component[] componentsInChildren = gameObject.transform.GetComponentsInChildren(typeof(Transform), true);
			for (int i = 0; i < componentsInChildren.Count(); i++)
			{
				Transform transform = componentsInChildren[i] as Transform;
				if (transform.name == name)
				{
					return transform.gameObject;
				}
			}
			return null;
		}

		public static void SetLayerRecursively(this GameObject gameObject, int layer)
		{
			gameObject.layer = layer;
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				Transform child = gameObject.transform.GetChild(i);
				child.gameObject.SetLayerRecursively(layer);
			}
		}

		public static string GetFullPath(this GameObject gameObject)
		{
			string text = "/" + gameObject.name;
			while (gameObject.transform.parent != null)
			{
				text = "/" + gameObject.name + text;
				gameObject = gameObject.transform.parent.gameObject;
			}
			return text;
		}
	}
}
