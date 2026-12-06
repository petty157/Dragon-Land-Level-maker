using UnityEngine;

public class DragonIconController : AssetReferenceComponent
{
	public GameObject loadingSprite;

	public UITexture textureSkin;

	[HideInInspector]
	public SkinsDragon skinDragon;

	public string thumb;

	public void SetDragon(int dragonId)
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonId);
		if (dragonOwnedById != null)
		{
			SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonOwnedById.Id, dragonOwnedById.SelectedSkin));
		}
		else
		{
			SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, 0));
		}
	}

	public void SetSkinDragon(SkinsDragon skin)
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
			loadingSprite.SetActive(false);
		}
		textureSkin.enabled = true;
	}
}
