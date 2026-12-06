using System.Collections.Generic;
using UnityEngine;

public class RankingCellController : MonoBehaviour
{
	public TypeRankingCell trc;

	public UILabel rankLabel;

	public UILabel nameLabel;

	public UILabel scoreLabel;

	public UILabel episodeLabel;

	public UISprite campaignSprite;

	public UISprite fastTrackSprite;

	public UISprite multiplayerSprite;

	public FriendPortrait playerThumbnail;

	public UISprite rankSprite;

	public UISprite userFrame;

	public int rankCell;

	private RankingType rankingType;

	private UISprite background;

	private SPScrollItemView spsciv;

	private RankingCellData rcd;

	private FullScreenRanking fsr;

	public void Init(int rank, RankingCellData arcd, FullScreenRanking afsr, RankingType rType, bool fake = false)
	{
		fsr = afsr;
		rankingType = rType;
		rcd = arcd;
		rankCell = rank;
		if (rcd == null) return;
		if (rankLabel != null) rankLabel.SetText(PrototypeHelper.FormatValueWithPoints(rcd.position));
		bool isMe = (HttpConnectionManager.Instance != null && rcd.id == HttpConnectionManager.Instance.UserId);
		string displayName = rcd.GetDisplayName();
		if (nameLabel != null)
		{
			if (nameLabel.bitmapFont == null && nameLabel.trueTypeFont == null)
			{
				nameLabel.bitmapFont = Resources.Load<UIFont>("latin/Latin");
			}
			nameLabel.gameObject.SetActive(true);
			nameLabel.SetText(displayName);
		}
		if (scoreLabel != null) scoreLabel.SetText(PrototypeHelper.FormatValueWithPoints(rcd.points));
		if (playerThumbnail != null)
		{
			if (playerThumbnail.LoadingObj != null) playerThumbnail.LoadingObj.SetActive(true);
			if (playerThumbnail.PortraitTexture != null) playerThumbnail.PortraitTexture.mainTexture = null;
			if (!string.IsNullOrEmpty(rcd.provider) && !fake)
			{
				playerThumbnail.SetFriend(rcd.provider, rcd.externalID.ToString());
			}
			else if (!fake)
			{
				TextureDownloader textureDownloader = playerThumbnail.gameObject.GetComponent<TextureDownloader>();
				if (textureDownloader == null)
				{
					textureDownloader = playerThumbnail.gameObject.AddComponent<TextureDownloader>();
				}
				playerThumbnail.enabled = false;
				textureDownloader.LoadingSprite = playerThumbnail.LoadingObj;
				textureDownloader.TextureObject = playerThumbnail.PortraitTexture;
				textureDownloader.SetTexture("dragon_no_thumbnail");
			}
		}
		if (campaignSprite != null && campaignSprite.gameObject != null)
			campaignSprite.gameObject.SetActive(rankingType == RankingType.CAMPAIGN || rankingType == RankingType.CAMPAIGN_FRIENDS);
		if (fastTrackSprite != null && fastTrackSprite.gameObject != null)
			fastTrackSprite.gameObject.SetActive(rankingType == RankingType.FAST_TRACK || rankingType == RankingType.FAST_TRACK_FRIENDS);
		if (multiplayerSprite != null && multiplayerSprite.gameObject != null)
			multiplayerSprite.gameObject.SetActive(rankingType == RankingType.MP_GLOBAL || rankingType == RankingType.MP_GLOBAL_FRIENDS);
		if (episodeLabel != null && episodeLabel.gameObject != null)
		{
			episodeLabel.gameObject.SetActive(rankingType == RankingType.CAMPAIGN || rankingType == RankingType.CAMPAIGN_FRIENDS || rankingType == RankingType.FAST_TRACK || rankingType == RankingType.FAST_TRACK_FRIENDS);
			if (rankingType == RankingType.CAMPAIGN || rankingType == RankingType.CAMPAIGN_FRIENDS)
			{
				KeyValuePair<int, int> episodeLevelFromID = (GameData.Instance != null) ? GameData.Instance.GetEpisodeLevelFromID(rcd.campaignLastNode) : new KeyValuePair<int, int>(1, 1);
				episodeLabel.SetKey("tid_ranking_level", false, episodeLevelFromID.Key.ToString(), episodeLevelFromID.Value.ToString());
			}
			else
			{
				string empty = string.Empty;
				empty = ((rcd.fastTrackLastScoreTS == 0L) ? "tid_ranking_today" : ((rcd.fastTrackLastScoreTS != 1) ? "tid_ranking_x_days" : "tid_ranking_x_day_single"));
				episodeLabel.SetKey(empty, false, rcd.fastTrackLastScoreTS.ToString());
			}
		}
		if (rankSprite != null && rankSprite.gameObject != null)
		{
			rankSprite.gameObject.SetActive(rankingType == RankingType.MP_GLOBAL || rankingType == RankingType.MP_GLOBAL_FRIENDS);
			if (rankingType == RankingType.MP_GLOBAL || rankingType == RankingType.MP_GLOBAL_FRIENDS)
			{
				rankSprite.spriteName = GetCategoryTexture(rcd.category);
			}
		}
		spsciv = base.gameObject.GetComponent<SPScrollItemView>();
		if (spsciv != null)
		{
			spsciv.verifyVisibilityDel = VerifyVisibility;
			background = spsciv.backgroundSprite;
			if (userFrame != null)
			{
				userFrame.spriteName = ((!isMe && !fake) ? "gr-friendsbackground" : "gr-playerbackground");
			}
		}
	}

	public void SetThumbnail(Texture thumbText)
	{
		if (playerThumbnail != null)
		{
			if (playerThumbnail.LoadingObj != null) playerThumbnail.LoadingObj.SetActive(false);
			if (playerThumbnail.PortraitTexture != null) playerThumbnail.PortraitTexture.mainTexture = thumbText;
		}
	}

	public string GetCategoryTexture(MPCategory categ)
	{
		switch (categ)
		{
		case MPCategory.BRONZE:
			return "ic-bronze";
		case MPCategory.SILVER:
			return "ic-silver";
		case MPCategory.GOLD:
			return "ic-gold";
		default:
			return null;
		}
	}

	public bool VerifyVisibility()
	{
		if (spsciv == null || spsciv.panel == null)
		{
			return false;
		}
		bool flag = spsciv.panel.IsVisible(background);
		if (rcd != null && HttpConnectionManager.Instance != null && rcd.id == HttpConnectionManager.Instance.UserId)
		{
			if (flag)
			{
				if (fsr != null) fsr.ShownCellHidden(base.gameObject);
			}
			else
			{
				if (fsr != null) fsr.ShownCellHidden(null);
			}
		}
		return flag;
	}
}
