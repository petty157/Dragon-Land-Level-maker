using System;
using UnityEngine;

namespace SocialPoint.Base
{
	public static class UnityObjectExtensions
	{
		public static T GetComponentBreakIfNull<T>(this GameObject datGameObject) where T : Component
		{
			return datGameObject.GetComponent<T>().BreakIfNull("This GameObject requires a component of type " + typeof(T).Name);
		}

		public static T Instantiate<T>(this T datGameObject, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
		{
			return UnityEngine.Object.Instantiate(datGameObject, position, rotation) as T;
		}

		public static T InstantiateWithName<T>(this T datGameObject, string name) where T : UnityEngine.Object
		{
			T result = datGameObject.Instantiate();
			result.name = name;
			return result;
		}

		public static T InstantiateWithName<T>(this T datGameObject, string name, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
		{
			T result = datGameObject.Instantiate(position, rotation);
			result.name = name;
			return result;
		}

		public static T Instantiate<T>(this T datGameObject) where T : UnityEngine.Object
		{
			return (T)UnityEngine.Object.Instantiate(datGameObject);
		}

		public static T Copy<T>(this T datGameObject) where T : UnityEngine.Object
		{
			return datGameObject.InstantiateWithName(datGameObject.name);
		}

		public static GameObject AddAsChild(this GameObject parentGameObject, GameObject childGameObject)
		{
			childGameObject.transform.parent = parentGameObject.transform;
			return childGameObject;
		}

		public static GameObject AddAsChildRelative(this GameObject parentGameObject, GameObject childGameObject)
		{
			parentGameObject.AddAsChild(childGameObject);
			childGameObject.transform.localPosition = childGameObject.transform.position;
			childGameObject.transform.localRotation = childGameObject.transform.rotation;
			return childGameObject;
		}

		public static GameObject FindOrCreateChildGameObject(this GameObject datGameObject, string name)
		{
			GameObject gameObject = datGameObject.GetChildRecursive(name);
			if (gameObject == null)
			{
				gameObject = new GameObject();
				datGameObject.AddAsChild(gameObject);
				gameObject.name = name;
			}
			return gameObject;
		}

		public static T BreakIfNull<T>(this T datGameObject, string optionalMessage = null, params object[] formatArgs) where T : class
		{
			if (datGameObject == null)
			{
				Debug.LogError(string.Format("[ERROR] [{0}] object [{1}] is null{2}", Time.frameCount, typeof(T), (optionalMessage != null) ? (" --> " + string.Format(optionalMessage, formatArgs)) : string.Empty));
				Debug.Break();
			}
			return datGameObject;
		}

		public static T LogIfNull<T>(this T datGameObject, string optionalMessage = null, params object[] formatArgs) where T : class
		{
			if (datGameObject == null)
			{
				Debug.LogWarning(string.Format("[ERROR] [{0}] object [{1}] is null{2}", Time.frameCount, typeof(T), (optionalMessage != null) ? (" --> " + string.Format(optionalMessage, formatArgs)) : string.Empty));
			}
			return datGameObject;
		}

		public static void Destroy(this UnityEngine.Object datGameObject)
		{
			datGameObject.DestroyAfterThisSeconds(0f);
		}

		public static void DestroyAfterThisSeconds(this UnityEngine.Object datGameObject, float delaySeconds)
		{
			if (!(datGameObject == null))
			{
				UnityEngine.Object.Destroy(datGameObject, delaySeconds);
			}
		}

		public static void NukeItFromOrbit(this UnityEngine.Object datGameObject)
		{
			if (Application.isEditor)
			{
				UnityEngine.Object.DestroyImmediate(datGameObject, false);
				return;
			}
			throw new Exception("This method calls GameObject.DestroyInmediate, which should only be used in Editor scripts.");
		}
	}
}
