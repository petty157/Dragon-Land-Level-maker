using System;
using UnityEngine;

public class TextureReferenceController : AssetReferenceComponent
{
	public UITexture textObj;

	private static TextureReferenceController _instance;

	private Action _finishCallback;

	private Action _startCallback;

	private string _id = string.Empty;

	public static TextureReferenceController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UIController.Instance.GetComponent<TextureReferenceController>();
			}
			return _instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return _instance != null;
		}
	}

	public void DownloadTexture(string id, Action startCallback = null, Action finishCallback = null)
	{
		_startCallback = startCallback;
		_finishCallback = finishCallback;
		_id = id;
		DownloadAsset();
	}

	private void DownloadAsset()
	{
		if (DownloadManager.Instance.IsInBundle(_id))
		{
			UnityEngine.Object assetOrDownload = GetAssetOrDownload(_id, true, 1);
			if (assetOrDownload != null)
			{
				textObj.mainTexture = assetOrDownload as Texture;
				if (_finishCallback != null)
				{
					_finishCallback();
				}
			}
			else if (_startCallback != null)
			{
				_startCallback();
			}
		}
		else if (_finishCallback != null)
		{
			_finishCallback();
		}
	}

	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			textObj.mainTexture = loadedAsset as Texture;
			if (_finishCallback != null)
			{
				Action cb = _finishCallback;
				_finishCallback = null;
				cb();
			}
		}
	}

	public override void OnAssetFailed(string error)
	{
		base.OnAssetFailed(error);
		Debug.LogWarning("[TextureReferenceController] Asset download failed: " + _id + " (" + error + "). Calling finishCallback so UI doesn't hang.");
		if (_finishCallback != null)
		{
			Action cb = _finishCallback;
			_finishCallback = null;
			cb();
		}
	}

	public void RemoveCallbacks()
	{
		_startCallback = null;
		_finishCallback = null;
	}

	public Texture GetCachedTexture(string id)
	{
		if (textObj.mainTexture != null && id == textObj.mainTexture.name)
		{
			return textObj.mainTexture;
		}
		return null;
	}

	public void RemoveTexture()
	{
		if (textObj.mainTexture != null)
		{
			textObj.mainTexture = null;
		}
		RemoveReference();
	}
}
