using System;

namespace SocialPoint.AppEvents
{
	public interface IAppEvents : IDisposable
	{
		AppSource Source { get; }

		event Action WasOnBackground;

		event Action WasCovered;

		event Action ReceivedMemoryWarning;

		event Action<AppSource> OpenedFromSource;

		event Action ApplicationQuit;

		event Action<int> LevelWasLoaded;

		void RegisterWillGoBackground(int priority, Action action);

		void UnregisterWillGoBackground(Action action);

		void RegisterGameWasLoaded(int priority, Action action);

		void UnregisterGameWasLoaded(Action action);

		void RegisterMainTutorialFinished(int priority, Action action);

		void UnregisterMainTutorialFinished(Action action);

		void TriggerMemoryWarning();

		void TriggerWillGoBackground();

		void TriggerGameWasLoaded();

		void TriggerApplicationQuit();

		void TriggerMainTutorialFinished();
	}
}
