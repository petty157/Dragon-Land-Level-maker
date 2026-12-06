using System;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	public abstract class BaseAppEvents : MonoBehaviour, IDisposable, IAppEvents
	{
		private PriorityAction _willGoBackground = new PriorityAction();

		private PriorityAction _gameWasLoaded = new PriorityAction();

		private PriorityAction _mainTutorialFinished = new PriorityAction();

		public AppSource Source { get; protected set; }

		public event Action WasOnBackground;

		public event Action WasCovered;

		public event Action ReceivedMemoryWarning;

		public event Action<AppSource> OpenedFromSource;

		public event Action ApplicationQuit;

		public event Action<int> LevelWasLoaded;

		public void Dispose()
		{
			this.WasOnBackground = null;
			this.WasCovered = null;
			this.ReceivedMemoryWarning = null;
			this.OpenedFromSource = null;
			this.ApplicationQuit = null;
			this.LevelWasLoaded = null;
		}

		public void TriggerMemoryWarning()
		{
			OnReceivedMemoryWarning();
		}

		public void TriggerWillGoBackground()
		{
			OnWillGoBackground();
		}

		public void TriggerGameWasLoaded()
		{
			OnGameWasLoaded();
		}

		public void TriggerMainTutorialFinished()
		{
			OnMainTutorialFinished();
		}

		public void TriggerApplicationQuit()
		{
			OnApplicationQuit();
		}

		public void RegisterWillGoBackground(int priority, Action action)
		{
			_willGoBackground.Add(priority, action);
		}

		public void UnregisterWillGoBackground(Action action)
		{
			_willGoBackground.Remove(action);
		}

		protected void OnWillGoBackground()
		{
			_willGoBackground.Run();
		}

		public void RegisterGameWasLoaded(int priority, Action action)
		{
			_gameWasLoaded.Add(priority, action);
		}

		public void UnregisterGameWasLoaded(Action action)
		{
			_gameWasLoaded.Remove(action);
		}

		public void RegisterMainTutorialFinished(int priority, Action action)
		{
			_mainTutorialFinished.Add(priority, action);
		}

		public void UnregisterMainTutorialFinished(Action action)
		{
			_mainTutorialFinished.Remove(action);
		}

		protected void OnGameWasLoaded()
		{
			_gameWasLoaded.Run();
		}

		protected void OnMainTutorialFinished()
		{
			_mainTutorialFinished.Run();
		}

		protected void OnWasOnBackground()
		{
			Action wasOnBackground = this.WasOnBackground;
			if (wasOnBackground != null)
			{
				wasOnBackground();
			}
		}

		protected void OnWasCovered()
		{
			Action wasCovered = this.WasCovered;
			if (wasCovered != null)
			{
				wasCovered();
			}
		}

		protected void OnReceivedMemoryWarning()
		{
			Action receivedMemoryWarning = this.ReceivedMemoryWarning;
			if (receivedMemoryWarning != null)
			{
				receivedMemoryWarning();
			}
		}

		protected void OnOpenedFromSource(AppSource source)
		{
			Action<AppSource> openedFromSource = this.OpenedFromSource;
			if (openedFromSource != null)
			{
				openedFromSource(source);
			}
		}

		private void OnApplicationQuit()
		{
			Action applicationQuit = this.ApplicationQuit;
			if (applicationQuit != null)
			{
				applicationQuit();
			}
		}

		private void OnLevelWasLoaded(int level)
		{
			Action<int> levelWasLoaded = this.LevelWasLoaded;
			if (levelWasLoaded != null)
			{
				levelWasLoaded(level);
			}
		}
	}
}
