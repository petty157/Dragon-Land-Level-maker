using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LitJson;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.IO;
using UnityEngine;

public class DownloadManager : MonoBehaviour
{
	private class WWWRequest
	{
		public string requestString = string.Empty;

		public string url = string.Empty;

		public int triedTimes;

		public int priority;

		public BundleData bundleData;

		public BundleBuildState bundleBuildState;

		public WWW www;

		public string error;

		public void CreatWWW()
		{
            DL_LevelMakerReleaseSafety.RequireLocalFile(url, "AssetBundle loading");
#if UNITY_EDITOR
            if (DL_LevelMakerNativeSession.Active)
            {
                Uri local;
                if (!Uri.TryCreate(url, UriKind.Absolute, out local) || !local.IsFile || local.IsUnc)
                    DL_PrivateRuntimeAudit.RejectNetwork("DownloadManager.CreatWWW");
            }
#endif
			triedTimes++;
			if (!string.IsNullOrEmpty(url) && (url.StartsWith("file://", StringComparison.OrdinalIgnoreCase) || url.Contains("127.0.0.1") || url.Contains("localhost") || Application.isEditor))
			{
				www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"));
			}
			else if (instance.bmConfiger.useCache && bundleBuildState != null)
			{
				if (instance.bmConfiger.useCRC)
				{
					www = WWW.LoadFromCacheOrDownload(DL_LevelMakerReleaseSafety.LocalFile(url, "cached local asset"), bundleBuildState.version, bundleBuildState.crc);
				}
				else
				{
					www = WWW.LoadFromCacheOrDownload(DL_LevelMakerReleaseSafety.LocalFile(url, "cached local asset"), bundleBuildState.version);
				}
			}
			else
			{
				www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"));
			}
		}

		public void Dispose()
		{
			if (www != null)
			{
				www.Dispose();
			}
		}
	}

	public class SpamData
	{
		[NonSerialized]
		private static SpamData _instance;

		public string client;

		public string project;

		public static SpamData Instance
		{
			get
			{
				if (_instance == null)
				{
					string path = Path.Combine(Application.streamingAssetsPath, "json/spamData.json");
					string json = FileUtils.ReadAllText(path);
					_instance = JsonMapper.ToObject<SpamData>(json);
				}
				return _instance;
			}
		}

		public static string ClientToPath(string client)
		{
			return "v" + client.Replace(".", "_");
		}
	}

	private Dictionary<UnityEngine.Object, Action> _assetBundlesDownloaded = new Dictionary<UnityEngine.Object, Action>();

	private List<BundleData> bundles;

	private List<BundleBuildState> buildStates;

	private BMConfiger bmConfiger;

	private string downloadRootUrl;

	private BuildPlatform _currentBuildPlatform;

	private string _spamPort;

	private Dictionary<string, BundleData> bundleDict = new Dictionary<string, BundleData>();

	private Dictionary<string, BundleBuildState> buildStatesDict = new Dictionary<string, BundleBuildState>();

	private HashSet<string> bundlesInPackage = new HashSet<string>();

	private Dictionary<string, AssetBundleData> assetBundlesDataDict = new Dictionary<string, AssetBundleData>();

	private Dictionary<string, WWWRequest> processingRequest = new Dictionary<string, WWWRequest>();

	private Dictionary<string, WWWRequest> succeedRequest = new Dictionary<string, WWWRequest>();

	private Dictionary<string, WWWRequest> failedRequest = new Dictionary<string, WWWRequest>();

	private List<WWWRequest> waitingRequests = new List<WWWRequest>();

	private List<WWWRequest> requestedBeforeInit = new List<WWWRequest>();

	private static DownloadManager instance;

	public bool ConfigLoaded
	{
		get
		{
			return bundleDict.Count > 0 && buildStatesDict.Count > 0 && bmConfiger != null;
		}
	}

	public string SpamPort
	{
		get
		{
			if (_spamPort == null)
			{
				_spamPort = PlatformToSpamPort(_currentBuildPlatform);
			}
			return _spamPort;
		}
	}

	public BundleData[] BuiltBundles
	{
		get
		{
			if (bundles == null)
			{
				return null;
			}
			return bundles.ToArray();
		}
	}

	public BundleBuildState[] BuildStates
	{
		get
		{
			if (buildStates == null)
			{
				return null;
			}
			return buildStates.ToArray();
		}
	}

	public static DownloadManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new GameObject("DownloadManager").AddComponent<DownloadManager>();
				UnityEngine.Object.DontDestroyOnLoad(instance.gameObject);
			}
			return instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return instance != null;
		}
	}

	public string GetError(string url)
	{
		if (!ConfigLoaded)
		{
			return null;
		}
		url = formatUrl(url);
		if (failedRequest.ContainsKey(url))
		{
			return failedRequest[url].error;
		}
		return null;
	}

	public bool IsUrlRequested(string url)
	{
		if (!ConfigLoaded)
		{
			return isInBeforeInitList(url);
		}
		url = formatUrl(url);
		return isInWaitingList(url) || processingRequest.ContainsKey(url) || succeedRequest.ContainsKey(url) || failedRequest.ContainsKey(url);
	}

	public WWW GetWWW(string url)
	{
		if (!ConfigLoaded)
		{
			return null;
		}
		url = formatUrl(url);
		if (succeedRequest.ContainsKey(url))
		{
			WWWRequest wWWRequest = succeedRequest[url];
			prepareDependBundles(stripBundleSuffix(wWWRequest.requestString));
			return wWWRequest.www;
		}
		return null;
	}

	public IEnumerator WaitDownload(string url)
	{
		yield return StartCoroutine(WaitDownload(url, -1));
	}

	public IEnumerator WaitDownload(string url, int priority)
	{
		while (!ConfigLoaded)
		{
			yield return null;
		}
		WWWRequest request = new WWWRequest
		{
			requestString = url,
			url = formatUrl(url)
		};
		download(request);
		while (isDownloadingWWW(request.url))
		{
			yield return null;
		}
	}

	public void StartDownload(string url)
	{
		StartDownload(url, -1);
	}

	public void StartDownload(string url, int priority)
	{
		WWWRequest wWWRequest = new WWWRequest();
		wWWRequest.requestString = url;
		wWWRequest.url = formatUrl(url);
		wWWRequest.priority = priority;
		if (!ConfigLoaded)
		{
			if (!isInBeforeInitList(url))
			{
				requestedBeforeInit.Add(wWWRequest);
			}
		}
		else
		{
			download(wWWRequest);
		}
	}

	public void StopDownload(string url)
	{
		if (!ConfigLoaded)
		{
			requestedBeforeInit.RemoveAll((WWWRequest x) => x.url == url);
			return;
		}
		url = formatUrl(url);
		waitingRequests.RemoveAll((WWWRequest x) => x.url == url);
		if (processingRequest.ContainsKey(url))
		{
			processingRequest[url].Dispose();
			processingRequest.Remove(url);
		}
	}

	public void DisposeWWW(string url)
	{
		url = formatUrl(url);
		StopDownload(url);
		if (succeedRequest.ContainsKey(url))
		{
			succeedRequest[url].Dispose();
			succeedRequest.Remove(url);
		}
		if (failedRequest.ContainsKey(url))
		{
			failedRequest[url].Dispose();
			failedRequest.Remove(url);
		}
	}

	public void StopAll()
	{
		requestedBeforeInit.Clear();
		waitingRequests.Clear();
		foreach (WWWRequest value in processingRequest.Values)
		{
			value.Dispose();
		}
		processingRequest.Clear();
	}

	public void UnloadHierarchy(string url)
	{
		string text = stripBundleSuffix(url);
		List<string> dependList = getDependList(text);
		dependList.Add(text);
		dependList.Reverse();
		for (int i = 0; i < dependList.Count; i++)
		{
			string url2 = AddBundleSuffix(dependList[i]);
			WWW wWW = GetWWW(url2);
			if (wWW != null)
			{
				wWW.assetBundle.Unload(false);
			}
			DisposeWWW(url2);
		}
	}

	public float ProgressOfBundles(string[] bundlefiles)
	{
		if (!ConfigLoaded)
		{
			return 0f;
		}
		List<string> list = new List<string>();
		foreach (string text in bundlefiles)
		{
			if (!text.EndsWith("." + bmConfiger.bundleSuffix, StringComparison.OrdinalIgnoreCase))
			{
				Debug.LogWarning("ProgressOfBundles only accept bundle files. " + text + " is not a bundle file.");
			}
			else
			{
				list.Add(Path.GetFileNameWithoutExtension(text));
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string item in list)
		{
			foreach (string depend in getDependList(item))
			{
				if (!hashSet.Contains(depend))
				{
					hashSet.Add(depend);
				}
			}
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
			}
		}
		long num = 0L;
		long num2 = 0L;
		foreach (string item2 in hashSet)
		{
			if (!buildStatesDict.ContainsKey(item2))
			{
				Debug.LogError("Cannot get progress of [" + item2 + "]. It's not such bundle in bundle build states list.");
				continue;
			}
			long size = buildStatesDict[item2].size;
			num2 += size;
			string key = formatUrl(AddBundleSuffix(item2));
			if (processingRequest.ContainsKey(key))
			{
				num += (long)(processingRequest[key].www.progress * (float)size);
			}
			if (succeedRequest.ContainsKey(key))
			{
				num += size;
			}
		}
		if (num2 == 0L)
		{
			return 0f;
		}
		return (float)num / (float)num2;
	}

	private void SetCurrentPlatform()
	{
		if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
		{
			_currentBuildPlatform = BuildPlatform.Android;
		}
		else
		{
			_currentBuildPlatform = GetRuntimePlatform();
		}
	}

	public void SetConfig(AssetBundleConfigData assetBundleConfigData, Dictionary<string, AssetBundleData> assetBundles)
	{
		Caching.expirationDelay = assetBundleConfigData.ExpirationDelay;
		SetCurrentPlatform();
		initRootUrl(assetBundleConfigData);
		initBMCOnfiger();
		bundleDict.Clear();
		buildStatesDict.Clear();
		foreach (AssetBundleData value in assetBundles.Values)
		{
			BundleData bundleData = new BundleData();
			bundleData.name = value.Name;
			bundleData.parent = value.Parent;
			bundleDict.Add(bundleData.name, bundleData);
			BundleBuildState bundleBuildState = new BundleBuildState();
			bundleBuildState.bundleName = value.Name;
			bundleBuildState.version = value.Version;
			bundleBuildState.size = value.Size;
			buildStatesDict.Add(bundleBuildState.bundleName, bundleBuildState);
			// APK ships some bundles in StreamingAssets when Version==PackageVersion.
			// Editor/Standalone has no android_etc pack â€” always fetch from CDN.
#if UNITY_EDITOR || DL_PC_RESTORE
			// PC restore: no android_etc StreamingAssets pack — local Converted_PC_Bundles instead.
#else
			if (value.Version.Equals(value.PackageVersion))
			{
				bundlesInPackage.Add(AddBundleSuffix(value.Name));
			}
#endif
		}
		assetBundlesDataDict = assetBundles;
	}

	private void initBMCOnfiger()
	{
		bmConfiger = new BMConfiger();
		bmConfiger.deterministicBundle = true;
		bmConfiger.downloadThreadsCount = 2;
	}

	private void Update()
	{
		if (!ConfigLoaded || !Caching.ready)
		{
			return;
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (WWWRequest value in processingRequest.Values)
		{
			if (value.www.error != null)
			{
				if (value.triedTimes - 1 < bmConfiger.downloadRetryTime)
				{
					value.CreatWWW();
					continue;
				}
				value.error = value.www.error;
				list2.Add(value.url);
				Debug.LogWarning("Download " + value.url + " failed for " + value.triedTimes + " times.\nError: " + value.www.error);
			}
			else if (value.www.isDone)
			{
				list.Add(value.url);
			}
		}
		foreach (string item in list)
		{
			succeedRequest.Add(item, processingRequest[item]);
			processingRequest.Remove(item);
		}
		foreach (string item2 in list2)
		{
			if (!failedRequest.ContainsKey(item2))
			{
				failedRequest.Add(item2, processingRequest[item2]);
			}
			processingRequest.Remove(item2);
		}
		if (waitingRequests.Count == 0)
		{
			return;
		}
		for (int i = 0; i < waitingRequests.Count; i++)
		{
			WWWRequest wWWRequest = waitingRequests[i];
			if (wWWRequest.bundleData != null && isBundleDependenciesFailed(wWWRequest.bundleData.name, ref wWWRequest.error) && !failedRequest.ContainsKey(wWWRequest.url))
			{
				failedRequest.Add(wWWRequest.url, wWWRequest);
			}
		}
		waitingRequests.RemoveAll((WWWRequest request) => request.error != null);
		for (int num = 0; num < waitingRequests.Count; num++)
		{
			WWWRequest wWWRequest2 = waitingRequests[num];
			if ((wWWRequest2.bundleData == null || isBundleDependenciesReady(wWWRequest2.bundleData.name)) && wWWRequest2.bundleData != null && IsAssetCached(AddBundleSuffix(wWWRequest2.bundleData.name)))
			{
				wWWRequest2.CreatWWW();
				processingRequest.Add(wWWRequest2.url, wWWRequest2);
			}
		}
		waitingRequests.RemoveAll((WWWRequest request) => request.www != null);
		int num2 = 0;
		while (processingRequest.Count < bmConfiger.downloadThreadsCount && num2 < waitingRequests.Count)
		{
			WWWRequest wWWRequest3 = waitingRequests[num2++];
			if (wWWRequest3.bundleData == null || isBundleDependenciesReady(wWWRequest3.bundleData.name))
			{
				wWWRequest3.CreatWWW();
				processingRequest.Add(wWWRequest3.url, wWWRequest3);
			}
		}
		waitingRequests.RemoveAll((WWWRequest request) => request.www != null);
	}

	private bool isBundleDependenciesReady(string bundleName)
	{
		List<string> dependList = getDependList(bundleName);
		foreach (string item in dependList)
		{
			string key = formatUrl(AddBundleSuffix(item));
			if (!succeedRequest.ContainsKey(key))
			{
				return false;
			}
		}
		return true;
	}

	private bool isBundleDependenciesFailed(string bundleName, ref string error)
	{
		List<string> dependList = getDependList(bundleName);
		foreach (string item in dependList)
		{
			string key = formatUrl(AddBundleSuffix(item));
			if (failedRequest.ContainsKey(key))
			{
				error = failedRequest[key].error;
				return true;
			}
		}
		return false;
	}

	private void prepareDependBundles(string bundleName)
	{
		List<string> dependList = getDependList(bundleName);
		foreach (string item in dependList)
		{
			string key = formatUrl(AddBundleSuffix(item));
			if (succeedRequest.ContainsKey(key))
			{
				AssetBundle assetBundle = succeedRequest[key].www.assetBundle;
			}
		}
	}

	private void download(WWWRequest request)
	{
		if (isDownloadingWWW(request.url) || succeedRequest.ContainsKey(request.url))
		{
			return;
		}
		if (isBundleUrl(request.url))
		{
			string text = stripBundleSuffix(request.requestString);
			if (!bundleDict.ContainsKey(text))
			{
				string localPath = GetLocalBundlePath(request.requestString);
				if (string.IsNullOrEmpty(localPath)) localPath = GetLocalBundlePath(text);
				if (!string.IsNullOrEmpty(localPath))
				{
					BundleData autoData = new BundleData();
					autoData.name = text;
					autoData.priority = 1;
					autoData.parent = string.Empty;
					bundleDict[text] = autoData;

					BundleBuildState autoState = new BundleBuildState();
					autoState.bundleName = text;
					autoState.version = 1;
					buildStatesDict[text] = autoState;
				}
				else
				{
					Debug.LogWarning("Cannot download bundle [" + text + "]. It's not in the bundle config or local files.");
					return;
				}
			}
			List<string> dependList = getDependList(text);
			if (dependList != null)
			{
				foreach (string item in dependList)
				{
					string text2 = AddBundleSuffix(item);
					string text3 = formatUrl(text2);
					if (!processingRequest.ContainsKey(text3) && !succeedRequest.ContainsKey(text3))
					{
						WWWRequest wWWRequest = new WWWRequest();
						wWWRequest.bundleData = bundleDict[item];
						wWWRequest.bundleBuildState = buildStatesDict[item];
						wWWRequest.requestString = text2;
						wWWRequest.url = text3;
						if (request.priority > wWWRequest.bundleData.priority)
						{
							wWWRequest.priority = request.priority;
						}
						else
						{
							wWWRequest.priority = wWWRequest.bundleData.priority;
						}
						addRequestToWaitingList(wWWRequest);
					}
				}
			}
			request.bundleData = bundleDict[text];
			request.bundleBuildState = buildStatesDict[text];
			if (request.priority == -1)
			{
				request.priority = request.bundleData.priority;
			}
			addRequestToWaitingList(request);
		}
		else
		{
			if (request.priority == -1)
			{
				request.priority = 0;
			}
			addRequestToWaitingList(request);
		}
	}

	private bool isInWaitingList(string url)
	{
		foreach (WWWRequest waitingRequest in waitingRequests)
		{
			if (waitingRequest.url == url)
			{
				return true;
			}
		}
		return false;
	}

	private void addRequestToWaitingList(WWWRequest request)
	{
		if (!succeedRequest.ContainsKey(request.url) && !isInWaitingList(request.url))
		{
			int num = waitingRequests.FindIndex((WWWRequest x) => x.priority < request.priority);
			num = ((num != -1) ? num : waitingRequests.Count);
			waitingRequests.Insert(num, request);
		}
	}

	private bool isDownloadingWWW(string url)
	{
		foreach (WWWRequest waitingRequest in waitingRequests)
		{
			if (waitingRequest.url == url)
			{
				return true;
			}
		}
		return processingRequest.ContainsKey(url);
	}

	private bool isInBeforeInitList(string url)
	{
		foreach (WWWRequest item in requestedBeforeInit)
		{
			if (item.url == url)
			{
				return true;
			}
		}
		return false;
	}

	private List<string> getDependList(string bundle)
	{
		if (!ConfigLoaded)
		{
			Debug.LogError("getDependList() should be call after download manger inited");
			return null;
		}
		List<string> list = new List<string>();
		if (!bundleDict.ContainsKey(bundle))
		{
			Debug.LogError("Cannot find parent bundle [" + bundle + "], Please check your bundle config.");
			return list;
		}
		while (bundleDict[bundle].parent != string.Empty)
		{
			bundle = bundleDict[bundle].parent;
			if (bundleDict.ContainsKey(bundle))
			{
				list.Add(bundle);
				continue;
			}
			Debug.LogError("Cannot find parent bundle [" + bundle + "], Please check your bundle config.");
			break;
		}
		list.Reverse();
		return list;
	}

	public bool IsInBundle(string bundle)
	{
		return bundleDict.ContainsKey(bundle);
	}

	public BuildPlatform GetRuntimePlatform()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor)
		{
			return BuildPlatform.Standalones;
		}
		if (Application.platform == RuntimePlatform.OSXWebPlayer || Application.platform == RuntimePlatform.WindowsWebPlayer)
		{
			return BuildPlatform.WebPlayer;
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return BuildPlatform.IOS;
		}
		if (Application.platform == RuntimePlatform.Android)
		{
			return BuildPlatform.Android;
		}
		Debug.LogError(string.Concat("Platform ", Application.platform, " is not supported by BundleManager."));
		return BuildPlatform.Standalones;
	}

	public void RegisterDownloadAndNotify(string assetbundle, UnityEngine.Object objectBundle, Action callback)
	{
		_assetBundlesDownloaded.Add(objectBundle, callback);
		StartCoroutine(DownloadAndNotify(assetbundle, objectBundle));
	}

	public void UnregisterDownloadAndNotify(UnityEngine.Object objectBundle)
	{
		if (_assetBundlesDownloaded.ContainsKey(objectBundle))
		{
			_assetBundlesDownloaded.Remove(objectBundle);
		}
	}

	private IEnumerator DownloadAndNotify(string prefabDependentAssetBundleName, UnityEngine.Object objectBundle)
	{
		yield return StartCoroutine(WaitDownload(prefabDependentAssetBundleName, 5));
		string error = GetError(prefabDependentAssetBundleName);
		if (error == null && _assetBundlesDownloaded.ContainsKey(objectBundle))
		{
			_assetBundlesDownloaded[objectBundle]();
			_assetBundlesDownloaded.Remove(objectBundle);
		}
		DisposeWWW(prefabDependentAssetBundleName);
	}

	private void initRootUrl(AssetBundleConfigData assetBundleConfigData)
	{
		Uri uri = new Uri(assetBundleConfigData.StaticsProdAndroidUrl);
		downloadRootUrl = uri.AbsoluteUri + "/" + SpamPort;
	}

    public static Dictionary<string, string> _localBundleIndex;
    private static bool _localBundleIndexReady;
    private static readonly HashSet<string> _ambiguousLocalBasenames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public static void EnsureBundleIndex(bool forceRefresh = false)
    {
        if (_localBundleIndexReady && !forceRefresh) return;
        _localBundleIndexReady = true;
        _localBundleIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        _ambiguousLocalBasenames.Clear();
        TextAsset manifest = Resources.Load<TextAsset>("pc_bundle_manifest");
        if (manifest == null)
        {
            Debug.LogWarning("[DownloadManager] Missing converted PC bundle manifest.");
            return;
        }
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../Converted_PC_Bundles"));
        string rootPrefix = root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        Dictionary<string, int> priorities = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, string> uniquePaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, string> hashes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        HashSet<string> ambiguous = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string rawLine in manifest.text.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string line = rawLine.Trim();
            if (line.StartsWith("#")) continue;
            string[] fields = line.Split('|');
            if (fields.Length < 2) continue;
            string relative = fields[0].Replace('\\', '/');
            string digest = fields[1];
            string physical = fields.Length > 2 ? fields[2] : relative;
            string path = Path.GetFullPath(Path.Combine(root, physical));
            if (!path.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase) || !File.Exists(path)) continue;
            _localBundleIndex[relative] = path;
            string canonical = relative;
            int priority = 0;
            if (canonical.StartsWith("ios/", StringComparison.OrdinalIgnoreCase)) { canonical = canonical.Substring(4); priority = 1; }
            else if (canonical.StartsWith("android_etc/", StringComparison.OrdinalIgnoreCase)) { canonical = canonical.Substring(12); priority = 2; }
            int previous;
            if (!priorities.TryGetValue(canonical, out previous) || priority < previous)
            {
                priorities[canonical] = priority;
                _localBundleIndex[canonical] = path;
            }
            string basename = Path.GetFileName(relative);
            string previousHash;
            if (hashes.TryGetValue(basename, out previousHash) && previousHash != digest) ambiguous.Add(basename);
            else if (!hashes.ContainsKey(basename)) { hashes[basename] = digest; uniquePaths[basename] = path; }
        }
        foreach (KeyValuePair<string, string> entry in uniquePaths)
            if (!ambiguous.Contains(entry.Key)) _localBundleIndex[entry.Key] = entry.Value;
        foreach (string basename in ambiguous) _ambiguousLocalBasenames.Add(basename);
        Debug.Log("[DownloadManager] Indexed converted PC bundle paths: " + _localBundleIndex.Count + "; ambiguous basenames: " + ambiguous.Count);
    }

    private static string NormalizeBundleKey(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        string key = name.Replace('\\', '/');
        Uri uri;
        if (Uri.TryCreate(key, UriKind.Absolute, out uri)) key = Uri.UnescapeDataString(uri.AbsolutePath);
        int query = key.IndexOf('?');
        if (query >= 0) key = key.Substring(0, query);
        key = key.TrimStart('/');
        string marker = "/Converted_PC_Bundles/";
        int index = key.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (index >= 0) key = key.Substring(index + marker.Length);
        foreach (string platform in new string[] { "android_etc/", "ios/" })
        {
            index = key.IndexOf(platform, StringComparison.OrdinalIgnoreCase);
            if (index >= 0 && (index == 0 || key[index - 1] == '/')) { key = key.Substring(index); break; }
        }
        if (key.Split('/').Length == 0 || key.Contains("../") || key.StartsWith("./")) return null;
        if (!key.EndsWith(".assetBundle", StringComparison.OrdinalIgnoreCase)) key += ".assetBundle";
        return key;
    }

    public static string GetLocalBundlePath(string bundleName)
    {
        EnsureBundleIndex();
        string key = NormalizeBundleKey(bundleName);
        string path;
        if (key != null && _localBundleIndex.TryGetValue(key, out path) && File.Exists(path)) return path;
        if (key != null)
        {
            string canonical = key;
            if (canonical.StartsWith("ios/", StringComparison.OrdinalIgnoreCase)) canonical = canonical.Substring(4);
            else if (canonical.StartsWith("android_etc/", StringComparison.OrdinalIgnoreCase)) canonical = canonical.Substring(12);
            if (_localBundleIndex.TryGetValue(canonical, out path) && File.Exists(path)) return path;
            // Loose client bundles have no version directory. Accept one only within
            // the requested prefix when its basename identifies a single PC content.
            // Versioned bundles are always preferred above, including platform aliases.
            string[] parts = canonical.Split('/');
            if (parts.Length >= 2 && parts[parts.Length - 2].Length > 1 &&
                parts[parts.Length - 2][0] == 'v' && !_ambiguousLocalBasenames.Contains(parts[parts.Length - 1]))
            {
                int version;
                if (int.TryParse(parts[parts.Length - 2].Substring(1), out version))
                {
                    string prefix = string.Join("/", parts, 0, parts.Length - 2);
                    string loose = (prefix.Length > 0 ? prefix + "/" : "") + parts[parts.Length - 1];
                    if (_localBundleIndex.TryGetValue(loose, out path) && File.Exists(path)) return path;
                }
            }
        }
        // Never choose a different version directory or a raw mobile bundle.
        return null;
    }

    private string QualifiedBundleName(string name)
    {
        if (string.IsNullOrEmpty(name) || name.IndexOf('/') >= 0 || name.IndexOf('\\') >= 0 || isAbsoluteUrl(name)) return name;
        string stem = Path.GetFileNameWithoutExtension(name);
        AssetBundleData data;
        if (!assetBundlesDataDict.TryGetValue(stem, out data)) return name;
        string prefix = string.IsNullOrEmpty(data.Prefix) ? "" : data.Prefix.Trim('/') + "/";
        return prefix + "v" + data.Version + "/" + name;
    }

    private string formatUrl(string urlstr)
    {
        string qualified = QualifiedBundleName(urlstr);
        string local = GetLocalBundlePath(qualified);
        if (!string.IsNullOrEmpty(local)) return new Uri(local).AbsoluteUri;
        if (bundlesInPackage.Contains(urlstr))
            return new Uri(Application.streamingAssetsPath + "/" + SpamPort + "/" + urlstr).AbsoluteUri;
        Uri uri = isAbsoluteUrl(qualified) ? new Uri(qualified) : new Uri(new Uri(downloadRootUrl + '/'), qualified);
        return uri.AbsoluteUri;
    }
	private bool isAbsoluteUrl(string url)
	{
		Uri result;
		return Uri.TryCreate(url, UriKind.Absolute, out result);
	}

	private bool isBundleUrl(string url)
	{
		return string.Compare(Path.GetExtension(url), "." + bmConfiger.bundleSuffix, StringComparison.OrdinalIgnoreCase) == 0;
	}

	private string stripBundleSuffix(string requestString)
	{
		return requestString.Substring(0, requestString.Length - bmConfiger.bundleSuffix.Length - 1);
	}

	public string AddBundleSuffix(string bundleName)
	{
		if (string.IsNullOrEmpty(bundleName)) return bundleName;
		if (bundleName.EndsWith(".assetBundle", StringComparison.OrdinalIgnoreCase)) return bundleName;
		if (bmConfiger != null && !string.IsNullOrEmpty(bmConfiger.bundleSuffix))
		{
			return bundleName + "." + bmConfiger.bundleSuffix;
		}
		return bundleName + ".assetBundle";
	}

	public GameObject GetGOWithLinkedBehaviours(WWW www, string path)
	{
		GameObject gameObject = null;
		if (www != null)
		{
			if (www.assetBundle != null)
			{
				gameObject = www.assetBundle.LoadAsset(path, typeof(GameObject)) as GameObject;
				if (gameObject != null)
				{
					LinkBehaviours(gameObject, path, www.assetBundle);
				}
				else
				{
					Debug.LogError("go is NULL!! Path: " + path);
				}
			}
			else
			{
				Debug.LogError("www.assetBundle is NULL!! Path: " + path);
			}
		}
		else
		{
			Debug.LogError("WWW is NULL!! Path: " + path);
		}
		return gameObject;
	}

	public void LinkBehavioursForMainAsset(GameObject mainAsset, AssetBundle bundle)
	{
		string text = mainAsset.name + "_JSON_Data";
		TextAsset jsonDataAsset = null;
		int num = 0;
		UnityEngine.Object[] array = bundle.LoadAllAssets(typeof(TextAsset));
		foreach (UnityEngine.Object obj in array)
		{
			if (obj.name == text)
			{
				if (num > 0)
				{
					throw new Exception(string.Format("Main asset '{0}' in bundle '{1}' has a duplicated name and cannot be deserialized.", mainAsset.name, bundle.name));
				}
				jsonDataAsset = obj as TextAsset;
				num++;
			}
		}
		LinkBehaviours(mainAsset, jsonDataAsset);
	}

	public void LinkBehaviours(GameObject go, string path, AssetBundle bundle)
	{
		string text = path;
		if (text.StartsWith("Assets/"))
		{
			text = text.Substring(text.IndexOf("/") + 1);
		}
		text += "_JSON_Data";
		TextAsset jsonDataAsset = bundle.LoadAsset(text, typeof(TextAsset)) as TextAsset;
		LinkBehaviours(go, jsonDataAsset);
	}

	private void LinkBehaviours(GameObject go, TextAsset jsonDataAsset)
	{
		if (jsonDataAsset != null)
		{
			Debug.Log(" -> Loading JSON data asset: " + jsonDataAsset.name);
			ComponentHelper.RemoveAllBehaviours(go, true);
			ComponentHelper.DeserializeObject(go, jsonDataAsset.text);
		}
	}

	public bool IsAssetCached(string bundleFile)
	{
		if (!string.IsNullOrEmpty(GetLocalBundlePath(QualifiedBundleName(bundleFile)))) return true;
		string noExt = Path.GetFileNameWithoutExtension(bundleFile);
		if (IsAssetInPackage(bundleFile))
		{
			return true;
		}
		if (buildStatesDict.ContainsKey(noExt))
		{
			return Caching.IsVersionCached(bundleFile, buildStatesDict[noExt].version);
		}
		return false;
	}

	public bool IsAssetInPackage(string bundleFile)
	{
		return bundlesInPackage.Contains(bundleFile);
	}

	private static string PlatformToSpamPort(BuildPlatform platform)
	{
		string text;
		switch (platform)
		{
		case BuildPlatform.IOS:
			text = "IOS";
			break;
		case BuildPlatform.Android:
			text = "Android_" + BMUrls.GetBestTextureFormatSupport();
			break;
		default:
			text = PlatformToSpamPort(BuildPlatform.IOS);
			text = PlatformToSpamPort(BuildPlatform.Android);
			Debug.LogWarning(string.Format("Unsupported targetted platform for asset bundles '{0}'. Defaulting to '{1}'.", platform.ToString(), text));
			break;
		}
		return text.ToLowerInvariant();
	}

	public string GetCardDefinititionImage(string dir)
	{
		return RenderData.IsUltraTablet ? (dir + "_uhd") : ((!RenderData.CheckIfHD()) ? (dir + "_sd") : (dir + "_hd"));
	}

	public string GetDefinititionImage(string dir)
	{
		return (!RenderData.CheckIfHD()) ? (dir + "_sd") : (dir + "_hd");
	}
}


