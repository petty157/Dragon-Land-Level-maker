using UnityEngine;

public class PrefabReferenceComponent : AssetReferenceComponent
{
	public delegate void PrefabInstantiateDelegate();

	public string prefabDependent;

	public string prefabName;

	public string defaultPrefabName;

	private bool _defaultPrefabLoaded;

	private bool _isDownloadedDragonGameBundle;

	protected GameObject _prefabClone;

	private string _prefabDependentAssetBundleName = string.Empty;

	public bool IsDefaultPrefabLoaded
	{
		get
		{
			return _defaultPrefabLoaded;
		}
	}

	public bool IsAssetReadyAndCached
	{
		get
		{
			return _isDownloadedDragonGameBundle && base.IsAssetLoaded;
		}
	}

	public event PrefabInstantiateDelegate PrefabInstantiateEvent;

	public event AssetLoadedDelegate AssetDependentEvent;

	private void Awake()
	{
		LoadPrefab();
	}

	private string GetPrefabName()
	{
		if (!string.IsNullOrEmpty(prefabName))
		{
			if (!string.IsNullOrEmpty(defaultPrefabName))
			{
				if (AssetBundleManager.Instance.IsAssetReady(prefabName))
				{
					_defaultPrefabLoaded = false;
					return prefabName;
				}
				_defaultPrefabLoaded = true;
				return defaultPrefabName;
			}
			_defaultPrefabLoaded = false;
			return prefabName;
		}
		if (!string.IsNullOrEmpty(defaultPrefabName))
		{
			_defaultPrefabLoaded = true;
			return defaultPrefabName;
		}
		Debug.LogError("PrefabReferenceComponent : missing prefab and default prefab");
		return null;
	}

	private void LoadPrefab()
	{
		if (!string.IsNullOrEmpty(prefabDependent))
		{
			_prefabDependentAssetBundleName = DownloadManager.Instance.AddBundleSuffix(prefabDependent);
		}
		_isDownloadedDragonGameBundle = string.IsNullOrEmpty(_prefabDependentAssetBundleName) || DownloadManager.Instance.IsAssetCached(_prefabDependentAssetBundleName);
		string text = GetPrefabName();
		if (!string.IsNullOrEmpty(text))
		{
			Object assetOrDownload = GetAssetOrDownload(text, false, 5);
			if (assetOrDownload != null)
			{
				InstantiatePrefab(assetOrDownload);
			}
		}
		if (!_isDownloadedDragonGameBundle && DownloadManager.IsValid)
		{
			DownloadManager.Instance.RegisterDownloadAndNotify(_prefabDependentAssetBundleName, base.gameObject, TryLoadAssetDependentEvent);
		}
	}

	public override void OnAssetLoaded(Object loadedAsset)
	{
		SetAssetObject(loadedAsset);
		if (loadedAsset != null && _prefabClone == null)
		{
			InstantiatePrefab(loadedAsset);
		}
		DispatchAssetLoaded();
	}

	private void InstantiatePrefab(Object loadedAsset)
	{
		if (_prefabClone != null)
		{
			Object.Destroy(_prefabClone);
			_prefabClone = null;
		}
		_prefabClone = Object.Instantiate(loadedAsset) as GameObject;
		_prefabClone.transform.parent = base.transform;
		_prefabClone.transform.ChangeLayerAndChildrens(base.gameObject.layer);
		_prefabClone.transform.localPosition = Vector3.zero;
		_prefabClone.transform.localScale = Vector3.one;
		_prefabClone.transform.localRotation = Quaternion.identity;
		PreparePrefab();
		if (this.PrefabInstantiateEvent != null)
		{
			this.PrefabInstantiateEvent();
		}
		TryLoadAssetDependentEvent();
	}

	private void TryLoadAssetDependentEvent()
	{
		_isDownloadedDragonGameBundle = true;
		if (this.AssetDependentEvent != null && IsAssetReadyAndCached)
		{
			this.AssetDependentEvent();
			this.AssetDependentEvent = null;
		}
	}

	protected virtual void PreparePrefab()
	{
	}

	private void OnDisable()
	{
		if (DownloadManager.IsValid)
		{
			DownloadManager.Instance.UnregisterDownloadAndNotify(base.gameObject);
		}
	}
}
