using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static T _instance;

		[Header("Debug")]
		public bool PrintTrace;

		public static bool IsAwakened { get; private set; }

		public static bool IsStarted { get; private set; }

		public static bool IsDestroyed { get; private set; }

		public static T Instance
		{
			get
			{
				if (_instance == null)
				{
					if (IsDestroyed)
					{
						return (T)null;
					}
					_instance = FindExistingInstance() ?? CreateNewInstance();
				}
				return _instance;
			}
		}

		private static T FindExistingInstance()
		{
			T[] array = UnityEngine.Object.FindObjectsOfType<T>();
			if (array == null || array.Length == 0)
			{
				return (T)null;
			}
			return array[0];
		}

		private static T CreateNewInstance()
		{
			GameObject gameObject = new GameObject("__" + typeof(T).Name + " (Singleton)");
			return gameObject.AddComponent<T>();
		}

		protected virtual void SingletonAwakened()
		{
		}

		protected virtual void SingletonStarted()
		{
		}

		protected virtual void SingletonDestroyed()
		{
		}

		protected virtual void NotifyInstanceRepeated()
		{
			UnityEngine.Object.Destroy(GetComponent<T>());
		}

		private void Awake()
		{
			T component = GetComponent<T>();
			if (_instance == null)
			{
				_instance = component;
				UnityEngine.Object.DontDestroyOnLoad(_instance.gameObject);
			}
			else if (component != _instance)
			{
				PrintWarn(string.Format("Found a duplicated instance of a Singleton with type {0} in the GameObject {1} that will be ignored", GetType(), base.gameObject.name));
				NotifyInstanceRepeated();
				return;
			}
			if (!IsAwakened)
			{
				PrintLog(string.Format("Awake() Singleton with type {0} in the GameObject {1}", GetType(), base.gameObject.name));
				SingletonAwakened();
				IsAwakened = true;
			}
		}

		private void Start()
		{
			if (!IsStarted)
			{
				PrintLog(string.Format("Start() Singleton with type {0} in the GameObject {1}", GetType(), base.gameObject.name));
				SingletonStarted();
				IsStarted = true;
			}
		}

		private void OnDestroy()
		{
			if (!(this != _instance))
			{
				IsDestroyed = true;
				PrintLog(string.Format("Destroy() Singleton with type {0} in the GameObject {1}", GetType(), base.gameObject.name));
				SingletonDestroyed();
			}
		}

		protected void PrintLog(string str, params object[] args)
		{
			Print(Debug.Log, PrintTrace, str, args);
		}

		protected void PrintWarn(string str, params object[] args)
		{
			Print(Debug.LogWarning, PrintTrace, str, args);
		}

		protected void PrintError(string str, params object[] args)
		{
			Print(Debug.LogError, true, str, args);
		}

		private void Print(Action<string> call, bool doPrint, string str, params object[] args)
		{
			if (doPrint)
			{
				call(string.Format("<b>[{0}][{1}] {2} </b>", Time.frameCount, GetType().Name.ToUpper(), string.Format(str, args)));
			}
		}
	}
}
