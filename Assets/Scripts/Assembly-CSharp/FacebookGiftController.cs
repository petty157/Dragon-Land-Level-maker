using UnityEngine;

public class FacebookGiftController : MonoBehaviour
{
	public UISprite SpriteReward;

	public UITexture TextureReward;

	public UILabel AmountLabel;

	public void Init(ResourceData rd)
	{
		if (rd == null)
		{
			base.gameObject.SetActive(false);
			return;
		}
		switch (rd.TypeResource)
		{
		case GameResourcesManager.ResourceType.GEMS:
			SpriteReward.gameObject.SetActive(false);
			TextureReward.gameObject.SetActive(true);
			TextureReward.mainTexture = Resources.Load("ic_gem3d") as Texture2D;
			break;
		case GameResourcesManager.ResourceType.LIVES:
			SpriteReward.gameObject.SetActive(true);
			TextureReward.gameObject.SetActive(false);
			break;
		case GameResourcesManager.ResourceType.RED_CRYSTAL:
			SpriteReward.gameObject.SetActive(false);
			TextureReward.gameObject.SetActive(true);
			TextureReward.mainTexture = Resources.Load("ic_crystal_red3d") as Texture2D;
			break;
		}
		AmountLabel.SetText("x" + rd.Value);
	}
}
