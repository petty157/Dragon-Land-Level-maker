using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssetBundleManager : MonoBehaviour
{
	private class AssetBundleRef
	{
		public string url;

		public string error;

		public AssetBundle assetBundle;

		public Object loadedAsset;

		private List<AssetReferenceComponent> _assetBundleComponentsRefs;

		public bool HasError
		{
			get
			{
				return error != null;
			}
		}

		public string Error
		{
			get
			{
				return error;
			}
		}

		public AssetBundleRef(string strUrlIn, AssetReferenceComponent comp)
		{
			url = strUrlIn;
			_assetBundleComponentsRefs = new List<AssetReferenceComponent>();
			AddComponentRef(comp);
		}

		public void AddComponentRef(AssetReferenceComponent comp)
		{
			_assetBundleComponentsRefs.Add(comp);
		}

		public void RemoveComponentRef(AssetReferenceComponent comp)
		{
			_assetBundleComponentsRefs.Remove(comp);
		}

		public int RefCount()
		{
			return _assetBundleComponentsRefs.Count;
		}

		public void Setup(AssetBundle bundle, Object asset)
		{
			assetBundle = bundle;
			loadedAsset = asset;
			if (loadedAsset == null)
			{
				ProcessAssetFailed("Invalid loaded object for asset : " + url);
				return;
			}
			for (int i = 0; i < _assetBundleComponentsRefs.Count; i++)
			{
				_assetBundleComponentsRefs[i].OnAssetLoaded(loadedAsset);
			}
		}

		public void ProcessAssetFailed(string assetError)
		{
			error = assetError;
			for (int i = 0; i < _assetBundleComponentsRefs.Count; i++)
			{
				_assetBundleComponentsRefs[i].OnAssetFailed(error);
			}
		}
	}

	public const int TexturePriority = 1;

	public const int PrefabPriority = 5;

	public const int LoadLevelPriority = 10;

	private static AssetBundleManager _instance;

	private Dictionary<string, AssetBundleRef> _dictAssetBundleRefs;

	private static bool _applicationQuit;

	public static AssetBundleManager Instance
	{
		get
		{
			if (_instance == null)
			{
				if (_applicationQuit)
				{
					return null;
				}
				_instance = new GameObject("AssetBundleManager").AddComponent<AssetBundleManager>();
				Object.DontDestroyOnLoad(_instance.gameObject);
			}
			return _instance;
		}
	}

	private void Awake()
	{
		Init();
	}

	public void Init()
	{
		_dictAssetBundleRefs = new Dictionary<string, AssetBundleRef>();
	}

	public Object GetAsset(string url, AssetReferenceComponent comp)
	{
		AssetBundleRef value;
		if (_dictAssetBundleRefs.TryGetValue(url, out value))
		{
			value.AddComponentRef(comp);
			return value.loadedAsset;
		}
#if UNITY_EDITOR
		Object directAsset = DL_EditorDirectAssetLoader.TryLoadDirectAsset(url);
		if (directAsset != null)
		{
			return directAsset;
		}
#endif
		return null;
	}

	public void DownloadAsset(string url, bool loadMainAsset, bool loadAsync, int priority, AssetReferenceComponent comp)
	{
		if (!_dictAssetBundleRefs.ContainsKey(url))
		{
			AssetBundleRef value = new AssetBundleRef(url, comp);
			_dictAssetBundleRefs.Add(url, value);
#if UNITY_EDITOR
			Object directAsset = DL_EditorDirectAssetLoader.TryLoadDirectAsset(url);
			if (directAsset != null)
			{
				value.Setup(null, directAsset);
				return;
			}
#endif
			Object localAsset = Resources.Load(url);
			if (localAsset == null)
			{
				localAsset = Resources.Load(System.IO.Path.GetFileNameWithoutExtension(url));
			}
			if (localAsset != null)
			{
				value.Setup(null, localAsset);
				return;
			}
			StartCoroutine(Download(url, loadMainAsset, loadAsync, priority));
		}
		else
		{
			_dictAssetBundleRefs[url].AddComponentRef(comp);
		}
	}

	private IEnumerator Download(string url, bool loadMainAsset, bool loadAsync, int priority)
	{
#if UNITY_EDITOR
		Object directAsset = DL_EditorDirectAssetLoader.TryLoadDirectAsset(url);
		if (directAsset != null)
		{
			AssetBundleRef directRef;
			if (_dictAssetBundleRefs.TryGetValue(url, out directRef))
			{
				directRef.Setup(null, directAsset);
				yield break;
			}
		}
#endif
		Object localAsset = Resources.Load(url);
		if (localAsset == null)
		{
			localAsset = Resources.Load(System.IO.Path.GetFileNameWithoutExtension(url));
		}
		if (localAsset != null)
		{
			AssetBundleRef assetBundleRef;
			if (_dictAssetBundleRefs.TryGetValue(url, out assetBundleRef))
			{
				assetBundleRef.Setup(null, localAsset);
				yield break;
			}
		}

#if UNITY_EDITOR
        if (DL_LocalGameplayData.Active)
        {
            // The authentic dragon is supplied by an existing converted PC bundle.
            // Resolve only the local manifest; do not initialize CDN configuration.
            string privatePath = DownloadManager.GetLocalBundlePath(DL_LocalDragonBundles.QualifiedName(url));
            if (string.IsNullOrEmpty(privatePath))
                throw new System.IO.FileNotFoundException("Required local gameplay bundle is missing or ambiguous: " + url, url);
            System.Uri privateUri = new System.Uri(privatePath);
            if (!privateUri.IsFile || privateUri.IsUnc)
                DL_PrivateRuntimeAudit.RejectNetwork("AssetBundleManager local bundle: " + url);
            DL_PrivateRuntimeAudit.LocalBundle(privatePath);
            using (WWW privateFile = new WWW(DL_LevelMakerReleaseSafety.LocalFile(privateUri.AbsoluteUri, "local asset request")))
            {
                yield return privateFile;
                if (!string.IsNullOrEmpty(privateFile.error))
                    throw new System.IO.IOException("Unable to read local gameplay bundle " + privatePath + ": " + privateFile.error);
                if (privateFile.assetBundle == null)
                    throw new System.IO.InvalidDataException("Invalid local gameplay bundle: " + privatePath);
                yield return StartCoroutine(LoadAssetFromBundle(url, privateFile.assetBundle, loadMainAsset, loadAsync, false, _dictAssetBundleRefs));
            }
            yield break;
        }
#endif
		string assetBundleName = DownloadManager.Instance.AddBundleSuffix(url);
		string localExact = DownloadManager.GetLocalBundlePath(assetBundleName);
		if (string.IsNullOrEmpty(localExact))
		{
			localExact = DownloadManager.GetLocalBundlePath(url);
		}

		if (string.IsNullOrEmpty(localExact) && !DownloadManager.Instance.IsAssetCached(assetBundleName))
		{
			string lower = url.ToLowerInvariant();
			if (lower.StartsWith("playerdragon") || lower.StartsWith("dragon_"))
			{
				if (lower.Contains("fire")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonFire");
				else if (lower.Contains("earth") && !lower.Contains("rock")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonEarth");
				else if (lower.Contains("metal")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonMetal");
				else if (lower.Contains("plant")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonPlant");
				else if (lower.Contains("blizzard")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonBlizzard");
				else if (lower.Contains("ice")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonIceCube");
				else if (lower.Contains("pharaoh")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonPharaoh");
				else if (lower.Contains("pirate")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonPirate");
				else if (lower.Contains("dark")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonDark");
				else if (lower.Contains("rock") || lower.Contains("rockfire")) assetBundleName = DownloadManager.Instance.AddBundleSuffix("DragonRockFire");
			}
		}
		yield return StartCoroutine(DownloadManager.Instance.WaitDownload(assetBundleName, priority));
		string error = DownloadManager.Instance.GetError(assetBundleName);
		if (error != null)
		{
			if (localAsset != null)
			{
				AssetBundleRef assetBundleRef;
				if (_dictAssetBundleRefs.TryGetValue(url, out assetBundleRef))
				{
					assetBundleRef.Setup(null, localAsset);
					yield break;
				}
			}
			ProcessDownloadedAssetFailed(url, error);
		}
		else
		{
			WWW www = DownloadManager.Instance.GetWWW(assetBundleName);
			if (www != null)
			{
				if (www.assetBundle != null)
				{
					yield return StartCoroutine(LoadAssetFromBundle(url, www.assetBundle, loadMainAsset, loadAsync, false, _dictAssetBundleRefs));
				}
				else
				{
					if (localAsset != null)
					{
						AssetBundleRef assetBundleRef;
						if (_dictAssetBundleRefs.TryGetValue(url, out assetBundleRef))
						{
							assetBundleRef.Setup(null, localAsset);
							yield break;
						}
					}
					ProcessDownloadedAssetFailed(url, "Invalid assetbundle for asset : " + url);
				}
			}
			else
			{
				ProcessDownloadedAssetFailed(url, "Invalid www for asset : " + url);
			}
		}
		DownloadManager.Instance.DisposeWWW(assetBundleName);
	}

	private static IEnumerator LoadAssetFromBundle(string url, AssetBundle assetBundle, bool loadMainAsset, bool loadAsync, bool linkBehaviours, Dictionary<string, AssetBundleRef> assetBundles)
	{
		Object loadedAsset = null;
		if (assetBundle != null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.Log(string.Format("[AssetBundleManager] Loading asset '{0}' (mainAsset={1}) from bundle", url, loadMainAsset));
			}
			if (!loadAsync)
			{
				loadedAsset = ((!loadMainAsset) ? assetBundle.LoadAsset(url) : assetBundle.mainAsset);
				if (loadedAsset == null)
				{
					loadedAsset = assetBundle.mainAsset;
				}
				if (loadedAsset == null)
				{
					string pureUrl = System.IO.Path.GetFileNameWithoutExtension(url);
					Object[] all = assetBundle.LoadAllAssets();
					for (int i = 0; i < all.Length; i++)
					{
						if (all[i] != null && (string.Equals(all[i].name, pureUrl, System.StringComparison.OrdinalIgnoreCase) ||
						    string.Equals(all[i].name, url, System.StringComparison.OrdinalIgnoreCase)))
						{
							loadedAsset = all[i];
							break;
						}
					}
					if (loadedAsset == null)
					{
						for (int i = 0; i < all.Length; i++)
						{
							if (all[i] is Texture)
							{
								loadedAsset = all[i];
								break;
							}
						}
					}
					if (loadedAsset == null)
					{
						for (int i = 0; i < all.Length; i++)
						{
							if (all[i] is GameObject)
							{
								loadedAsset = all[i];
								break;
							}
						}
					}
					if (loadedAsset == null && all.Length > 0)
					{
						loadedAsset = all[0];
					}
				}
			}
			else
			{
				string assetName = string.Empty;
				if (loadMainAsset)
				{
					string[] assetNames = assetBundle.GetAllAssetNames();
					if (assetNames.Length > 0)
					{
						assetName = assetNames[0];
					}
					else
					{
						loadedAsset = assetBundle.mainAsset;
					}
				}
				else
				{
					assetName = url;
				}
				if (!string.IsNullOrEmpty(assetName))
				{
					AssetBundleRequest assetRequest = assetBundle.LoadAssetAsync(assetName);
					while (assetRequest != null && !assetRequest.isDone)
					{
						yield return null;
					}
					loadedAsset = ((assetRequest == null) ? null : assetRequest.asset);
					if (loadedAsset == null)
					{
						loadedAsset = assetBundle.mainAsset;
					}
					if (loadedAsset == null)
					{
						Object[] all = assetBundle.LoadAllAssets();
						for (int i = 0; i < all.Length; i++)
						{
							if (all[i] is Texture)
							{
								loadedAsset = all[i];
								break;
							}
						}
						if (loadedAsset == null && all.Length > 0)
						{
							loadedAsset = all[0];
						}
					}
				}
			}
			if (linkBehaviours)
			{
				GameObject goLoadedAsset = loadedAsset as GameObject;
				if (goLoadedAsset != null)
				{
					DownloadManager.Instance.LinkBehaviours(goLoadedAsset, url, assetBundle);
				}
			}
		}
		AssetBundleRef assetBundleRef;
		if (assetBundles.TryGetValue(url, out assetBundleRef))
		{
			assetBundleRef.Setup(assetBundle, loadedAsset);
		}
		else
		{
			Unload(assetBundle, loadedAsset);
		}
	}

	private void ProcessDownloadedAssetFailed(string url, string error)
	{
		AssetBundleRef value;
		if (_dictAssetBundleRefs.TryGetValue(url, out value))
		{
			value.ProcessAssetFailed(error);
		}
	}

	public void RemoveAssetReference(string url, AssetReferenceComponent comp)
	{
		AssetBundleRef value;
		if (!string.IsNullOrEmpty(url) && _dictAssetBundleRefs.TryGetValue(url, out value))
		{
			value.RemoveComponentRef(comp);
			if (value.RefCount().Equals(0))
			{
				Unload(value.assetBundle, value.loadedAsset);
				_dictAssetBundleRefs.Remove(url);
			}
		}
	}

	private static void Unload(AssetBundle assetBundle, Object loadedAsset)
	{
		if (assetBundle != null)
		{
			assetBundle.Unload(true);
		}
	}

	public bool IsAssetReady(string url)
	{
		if (IsAssetLoaded(url))
		{
			return true;
		}
		return DownloadManager.Instance.IsAssetCached(DownloadManager.Instance.AddBundleSuffix(url));
	}

	public bool IsAssetLoaded(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		AssetBundleRef value;
		if (_dictAssetBundleRefs.TryGetValue(url, out value))
		{
			return value.loadedAsset != null;
		}
		return false;
	}

	public bool HasError(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		AssetBundleRef value;
		if (_dictAssetBundleRefs.TryGetValue(url, out value))
		{
			return value.HasError;
		}
		return false;
	}

	public string Error(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		AssetBundleRef value;
		if (_dictAssetBundleRefs.TryGetValue(url, out value))
		{
			return value.Error;
		}
		return null;
	}

	private void OnApplicationQuit()
	{
		_applicationQuit = true;
	}
}
