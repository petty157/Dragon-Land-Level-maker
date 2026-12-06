using System;
using System.Collections;
using System.Text;
using SocialPoint.Crash;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseLoadingManager : MonoBehaviour
{
	public delegate void OnLevelLoaded(string levelName);

	public delegate void OnLevelError(string levelName);

	private const float _allowSceneChangeTimer = 1f;

	private StringBuilder _stringBuilder = new StringBuilder();

	private string _currentAssetName;

	private bool _currentSceneSucceed;

	private bool _currentSceneFailed;

	private AsyncOperation _loadLevelOperation;

	private DateTime _loadingStartDateTime = DateTime.MinValue;

	public BreadcrumbManager Breadcrumbs { get; set; }

	public bool ShowPopupPlayAfterDownload { get; protected set; }

	public int LastLoadedLevelLoadingTime { get; protected set; }

	public event OnLevelLoaded OnLevelLoadedEvent = delegate
	{
	};

	public event OnLevelError OnDownloadEventError = delegate
	{
	};

	public event OnLevelError OnLoadLevelError = delegate
	{
	};

	private void OnLevelWasLoaded(int level)
	{
		Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
		LoadedLevelBc(activeScene.name);
		OnLevelWasLoadedInternal(level, true, activeScene.name);
	}

	public void LoadedLevelBc(string nameLevel)
	{
		if (Breadcrumbs != null)
		{
			_stringBuilder.Length = 0;
			Breadcrumbs.Log(_stringBuilder.AppendFormat("Loaded Level : {0}", nameLevel).ToString());
		}
	}

	public void LoadLevelBc(string nameLevel)
	{
		if (Breadcrumbs != null)
		{
			_stringBuilder.Length = 0;
			Breadcrumbs.Log(_stringBuilder.AppendFormat("Load Level : {0}{1}{2}", nameLevel, Environment.NewLine, TimeUtils.Now).ToString());
			_stringBuilder.Length = 0;
			Breadcrumbs.Log(_stringBuilder.AppendFormat("Loading Level : {0} from Level : {1}", nameLevel, UnityEngine.SceneManagement.SceneManager.GetActiveScene().name).ToString());
		}
	}

	public bool IsDownloadLevelRequired(string levelName)
	{
#if UNITY_EDITOR || DL_PC_RESTORE
		// PC restore only (DL_PC_RESTORE on Standalone). Android player uses authentic cache check.
		return false;
#else
		string bundleFile = DownloadManager.Instance.AddBundleSuffix(levelName);
		return !DownloadManager.Instance.IsAssetCached(bundleFile);
#endif
	}

	public bool HasCurrentDownloadSucceed()
	{
		return _currentSceneSucceed;
	}

	public bool HasCurrentDownloadFailed()
	{
		return _currentSceneFailed;
	}

	private void PrepareDownload(string levelName)
	{
		string value = DownloadManager.Instance.AddBundleSuffix(levelName);
		if (_currentAssetName != null && !_currentAssetName.Equals(value))
		{
			StopDownload();
		}
	}

	public void StartDownload(string levelName, bool showPopup, bool resume = true)
	{
		ShowPopupPlayAfterDownload = showPopup;
		PrepareDownload(levelName);
		StartCoroutine(DownloadBundle(levelName, resume));
	}

	public void StopDownload()
	{
		if (_currentAssetName != null)
		{
			DownloadManager.Instance.DisposeWWW(_currentAssetName);
			StopAllCoroutines();
		}
		_currentAssetName = null;
	}

	public bool IsDownloading(string levelName)
	{
		return _currentAssetName != null && _currentAssetName.Equals(DownloadManager.Instance.AddBundleSuffix(levelName)) && !_currentSceneFailed && !_currentSceneSucceed;
	}

	public void LoadLevel(string levelName)
	{
		LoadFromBuild(levelName, false);
	}

	public void LoadLevelAsync(string levelName)
	{
		LoadLevelBc(levelName);
		StartCoroutine(LoadFromBuildAsync(levelName));
	}

	public void LoadLevelAdditive(string levelName)
	{
		LoadLevelBc(levelName);
		LoadFromBuild(levelName, true);
	}

	public void LoadLevelBundle(string levelName)
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.CampaignActive &&
            (levelName==DL_LevelMakerNativeSession.ContextSceneName || levelName==System.IO.Path.GetFileNameWithoutExtension(DL_LevelMakerNativeSession.ScenePath)))
        { DL_LevelMakerCampaignSession.Replay(); return; }
#endif
		if (!DownloadManager.Instance.IsInBundle(levelName))
		{
		}
		PrepareDownload(levelName);
		StartCoroutine(LoadBundle(levelName, true, false, false));
	}

	public void LoadLevelAsyncBundle(string levelName, bool allowSceneChange = true)
	{
		if (DownloadManager.Instance.IsInBundle(levelName))
		{
			LoadLevelBc(levelName);
			PrepareDownload(levelName);
			StartCoroutine(LoadBundle(levelName, allowSceneChange, true, false));
		}
		else
		{
			Debug.Log("[BaseLoadingManager] Scene " + levelName + " not in bundle list, loading directly from build...");
			LoadLevelAsync(levelName);
		}
	}

	public void LoadLevelAdditiveAsync(string levelName, bool allowSceneChange = true)
	{
		if (DownloadManager.Instance.IsInBundle(levelName))
		{
			LoadLevelBc(levelName);
			PrepareDownload(levelName);
			StartCoroutine(LoadBundle(levelName, allowSceneChange, true, true));
		}
		else
		{
			Debug.Log("[BaseLoadingManager] Scene " + levelName + " additive not in bundle list, loading directly from build...");
			LoadLevelAdditive(levelName);
		}
	}

	private void LoadFromBuild(string levelName, bool isAdditive)
	{
		StartLoadingInfoTime();
		UnityEngine.SceneManagement.SceneManager.LoadScene(levelName, isAdditive ? LoadSceneMode.Additive : LoadSceneMode.Single);
#if UNITY_EDITOR || DL_PC_RESTORE
		DL_RuntimeVisualFix.FixAfterLevelLoad(levelName);
#endif
		if (this.OnLevelLoadedEvent != null)
		{
			this.OnLevelLoadedEvent(levelName);
		}
	}

	private IEnumerator LoadFromBuildAsync(string levelName)
	{
		StartLoadingInfoTime();
		AsyncOperation asyncLevel = null;
		asyncLevel = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(levelName);
		if (asyncLevel != null)
		{
			while (!asyncLevel.isDone)
			{
				yield return null;
			}
		}
#if UNITY_EDITOR || DL_PC_RESTORE
		DL_RuntimeVisualFix.FixAfterLevelLoad(levelName);
#endif
		if (this.OnLevelLoadedEvent != null)
		{
			this.OnLevelLoadedEvent(levelName);
		}
	}

	private IEnumerator LoadBundle(string levelName, bool allowSceneChange, bool isAsync, bool isAdditive)
	{
		yield return StartCoroutine(DownloadBundle(levelName, false));
		if (_currentSceneFailed)
		{
			DownloadFailed(levelName);
			yield break;
		}
		WWW downloadedScene = DownloadManager.Instance.GetWWW(_currentAssetName);
		AssetBundle assetBundle = null;
		if (downloadedScene != null)
		{
			try
			{
				assetBundle = downloadedScene.assetBundle;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[BaseLoadingManager] downloadedScene.assetBundle error: " + ex.Message);
			}
		}
		if (assetBundle == null)
		{
			string localPath = DownloadManager.GetLocalBundlePath(_currentAssetName);
			if (string.IsNullOrEmpty(localPath))
			{
				localPath = DownloadManager.GetLocalBundlePath(levelName);
			}
			if (!string.IsNullOrEmpty(localPath) && System.IO.File.Exists(localPath))
			{
				try
				{
					assetBundle = AssetBundle.LoadFromFile(localPath);
					Debug.Log("[BaseLoadingManager] Loaded level bundle via AssetBundle.LoadFromFile: " + localPath);
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[BaseLoadingManager] AssetBundle.LoadFromFile error: " + ex.Message);
				}
			}
		}

		if (assetBundle != null || Application.CanStreamedLevelBeLoaded(levelName))
		{
			StartLoadingInfoTime();
			if (isAsync)
			{
				_loadLevelOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(levelName, isAdditive ? LoadSceneMode.Additive : LoadSceneMode.Single);
			}
			else
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene(levelName, LoadSceneMode.Single);
			}
			if (_loadLevelOperation != null)
			{
				_loadLevelOperation.allowSceneActivation = allowSceneChange;
				float endTime = Time.realtimeSinceStartup + 1f;
				while (!_loadLevelOperation.isDone)
				{
					float timeLeft = endTime - Time.realtimeSinceStartup;
					if (timeLeft < 0f)
					{
						_loadLevelOperation.allowSceneActivation = true;
					}
					yield return null;
				}
			}
			OnLevelWasLoadedInternal(-1, true, levelName);
		}
		else
		{
			if (this.OnLoadLevelError != null)
			{
				this.OnLoadLevelError(levelName);
			}
			DownloadScenesInBackgroundManager.Instance.Resume();
		}
	}

	private IEnumerator DownloadBundle(string levelName, bool resume)
	{
		DownloadScenesInBackgroundManager.Instance.Stop();
		_currentSceneSucceed = false;
		_currentSceneFailed = false;
		_currentAssetName = DownloadManager.Instance.AddBundleSuffix(levelName);
		yield return StartCoroutine(DownloadManager.Instance.WaitDownload(_currentAssetName, 10));
		string error = DownloadManager.Instance.GetError(_currentAssetName);
		if (error != null)
		{
			Unload(false);
			_currentSceneFailed = true;
			_currentAssetName = null;
		}
		else
		{
			_currentSceneSucceed = true;
		}
		if (resume)
		{
			DownloadScenesInBackgroundManager.Instance.Resume();
		}
	}

	private void DownloadFailed(string levelName)
	{
		_currentSceneFailed = false;
		DownloadScenesInBackgroundManager.Instance.Resume();
		if (this.OnDownloadEventError != null)
		{
			this.OnDownloadEventError(levelName);
		}
	}

	private void OnLevelWasLoadedInternal(int level, bool notify, string levelName)
	{
		EndLoadingInfoTime();
		Unload(true);
#if UNITY_EDITOR || DL_PC_RESTORE
		DL_RuntimeVisualFix.FixAfterLevelLoad(levelName);
#endif
		if (level == -1)
		{
			_currentAssetName = null;
			_loadLevelOperation = null;
			_currentSceneSucceed = false;
			_currentSceneFailed = false;
			StopAllCoroutines();
		}
		if (notify && this.OnLevelLoadedEvent != null)
		{
			this.OnLevelLoadedEvent(levelName);
		}
	}

	private void Unload(bool removeTexture)
	{
		if (_currentAssetName != null)
		{
			DownloadManager.Instance.UnloadHierarchy(_currentAssetName);
			if (removeTexture)
			{
				TextureReferenceController.Instance.RemoveTexture();
			}
		}
	}

	public float DownloadProgress()
	{
		if (_currentAssetName != null)
		{
			return DownloadManager.Instance.ProgressOfBundles(new string[1] { _currentAssetName });
		}
		return 100f;
	}

	public void AllowSceneActivation()
	{
		if (_loadLevelOperation != null)
		{
			_loadLevelOperation.allowSceneActivation = true;
		}
	}

	private void StartLoadingInfoTime()
	{
		_loadingStartDateTime = DateTime.Now;
	}

	private void EndLoadingInfoTime()
	{
		try
		{
			LastLoadedLevelLoadingTime = ((_loadingStartDateTime != DateTime.MinValue) ? Convert.ToInt32((DateTime.Now - _loadingStartDateTime).TotalSeconds * 1000.0) : 0);
		}
		catch
		{
			LastLoadedLevelLoadingTime = 0;
		}
		_loadingStartDateTime = DateTime.MinValue;
	}

	public void RegisterOnLevelLoadedEvent(OnLevelLoaded cbk)
	{
		this.OnLevelLoadedEvent = (OnLevelLoaded)Delegate.Combine(this.OnLevelLoadedEvent, cbk);
	}

	public void UnregisterOnLevelLoadedEvent(OnLevelLoaded cbk)
	{
		this.OnLevelLoadedEvent = (OnLevelLoaded)Delegate.Remove(this.OnLevelLoadedEvent, cbk);
	}

	public void RegisterOnDownloadLevelFailed(OnLevelError cbk)
	{
		this.OnDownloadEventError = (OnLevelError)Delegate.Combine(this.OnDownloadEventError, cbk);
	}

	public void UnRegisterOnDownloadLevelFailed(OnLevelError cbk)
	{
		this.OnDownloadEventError = (OnLevelError)Delegate.Remove(this.OnDownloadEventError, cbk);
	}

	public void RegisterOnLoadLevelFailed(OnLevelError cbk)
	{
		this.OnLoadLevelError = (OnLevelError)Delegate.Combine(this.OnLoadLevelError, cbk);
	}

	public void UnRegisterOnLoadLevelFailed(OnLevelError cbk)
	{
		this.OnLoadLevelError = (OnLevelError)Delegate.Remove(this.OnLoadLevelError, cbk);
	}
}
