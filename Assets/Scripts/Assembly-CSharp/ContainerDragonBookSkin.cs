using UnityEngine;

public class ContainerDragonBookSkin : AssetReferenceComponent
{
	public GameObject highlighted;

	public GameObject loadingSprite;

	public UITexture textureSkin;

	[HideInInspector]
	public SkinsDragon skinDragon;

	public string thumb;

	private void Init(string img)
	{
		thumb = img;
		if (!string.IsNullOrEmpty(thumb))
		{
			SetSkinDragon(thumb);
		}
	}

	public void SetSkinDragon(SkinsDragon skin)
	{
		if (skin != null)
		{
			skinDragon = skin;
			thumb = skin.Thumb;
			textureSkin.enabled = false;
			Object assetOrDownload = GetAssetOrDownload(skin.Thumb, true, 1);
			if (assetOrDownload != null)
			{
				textureSkin.mainTexture = assetOrDownload as Texture;
				DisableLoading();
			}
		}
	}

	public void SetSkinDragon(string thumb)
	{
		Object assetOrDownload = GetAssetOrDownload(thumb, true, 1);
		if (assetOrDownload != null)
		{
			textureSkin.mainTexture = assetOrDownload as Texture;
			DisableLoading();
		}
	}

	public override void OnAssetLoaded(Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			textureSkin.mainTexture = loadedAsset as Texture;
		}
		DisableLoading();
	}

	private void DisableLoading()
	{
		if (loadingSprite != null)
		{
			textureSkin.enabled = true;
			loadingSprite.SetActive(false);
		}
	}
}
