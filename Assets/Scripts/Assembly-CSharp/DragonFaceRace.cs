using UnityEngine;

public class DragonFaceRace : AssetReferenceComponent
{
	public UITexture Face;

	public void SetThumbDragon(string textureName)
	{
		Object assetOrDownload = GetAssetOrDownload(textureName, true, 1);
		if (assetOrDownload != null)
		{
			Face.mainTexture = assetOrDownload as Texture;
		}
	}

	public override void OnAssetLoaded(Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			Face.mainTexture = loadedAsset as Texture;
		}
	}
}
