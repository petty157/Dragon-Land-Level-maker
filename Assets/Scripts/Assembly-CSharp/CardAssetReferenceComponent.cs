using UnityEngine;

public class CardAssetReferenceComponent : AssetReferenceComponent
{
	public UITexture Card;

	public GameObject loadingSprite;

	protected bool _unloadTexture;

	public override void OnAssetLoaded(Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			SetupCardTexture(loadedAsset as Texture);
			EnableLoading(false);
		}
	}

	public override void OnAssetFailed(string error)
	{
		base.OnAssetFailed(error);
		EnableLoading(false);
	}

	public void SetupCardTexture(string cardName, string defaultCardName, bool unloadTexture = true)
	{
		string cardDefinititionImage = DownloadManager.Instance.GetCardDefinititionImage(cardName);
		_unloadTexture = unloadTexture;
		if (DownloadManager.Instance.IsInBundle(cardDefinititionImage))
		{
			Object assetOrDownload = GetAssetOrDownload(cardDefinititionImage, true, 1);
			if (assetOrDownload != null)
			{
				SetupCardTexture(assetOrDownload as Texture);
				EnableLoading(false);
			}
			else
			{
				SetupCardTexture(Resources.Load(ResourcesFolderPathHelper.GetFullPath(defaultCardName, ResourcesFolderPathHelper.GamePlayCards)) as Texture);
				EnableLoading(true);
			}
		}
		else
		{
			Texture texture = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(cardName, ResourcesFolderPathHelper.GamePlayCards)) as Texture) ?? (Resources.Load(ResourcesFolderPathHelper.GetFullPath(defaultCardName, ResourcesFolderPathHelper.GamePlayCards)) as Texture);
			SetupCardTexture(texture);
			EnableLoading(false);
		}
	}

	private void SetupCardTexture(Texture texture)
	{
		Card.mainTexture = texture;
	}

	private void EnableLoading(bool enable)
	{
		if (loadingSprite != null)
		{
			loadingSprite.SetActive(enable);
		}
	}

	public void OverrideUnloadTexture(bool unload)
	{
		_unloadTexture = unload;
	}

	protected override void DestroyReference()
	{
		base.DestroyReference();
		if (_unloadTexture)
		{
			Resources.UnloadAsset(Card.mainTexture);
		}
	}
}
