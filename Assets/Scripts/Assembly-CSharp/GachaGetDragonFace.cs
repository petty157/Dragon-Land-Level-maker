using UnityEngine;

public class GachaGetDragonFace : AssetReferenceComponent
{
	public Material material;

	[HideInInspector]
	public SkinsDragon skinDragon;

	public string thumb;

	public void SetSkinDragon(SkinsDragon skin)
	{
		skinDragon = skin;
		thumb = skin.Thumb;
		Object assetOrDownload = GetAssetOrDownload(skin.Thumb, true, 1);
		if (assetOrDownload != null)
		{
			material.mainTexture = assetOrDownload as Texture;
		}
	}

	public void SetSkinDragon(string thumb)
	{
		Object assetOrDownload = GetAssetOrDownload(thumb, true, 1);
		if (assetOrDownload != null)
		{
			material.mainTexture = assetOrDownload as Texture;
		}
	}

	public override void OnAssetLoaded(Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			material.mainTexture = loadedAsset as Texture;
		}
	}
}
