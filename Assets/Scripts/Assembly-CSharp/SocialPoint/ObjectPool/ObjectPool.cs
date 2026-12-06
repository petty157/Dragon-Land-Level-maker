using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.ObjectPool
{
	public sealed class ObjectPool : MonoBehaviour
	{
		public enum StartupPoolModeEnum
		{
			Awake = 0,
			Start = 1,
			CallManually = 2
		}

		[Serializable]
		public class StartupPool
		{
			public int size;

			public GameObject prefab;
		}

		public StartupPoolModeEnum StartupPoolMode;

		public StartupPool[] StartupPools;

		private static ObjectPool _instance;

		private static List<GameObject> _recycleList = new List<GameObject>();

		private Dictionary<GameObject, List<GameObject>> _pooledObjects = new Dictionary<GameObject, List<GameObject>>();

		private Dictionary<GameObject, GameObject> _spawnedObjects = new Dictionary<GameObject, GameObject>();

		private HashSet<GameObject> _nonPulledPrefabs = new HashSet<GameObject>();

		private bool startupPoolsCreated;

		public static ObjectPool Instance
		{
			get
			{
				if (_instance != null)
				{
					return _instance;
				}
				_instance = UnityEngine.Object.FindObjectOfType<ObjectPool>();
				if (_instance != null)
				{
					return _instance;
				}
				GameObject gameObject = new GameObject("ObjectPool");
				_instance = gameObject.AddComponent<ObjectPool>();
				return _instance;
			}
		}

		private void Awake()
		{
			_instance = this;
			if (StartupPoolMode == StartupPoolModeEnum.Awake)
			{
				CreateStartupPools();
			}
		}

		private void Start()
		{
			if (StartupPoolMode == StartupPoolModeEnum.Start)
			{
				CreateStartupPools();
			}
		}

		public static void CreateStartupPools()
		{
			if (Instance.startupPoolsCreated)
			{
				return;
			}
			Instance.startupPoolsCreated = true;
			StartupPool[] startupPools = Instance.StartupPools;
			if (startupPools != null && startupPools.Length > 0)
			{
				for (int i = 0; i < startupPools.Length; i++)
				{
					CreatePool(startupPools[i].prefab, startupPools[i].size);
				}
			}
		}

		public static void CreatePool<T>(T prefab, int initialPoolSize) where T : Component
		{
			CreatePool(prefab.gameObject, initialPoolSize);
		}

		public static void CreatePool(GameObject prefab, int initialPoolSize)
		{
			if (!(prefab == null) && initialPoolSize != 0 && !Instance._pooledObjects.ContainsKey(prefab))
			{
				List<GameObject> list = new List<GameObject>();
				Instance._pooledObjects.Add(prefab, list);
				bool activeSelf = prefab.activeSelf;
				prefab.SetActive(false);
				Transform transform = new GameObject().transform;
				transform.parent = _instance.transform;
				transform.name = "Pool_" + prefab.name;
				while (list.Count < initialPoolSize)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
					SetupTransform(transform, Vector3.zero, Quaternion.identity, gameObject);
					list.Add(gameObject);
				}
				prefab.SetActive(activeSelf);
			}
		}

		public static T Spawn<T>(T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component
		{
			return Spawn(prefab.gameObject, parent, position, rotation).GetComponent<T>();
		}

		public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
		{
			return Spawn(prefab.gameObject, null, position, rotation).GetComponent<T>();
		}

		public static T Spawn<T>(T prefab, Transform parent, Vector3 position) where T : Component
		{
			return Spawn(prefab.gameObject, parent, position, Quaternion.identity).GetComponent<T>();
		}

		public static T Spawn<T>(T prefab, Vector3 position) where T : Component
		{
			return Spawn(prefab.gameObject, null, position, Quaternion.identity).GetComponent<T>();
		}

		public static T Spawn<T>(T prefab, Transform parent) where T : Component
		{
			return Spawn(prefab.gameObject, parent, Vector3.zero, Quaternion.identity).GetComponent<T>();
		}

		public static T Spawn<T>(T prefab) where T : Component
		{
			return Spawn(prefab.gameObject, null, Vector3.zero, Quaternion.identity).GetComponent<T>();
		}

		public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
		{
			if (!prefab)
			{
				return null;
			}
			List<GameObject> value;
			if (Instance._pooledObjects.TryGetValue(prefab, out value))
			{
				GameObject gameObject = null;
				if (value.Count > 0)
				{
					while (gameObject == null && value.Count > 0)
					{
						gameObject = value[0];
						value.RemoveAt(0);
					}
				}
				return CreateObject(prefab, parent, position, rotation, gameObject, true);
			}
			LogWarningSpawningPrefabNotInPool(prefab);
			return CreateObject(prefab, parent, position, rotation, null, false);
		}

		private static GameObject CreateObject(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation, GameObject obj, bool addToSpawnedObjects)
		{
			if (obj == null)
			{
				obj = UnityEngine.Object.Instantiate(prefab);
			}
			SetupTransform(parent, position, rotation, obj);
			SetupParticleSystems(obj);
			if (addToSpawnedObjects)
			{
				Instance._spawnedObjects.Add(obj, prefab);
			}
			return obj;
		}

		private static void SetupTransform(Transform parent, Vector3 position, Quaternion rotation, GameObject obj)
		{
			obj.transform.parent = parent;
			obj.transform.localPosition = position;
			obj.transform.localRotation = rotation;
		}

		private static void SetupParticleSystems(GameObject obj)
		{
			ParticleSystem[] componentsInChildren = obj.GetComponentsInChildren<ParticleSystem>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Stop();
				componentsInChildren[i].enableEmission = false;
			}
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].Play();
				componentsInChildren[j].enableEmission = true;
			}
			obj.SetActive(false);
			obj.SetActive(true);
		}

		private static void LogWarningSpawningPrefabNotInPool(GameObject nonPooledPrefab)
		{
			if (!Instance._nonPulledPrefabs.Contains(nonPooledPrefab))
			{
				Instance._nonPulledPrefabs.Add(nonPooledPrefab);
			}
		}

		public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position)
		{
			return Spawn(prefab, parent, position, Quaternion.identity);
		}

		public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
		{
			return Spawn(prefab, null, position, rotation);
		}

		public static GameObject Spawn(GameObject prefab, Transform parent)
		{
			return Spawn(prefab, parent, Vector3.zero, Quaternion.identity);
		}

		public static GameObject Spawn(GameObject prefab, Vector3 position)
		{
			return Spawn(prefab, null, position, Quaternion.identity);
		}

		public static GameObject Spawn(GameObject prefab)
		{
			return Spawn(prefab, null, Vector3.zero, Quaternion.identity);
		}

		public static void Recycle<T>(T obj) where T : Component
		{
			Recycle(obj.gameObject);
		}

		public static void Recycle(GameObject obj)
		{
			if ((bool)Instance)
			{
				GameObject value;
				if (Instance._spawnedObjects.TryGetValue(obj, out value))
				{
					Recycle(obj, value);
				}
				else
				{
					UnityEngine.Object.Destroy(obj);
				}
			}
		}

		private static void Recycle(GameObject obj, GameObject prefab)
		{
			Instance._pooledObjects[prefab].Add(obj);
			Instance._spawnedObjects.Remove(obj);
			Transform transform = Instance.gameObject.transform.Find("Pool_" + prefab.name).transform;
			if ((bool)obj)
			{
				SetupTransform((!transform) ? _instance.transform : transform, Vector3.zero, Quaternion.identity, obj);
				obj.SetActive(false);
			}
		}

		public static void RecycleAll<T>(T prefab) where T : Component
		{
			RecycleAll(prefab.gameObject);
		}

		public static void RecycleAll(GameObject prefab)
		{
			foreach (KeyValuePair<GameObject, GameObject> spawnedObject in Instance._spawnedObjects)
			{
				if (spawnedObject.Value == prefab)
				{
					_recycleList.Add(spawnedObject.Key);
				}
			}
			for (int i = 0; i < _recycleList.Count; i++)
			{
				Recycle(_recycleList[i]);
			}
			_recycleList.Clear();
		}

		public static void RecycleAll()
		{
			_recycleList.AddRange(Instance._spawnedObjects.Keys);
			for (int i = 0; i < _recycleList.Count; i++)
			{
				Recycle(_recycleList[i]);
			}
			_recycleList.Clear();
		}

		public static bool IsSpawned(GameObject obj)
		{
			return Instance._spawnedObjects.ContainsKey(obj);
		}

		public static int CountPooled<T>(T prefab) where T : Component
		{
			return CountPooled(prefab.gameObject);
		}

		public static int CountPooled(GameObject prefab)
		{
			List<GameObject> value;
			if (Instance._pooledObjects.TryGetValue(prefab, out value))
			{
				return value.Count;
			}
			return 0;
		}

		public static int CountSpawned<T>(T prefab) where T : Component
		{
			return CountSpawned(prefab.gameObject);
		}

		public static int CountSpawned(GameObject prefab)
		{
			int num = 0;
			foreach (GameObject value in Instance._spawnedObjects.Values)
			{
				if (prefab == value)
				{
					num++;
				}
			}
			return num;
		}

		public static int CountAllPooled()
		{
			int num = 0;
			foreach (List<GameObject> value in Instance._pooledObjects.Values)
			{
				num += value.Count;
			}
			return num;
		}

		public static List<GameObject> GetPooled(GameObject prefab, List<GameObject> list, bool appendList)
		{
			if (list == null)
			{
				list = new List<GameObject>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			List<GameObject> value;
			if (Instance._pooledObjects.TryGetValue(prefab, out value))
			{
				list.AddRange(value);
			}
			return list;
		}

		public static List<T> GetPooled<T>(T prefab, List<T> list, bool appendList) where T : Component
		{
			if (list == null)
			{
				list = new List<T>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			List<GameObject> value;
			if (Instance._pooledObjects.TryGetValue(prefab.gameObject, out value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					list.Add(value[i].GetComponent<T>());
				}
			}
			return list;
		}

		public static List<GameObject> GetSpawned(GameObject prefab, List<GameObject> list, bool appendList)
		{
			if (list == null)
			{
				list = new List<GameObject>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			foreach (KeyValuePair<GameObject, GameObject> spawnedObject in Instance._spawnedObjects)
			{
				if (spawnedObject.Value == prefab)
				{
					list.Add(spawnedObject.Key);
				}
			}
			return list;
		}

		public static List<T> GetSpawned<T>(T prefab, List<T> list, bool appendList) where T : Component
		{
			if (list == null)
			{
				list = new List<T>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			GameObject gameObject = prefab.gameObject;
			foreach (KeyValuePair<GameObject, GameObject> spawnedObject in Instance._spawnedObjects)
			{
				if (spawnedObject.Value == gameObject)
				{
					list.Add(spawnedObject.Key.GetComponent<T>());
				}
			}
			return list;
		}

		public static void DestroyPooled(GameObject prefab)
		{
			List<GameObject> value;
			if (Instance._pooledObjects.TryGetValue(prefab, out value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					UnityEngine.Object.Destroy(value[i]);
				}
				value.Clear();
			}
		}

		public static void DestroyPooled<T>(T prefab) where T : Component
		{
			DestroyPooled(prefab.gameObject);
		}

		public static void DestroyAll(GameObject prefab)
		{
			RecycleAll(prefab);
			DestroyPooled(prefab);
		}

		public static void DestroyAll<T>(T prefab) where T : Component
		{
			DestroyAll(prefab.gameObject);
		}
	}
}
