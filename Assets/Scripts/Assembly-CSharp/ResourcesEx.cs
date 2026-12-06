using System;
using UnityEngine;

public static class ResourcesEx
{
	private static bool PrintLoadResource;

	public static T Load<T>(string pathToResource) where T : UnityEngine.Object
	{
		T val = Resources.Load<T>(pathToResource);
		if (PrintLoadResource)
		{
			if (val == null)
			{
				Debug.LogError(string.Format("Could not load a resource of type {0} at path {1}", typeof(T), pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded resource of type {0} at path {1}", typeof(T), pathToResource));
			}
		}
		return val;
	}

	public static UnityEngine.Object Load(string pathToResource)
	{
		UnityEngine.Object obj = Resources.Load(pathToResource);
		if (PrintLoadResource)
		{
			if (obj == null)
			{
				Debug.LogError(string.Format("Could not load a resource at path {0}", pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded resource of at path {0}", pathToResource));
			}
		}
		return obj;
	}

	public static UnityEngine.Object Load(string pathToResource, Type systemTypeInstance)
	{
		UnityEngine.Object obj = Resources.Load(pathToResource, systemTypeInstance);
		if (PrintLoadResource)
		{
			if (obj == null)
			{
				Debug.LogError(string.Format("Could not load a resource of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded resource of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
		}
		return obj;
	}

	public static UnityEngine.Object[] LoadAll(string pathToResource)
	{
		UnityEngine.Object[] array = Resources.LoadAll(pathToResource);
		if (PrintLoadResource)
		{
			if (array == null)
			{
				Debug.LogError(string.Format("Could not load all resources at path {0}", pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded all resources at path {0}", pathToResource));
			}
		}
		return array;
	}

	public static UnityEngine.Object[] LoadAll(string pathToResource, Type systemTypeInstance)
	{
		UnityEngine.Object[] array = Resources.LoadAll(pathToResource, systemTypeInstance);
		if (PrintLoadResource)
		{
			if (array == null)
			{
				Debug.LogError(string.Format("Could not load all resources of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded all resources of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
		}
		return array;
	}
}
