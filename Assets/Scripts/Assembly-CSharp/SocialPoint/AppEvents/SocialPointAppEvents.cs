using System;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	public class SocialPointAppEvents : IDisposable, IAppEvents
	{
		private const string GameObjectName = "SocialPointAppEvents";

		private BaseAppEvents _appEvents;

		public AppSource Source
		{
			get
			{
				if (_appEvents == null)
				{
					return null;
				}
				return _appEvents.Source;
			}
		}

		public event Action WasOnBackground
		{
			add
			{
				if (!(_appEvents == null))
				{
					_appEvents.WasOnBackground += value;
				}
			}
			remove
			{
				if (!(_appEvents == null))
				{
					_appEvents.WasOnBackground -= value;
				}
			}
		}

		public event Action WasCovered
		{
			add
			{
				if (!(_appEvents == null))
				{
					_appEvents.WasCovered += value;
				}
			}
			remove
			{
				if (!(_appEvents == null))
				{
					_appEvents.WasOnBackground -= value;
				}
			}
		}

		public event Action ReceivedMemoryWarning
		{
			add
			{
				if (!(_appEvents == null))
				{
					_appEvents.ReceivedMemoryWarning += value;
				}
			}
			remove
			{
				if (!(_appEvents == null))
				{
					_appEvents.ReceivedMemoryWarning -= value;
				}
			}
		}

		public event Action<AppSource> OpenedFromSource
		{
			add
			{
				if (!(_appEvents == null))
				{
					_appEvents.OpenedFromSource += value;
				}
			}
			remove
			{
				if (!(_appEvents == null))
				{
					_appEvents.OpenedFromSource -= value;
				}
			}
		}

		public event Action ApplicationQuit
		{
			add
			{
				if (!(_appEvents == null))
				{
					_appEvents.ApplicationQuit += value;
				}
			}
			remove
			{
				if (!(_appEvents == null))
				{
					_appEvents.ApplicationQuit -= value;
				}
			}
		}

		public event Action<int> LevelWasLoaded
		{
			add
			{
				if (!(_appEvents == null))
				{
					_appEvents.LevelWasLoaded += value;
				}
			}
			remove
			{
				if (!(_appEvents == null))
				{
					_appEvents.LevelWasLoaded -= value;
				}
			}
		}

		public SocialPointAppEvents(MonoBehaviour behaviour = null)
		{
			if (behaviour != null)
			{
				Setup(behaviour.gameObject);
			}
			else
			{
				Setup(null);
			}
		}

		public void Dispose()
		{
			DestroyAppEvents();
		}

		private void Setup(GameObject go)
		{
			if (go == null)
			{
				go = new GameObject();
				go.name = "SocialPointAppEvents";
				if (Application.isPlaying)
					UnityEngine.Object.DontDestroyOnLoad(go);
			}
			DestroyAppEvents();
#if UNITY_EDITOR || UNITY_STANDALONE
			_appEvents = go.AddComponent<UnityAppEvents>();
#else
			_appEvents = go.AddComponent<AndroidAppEvents>();
#endif
		}

		private void DestroyAppEvents()
		{
			if (_appEvents != null)
			{
				UnityEngine.Object.Destroy(_appEvents);
				_appEvents = null;
			}
		}

		public void TriggerMemoryWarning()
		{
			if (!(_appEvents == null))
			{
				_appEvents.TriggerMemoryWarning();
			}
		}

		public void TriggerWillGoBackground()
		{
			if (!(_appEvents == null))
			{
				_appEvents.TriggerWillGoBackground();
			}
		}

		public void TriggerGameWasLoaded()
		{
			if (!(_appEvents == null))
			{
				_appEvents.TriggerGameWasLoaded();
			}
		}

		public void TriggerMainTutorialFinished()
		{
			if (!(_appEvents == null))
			{
				_appEvents.TriggerMainTutorialFinished();
			}
		}

		public void TriggerApplicationQuit()
		{
			if (!(_appEvents == null))
			{
				_appEvents.TriggerApplicationQuit();
			}
		}

		public void RegisterWillGoBackground(int priority, Action action)
		{
			if (!(_appEvents == null))
			{
				_appEvents.RegisterWillGoBackground(priority, action);
			}
		}

		public void UnregisterWillGoBackground(Action action)
		{
			if (!(_appEvents == null))
			{
				_appEvents.UnregisterWillGoBackground(action);
			}
		}

		public void RegisterGameWasLoaded(int priority, Action action)
		{
			if (!(_appEvents == null))
			{
				_appEvents.RegisterGameWasLoaded(priority, action);
			}
		}

		public void UnregisterGameWasLoaded(Action action)
		{
			if (!(_appEvents == null))
			{
				_appEvents.UnregisterGameWasLoaded(action);
			}
		}

		public void RegisterMainTutorialFinished(int priority, Action action)
		{
			if (!(_appEvents == null))
			{
				_appEvents.RegisterMainTutorialFinished(priority, action);
			}
		}

		public void UnregisterMainTutorialFinished(Action action)
		{
			if (!(_appEvents == null))
			{
				_appEvents.UnregisterMainTutorialFinished(action);
			}
		}
	}
}
