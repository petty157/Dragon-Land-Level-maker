using UnityEngine;

public class AssetReferenceComponent : MonoBehaviour
{
	public delegate void AssetLoadedDelegate();

	private string _assetId;

	private string _error;

	private Object _asset;

	public bool IsAssetLoaded
	{
		get
		{
			return _asset != null;
		}
	}

	public string Error
	{
		get
		{
			return _error;
		}
	}

	public event AssetLoadedDelegate AssetLoadedEvent;

	public Object GetAssetOrDownload(string assetId, bool loadMainAsset, int priority)
	{
		if (!string.IsNullOrEmpty(_assetId))
		{
			if (_assetId.Equals(assetId))
			{
				return (!IsAssetLoaded) ? null : _asset;
			}
			RemoveReference();
		}
		SetAssetId(assetId);
		if (string.IsNullOrEmpty(assetId))
		{
			return null;
		}
		Object asset = AssetBundleManager.Instance.GetAsset(_assetId, this);
		if (asset != null)
		{
			SetAssetObject(asset);
			return asset;
		}
		Object localRes = Resources.Load(_assetId);
		if (localRes == null)
		{
			localRes = Resources.Load(System.IO.Path.GetFileNameWithoutExtension(_assetId));
		}
		if (localRes != null)
		{
			SetAssetObject(localRes);
			return localRes;
		}
		if (AssetBundleManager.Instance.HasError(_assetId))
		{
			_error = AssetBundleManager.Instance.Error(_assetId);
		}
		else
		{
			AssetBundleManager.Instance.DownloadAsset(_assetId, loadMainAsset, false, priority, this);
		}
		return null;
	}

	private void SetAssetId(string assetId)
	{
		_assetId = assetId;
		_asset = null;
		_error = null;
	}

	protected void SetAssetObject(Object obj)
	{
		_asset = obj;
	}

	protected void RemoveReference()
	{
		if (!string.IsNullOrEmpty(_assetId))
		{
			if (AssetBundleManager.Instance != null)
			{
				AssetBundleManager.Instance.RemoveAssetReference(_assetId, this);
			}
			_assetId = string.Empty;
			_asset = null;
		}
	}

	private void OnDestroy()
	{
		DestroyReference();
	}

	protected virtual void DestroyReference()
	{
		RemoveReference();
	}

	public virtual void OnAssetLoaded(Object loadedAsset)
	{
		SetAssetObject(loadedAsset);
		DispatchAssetLoaded();
	}

	public virtual void OnAssetFailed(string error)
	{
		_error = error;
	}

	protected void DispatchAssetLoaded()
	{
		if (this.AssetLoadedEvent != null)
		{
			this.AssetLoadedEvent();
		}
	}
}
