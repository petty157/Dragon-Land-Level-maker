using UnityEngine;

public class RewardListItem : MonoBehaviour
{
	public UISprite iconDragonFrame;

	public UITexture icon;

	public DragonIconController dragonFace;

	public UILabel amount;

	public UILabel resource;

	public void SetValues(string iconName, string amountName, string resourceName)
	{
		if (IsDragon(iconName))
		{
			iconDragonFrame.gameObject.SetActive(true);
			icon.gameObject.SetActive(false);
			dragonFace.SetSkinDragon(iconName);
		}
		else
		{
			iconDragonFrame.gameObject.SetActive(false);
			icon.gameObject.SetActive(true);
			Texture texture = Resources.Load(iconName) as Texture;
			if (texture != null)
			{
				if (IsIAP(iconName))
				{
					icon.height = 100;
				}
				else
				{
					icon.height = 75;
				}
				icon.mainTexture = texture;
			}
		}
		amount.SetKey(amountName);
		resource.SetKey(resourceName);
	}

	private bool IsIAP(string iconName)
	{
		return iconName.Contains("IAP");
	}

	private bool IsDragon(string iconName)
	{
		return iconName.Contains("dragon");
	}
}
