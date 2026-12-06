using UnityEngine;

public class ContainerDragonRequired : AssetReferenceComponent
{
	public void SetThumbDragon(string thumb)
	{
		Object assetOrDownload = GetAssetOrDownload(thumb, true, 1);
		if (assetOrDownload != null)
		{
			base.gameObject.GetComponent<UITexture>().mainTexture = assetOrDownload as Texture;
		}
	}

	public override void OnAssetLoaded(Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			base.gameObject.GetComponent<UITexture>().mainTexture = loadedAsset as Texture;
		}
	}
}
