using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.Utils
{
	public class SceneManager : MonoBehaviourSingleton<SceneManager>
	{
		[Range(0.8f, 1f)]
		public float PercentTriggerSceneLoaded = 0.9f;

		private string _initialSceneName;

		private int _initialSceneIndex;

		private List<string> _loadedScenes = new List<string>();

		private SceneLoadingArgs CurrentlyLoadingSceneArgs { get; set; }

		public string InitialSceneName
		{
			get
			{
				return _initialSceneName;
			}
		}

		public int InitialSceneIndex
		{
			get
			{
				return _initialSceneIndex;
			}
		}

		public bool IsLoadingScene
		{
			get
			{
				return CurrentlyLoadingSceneArgs != null;
			}
		}

		public event EventHandler<SceneLoadingArgs> SceneWillLoad;

		public event EventHandler<SceneLoadingArgs> SceneDidLoad;

		public event EventHandler<SceneLoadingArgs> AsyncSceneLoadingProgress
		{
			add
			{
			}
			remove
			{
			}
		}

		public void AddScene(string sceneName, Action<SceneLoadingArgs> finishedCallback = null)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, true, false, finishedCallback);
			PrintLog("Start {0}", sceneLoadingArgs);
			OnSceneWillLoad(sceneLoadingArgs);
			Application.LoadLevelAdditive(sceneLoadingArgs.SceneName);
			StartCoroutine(WaitOneFrameUntilSceneIsAvailableCO(sceneLoadingArgs));
		}

		public void AddScenes(IList<string> sceneNames, Action<SceneLoadingArgs> finishedCallback = null)
		{
			if (sceneNames.Count > 0)
			{
				int num = 0;
				SceneLoadingArgs sceneLoadingArgs = null;
				do
				{
					sceneLoadingArgs = new SceneLoadingArgs(sceneNames[num], true, false, finishedCallback);
					PrintLog("Start {0}", sceneLoadingArgs);
					OnSceneWillLoad(sceneLoadingArgs);
					Application.LoadLevelAdditive(sceneLoadingArgs.SceneName);
					CurrentlyLoadingSceneArgs = null;
					num++;
				}
				while (num < sceneNames.Count);
				CurrentlyLoadingSceneArgs = sceneLoadingArgs;
				StartCoroutine(WaitOneFrameUntilSceneIsAvailableCO(sceneLoadingArgs));
			}
		}

		public void AddSceneAsync(string sceneName, Action<SceneLoadingArgs> finishedCallback = null)
		{
			AddSceneAsyncInternal(sceneName, true, finishedCallback);
		}

		public void AddSceneAsyncWaitActivation(string sceneName, Action<SceneLoadingArgs> finishedCallback)
		{
			AddSceneAsyncInternal(sceneName, false, finishedCallback);
		}

		public void ChangeSceneTo(string sceneName, Action<SceneLoadingArgs> finishedCallback = null)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, false, false, finishedCallback);
			PrintLog("Start {0}", sceneLoadingArgs);
			OnSceneWillLoad(sceneLoadingArgs);
			Application.LoadLevel(sceneLoadingArgs.SceneName);
			StartCoroutine(WaitOneFrameUntilSceneIsAvailableCO(sceneLoadingArgs));
		}

		public void ChangeSceneToAsync(string sceneName, bool activateOnLoad, Action<SceneLoadingArgs> finishedCallback)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, false, true, finishedCallback);
			PrintLog("Start {0}", sceneLoadingArgs);
			OnSceneWillLoad(sceneLoadingArgs);
			StartCoroutine(LoadLevelAsyncCO(activateOnLoad));
		}

		public bool IsThisSceneLoaded(string sceneName)
		{
			return _loadedScenes.Contains(sceneName);
		}

		protected override void SingletonAwakened()
		{
			_initialSceneName = Application.loadedLevelName;
			_initialSceneIndex = Application.loadedLevel;
			_loadedScenes.Add(_initialSceneName);
			PrintLog("Game started with scene {0}", _initialSceneName);
		}

		private void AddSceneAsyncInternal(string sceneName, bool activateOnLoad, Action<SceneLoadingArgs> finishedCallback)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, true, true, finishedCallback);
			PrintLog("Start {0}", sceneLoadingArgs);
			OnSceneWillLoad(sceneLoadingArgs);
			StartCoroutine(LoadLevelAsyncCO(activateOnLoad));
		}

		private IEnumerator LoadLevelAsyncCO(bool activateOnLoad)
		{
			AsyncOperation asyncOp = ((!CurrentlyLoadingSceneArgs.IsSceneLoadedAdditive) ? Application.LoadLevelAsync(CurrentlyLoadingSceneArgs.SceneName) : Application.LoadLevelAdditiveAsync(CurrentlyLoadingSceneArgs.SceneName));
			asyncOp.allowSceneActivation = activateOnLoad;
			CurrentlyLoadingSceneArgs.SaveAsyncOperationReference(asyncOp);
			while (!IsSceneLoaded(asyncOp))
			{
				CurrentlyLoadingSceneArgs.NotifySceneLoadingProgress(asyncOp.progress);
				yield return null;
			}
			if (!asyncOp.allowSceneActivation)
			{
				CurrentlyLoadingSceneArgs.NotifySceneLoaded();
			}
			while (!asyncOp.allowSceneActivation)
			{
				yield return null;
			}
			OnSceneDidLoad();
		}

		private bool IsSceneLoaded(AsyncOperation asyncOp)
		{
			if (!asyncOp.allowSceneActivation)
			{
				return asyncOp.progress >= PercentTriggerSceneLoaded;
			}
			return asyncOp.isDone;
		}

		private IEnumerator WaitOneFrameUntilSceneIsAvailableCO(SceneLoadingArgs eventArgs)
		{
			yield return null;
			OnSceneDidLoad();
		}

		private void OnSceneDidLoad()
		{
			if (!CurrentlyLoadingSceneArgs.IsSceneLoadedAdditive)
			{
				_loadedScenes.Clear();
			}
			_loadedScenes.Add(CurrentlyLoadingSceneArgs.SceneName);
			SceneLoadingArgs currentlyLoadingSceneArgs = CurrentlyLoadingSceneArgs;
			CurrentlyLoadingSceneArgs = null;
			currentlyLoadingSceneArgs.NotifySceneLoadedAndActive();
			if (this.SceneDidLoad != null)
			{
				this.SceneDidLoad(this, currentlyLoadingSceneArgs);
			}
			PrintLog("Loaded {0}", currentlyLoadingSceneArgs);
		}

		private void OnSceneWillLoad(SceneLoadingArgs args)
		{
			if (IsLoadingScene)
			{
				throw new Exception(string.Format("Could not load {0}: Already loading {1}", args, CurrentlyLoadingSceneArgs));
			}
			CurrentlyLoadingSceneArgs = args;
			if (this.SceneWillLoad != null)
			{
				this.SceneWillLoad(this, CurrentlyLoadingSceneArgs);
			}
		}
	}
}
