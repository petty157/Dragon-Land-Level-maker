using UnityEngine;

public class FastTrackSocialCellController : MonoBehaviour
{
	public FriendPortrait Thumbnail;

	public UILabel nameLabel;

	public UILabel pointsLabel;

	private Color yellow = new Color(0.9411765f, 0.70980394f, 0f);

	public void SetInfo(RankingCellData rcd)
	{
		if (!string.IsNullOrEmpty(rcd.provider))
		{
			Thumbnail.SetFriend(rcd.provider, rcd.externalID.ToString());
		}
		else
		{
			TextureDownloader textureDownloader = Thumbnail.gameObject.AddComponent<TextureDownloader>();
			Thumbnail.enabled = false;
			textureDownloader.LoadingSprite = Thumbnail.LoadingObj;
			textureDownloader.TextureObject = Thumbnail.PortraitTexture;
			textureDownloader.SetTexture("dragon_no_thumbnail");
		}
		nameLabel.SetText(rcd.name);
		pointsLabel.SetText(rcd.points.ToString());
		if (rcd.id == ServiceLocator.Instance.HttpManager.UserId)
		{
			nameLabel.color = yellow;
			pointsLabel.color = yellow;
		}
	}
}
