using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	public class AndroidAppEvents : BaseAppEvents
	{
		private class ApplicationLifecycleDelegate : AndroidJavaProxy
		{
			private const string JavaInterface = "android.app.Application$ActivityLifecycleCallbacks";

			private AndroidAppEvents _appEvents;

			private bool WasStopped;

			public ApplicationLifecycleDelegate(AndroidAppEvents appEvents)
				: base("android.app.Application$ActivityLifecycleCallbacks")
			{
				_appEvents = appEvents;
			}

			public void onActivityCreated(AndroidJavaObject activity, AndroidJavaObject savedInstanceState)
			{
			}

			public void onActivityDestroyed(AndroidJavaObject activity)
			{
			}

			public void onActivityPaused(AndroidJavaObject activity)
			{
				_appEvents.OnActivityPaused();
			}

			public void onActivityResumed(AndroidJavaObject activity)
			{
				_appEvents.OnActivityResumed(WasStopped);
				WasStopped = false;
			}

			public void onActivitySaveInstanceState(AndroidJavaObject activity, AndroidJavaObject outState)
			{
			}

			public void onActivityStarted(AndroidJavaObject activity)
			{
			}

			public void onActivityStopped(AndroidJavaObject activity)
			{
				WasStopped = true;
			}
		}

		private class MemoryTrimListener : AndroidJavaProxy
		{
			private const string JavaInterface = "android.content.ComponentCallbacks2";

			private AndroidAppEvents _appEvents;

			private int LevelMemoryComplete;

			public MemoryTrimListener(AndroidAppEvents appEvents)
				: base("android.content.ComponentCallbacks2")
			{
				_appEvents = appEvents;
				LevelMemoryComplete = new AndroidJavaClass("android.content.ComponentCallbacks2").GetStatic<int>("TRIM_MEMORY_COMPLETE");
			}

			public void onConfigurationChanged(AndroidJavaObject newConfig)
			{
			}

			public void onTrimMemory(int level)
			{
				if (level == LevelMemoryComplete)
				{
					_appEvents.OnMemoryWarning();
				}
			}
		}

		private Action _dispatched;

		private void Awake()
		{
			AndroidContext.CurrentApplication.Call("registerActivityLifecycleCallbacks", new ApplicationLifecycleDelegate(this));
			AndroidContext.CurrentActivity.Call("registerComponentCallbacks", new MemoryTrimListener(this));
		}

		private void Start()
		{
			DispatchMainThread(StartDispatched);
		}

		private void StartDispatched()
		{
			UpdateSource();
			OnOpenedFromSource(Source);
		}

		private void UpdateSource()
		{
			string sourceString = AndroidContext.CurrentActivity.Call<string>("collectApplicationSource", new object[0]);
			base.Source = new AppSource(sourceString);
		}

		private void LateUpdate()
		{
			DispatchPending();
		}

		private void OnApplicationPause(bool pause)
		{
			DispatchPending();
		}

		private void DispatchPending()
		{
			if (_dispatched != null)
			{
				_dispatched();
				_dispatched = null;
			}
		}

		private void DispatchMainThread(Action action)
		{
			_dispatched = (Action)Delegate.Combine(_dispatched, action);
		}

		public void OnActivityResumed(bool stopped)
		{
			DispatchMainThread(delegate
			{
				OnActivityResumedDispatched(stopped);
			});
		}

		private void OnActivityResumedDispatched(bool stopped)
		{
			if (stopped)
			{
				OnWasOnBackground();
				UpdateSource();
				OnOpenedFromSource(Source);
			}
			else
			{
				OnWasCovered();
			}
		}

		public void OnActivityPaused()
		{
			DispatchMainThread(OnActivityPausedDispatched);
		}

		private void OnActivityPausedDispatched()
		{
			OnWillGoBackground();
		}

		public void OnMemoryWarning()
		{
			DispatchMainThread(base.OnReceivedMemoryWarning);
		}
	}
}
