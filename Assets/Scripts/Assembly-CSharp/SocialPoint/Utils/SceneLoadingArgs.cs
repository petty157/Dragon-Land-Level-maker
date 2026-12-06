using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	public class SceneLoadingArgs : EventArgs
	{
		private long _startTime;

		private long _endTime;

		private static int NextId = 1;

		private int _id;

		private Action<SceneLoadingArgs> _loadSceneStepCallback;

		private AsyncOperation _asyncOp;

		public string SceneName { get; private set; }

		public bool IsSceneLoadedAdditive { get; private set; }

		public bool IsSceneLoadedAsync { get; private set; }

		public float LoadingProgress { get; private set; }

		public bool IsSceneLoaded { get; private set; }

		public bool IsSceneActivated { get; private set; }

		public bool IsSceneActivatedOnLoad
		{
			get
			{
				return _asyncOp == null || _asyncOp.allowSceneActivation;
			}
		}

		public long ElapsedMsecs
		{
			get
			{
				if (IsSceneLoaded)
				{
					return _endTime - _startTime;
				}
				return DateTime.Now.Ticks / 10000 - _startTime;
			}
		}

		public long EndTime
		{
			get
			{
				return (!IsSceneLoaded) ? 0 : _endTime;
			}
		}

		public SceneLoadingArgs(string sceneName, bool loadAdditive, bool loadAsync, Action<SceneLoadingArgs> loadSceneStepCallback)
		{
			if (string.IsNullOrEmpty(sceneName))
			{
				throw new ArgumentNullException("sceneName");
			}
			_id = NextId++;
			_startTime = DateTime.Now.Ticks / 10000;
			_loadSceneStepCallback = loadSceneStepCallback;
			SceneName = sceneName;
			IsSceneLoadedAdditive = loadAdditive;
			IsSceneLoadedAsync = loadAsync;
		}

		internal void SaveAsyncOperationReference(AsyncOperation asyncOp)
		{
			_asyncOp = asyncOp;
		}

		public void ActivateScene()
		{
			if (_asyncOp != null)
			{
				_asyncOp.allowSceneActivation = true;
			}
		}

		internal void NotifySceneLoadingProgress(float progress)
		{
			if (IsSceneLoaded)
			{
				throw new Exception("Scene load finished, Progress update not allowed");
			}
			LoadingProgress = progress;
			if (_loadSceneStepCallback != null)
			{
				_loadSceneStepCallback(this);
			}
		}

		internal void NotifySceneLoaded()
		{
			IsSceneLoaded = true;
			LoadingProgress = 1f;
			if (_loadSceneStepCallback != null)
			{
				_loadSceneStepCallback(this);
			}
		}

		internal void NotifySceneLoadedAndActive()
		{
			if (!IsSceneLoaded)
			{
				IsSceneLoaded = true;
				IsSceneActivated = true;
				LoadingProgress = 1f;
				_endTime = DateTime.Now.Ticks / 10000;
				_asyncOp = null;
				if (_loadSceneStepCallback != null)
				{
					_loadSceneStepCallback(this);
				}
			}
		}

		public override string ToString()
		{
			return string.Format("Scene \"{0}\"{1}{2} Id:{3}", SceneName, (!IsSceneLoadedAdditive) ? string.Empty : " Additive", (!IsSceneLoadedAsync) ? string.Empty : " Async", _id);
		}
	}
}
