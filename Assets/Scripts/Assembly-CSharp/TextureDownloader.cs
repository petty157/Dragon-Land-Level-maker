using UnityEngine;

[RequireComponent(typeof(UITexture))]
public class TextureDownloader : AssetReferenceComponent
{
	public GameObject LoadingSprite;

	public UITexture TextureObject;

	public string TextureName;

	public void SetTexture(string aTextureName)
	{
		if (TextureObject == null)
		{
			TextureObject = GetComponent<UITexture>();
		}
		TextureName = aTextureName;
		TextureObject.enabled = false;
		Object assetOrDownload = GetAssetOrDownload(TextureName, true, 1);
		if (assetOrDownload != null)
		{
			TextureObject.mainTexture = assetOrDownload as Texture;
			DisableLoading();
		}
	}

	public override void OnAssetLoaded(Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			TextureObject.mainTexture = loadedAsset as Texture;
		}
		DisableLoading();
	}

	private void DisableLoading()
	{
		if (LoadingSprite != null)
		{
			LoadingSprite.SetActive(false);
		}
		if (TextureObject != null)
		{
			TextureObject.enabled = true;
		}
	}
}
