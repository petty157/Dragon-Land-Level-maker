using UnityEngine;

public class TournamentCellController : MonoBehaviour
{
	public TypeRankingCell trc;

	public UILabel rankLabel;

	public UILabel nameLabel;

	public UILabel scoreLabel;

	public UILabel rewardLabel;

	public UISprite rewardSprite;

	public UILabel levelDragonLabel;

	public DragonFaceRace dragonFace;

	public UISprite promoteSprite;

	public UISprite demoteSprite;

	public UISprite equalSprite;

	public UISprite userFrame;

	public int rankCell;

	private UISprite background;

	private SPScrollItemView spsciv;

	private RankingCellData rcd;

	private PopupMPTournamentInfoController mrc;

	public void Init(int rank, RankingCellData arcd, PopupMPTournamentInfoController amrc, bool previous, bool fake = false)
	{
		mrc = amrc;
		rcd = arcd;
		rankCell = rank;
		rankLabel.SetText(PrototypeHelper.FormatValueWithPoints(rcd.position));
		nameLabel.SetText((rcd != null) ? rcd.GetDisplayName() : "Player");
		scoreLabel.SetText(PrototypeHelper.FormatValueWithPoints(rcd.points));
		levelDragonLabel.SetText(rcd.levelDragon.ToString());
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(arcd.dragonID, arcd.skinID);
		if (dragonSkinByDragonIdAndSkinId != null)
		{
			dragonFace.SetThumbDragon(dragonSkinByDragonIdAndSkinId.Thumb);
		}
		PosReward posReward = ((!previous) ? GameData.Instance.GetCurrentTournamentCategory(rcd.category).GetPosReward(rcd.position) : GameData.Instance.GetPreviousTournament().Categories[rcd.category].GetPosReward(rcd.position));
		if (posReward != null && posReward.rewards.Count > 0)
		{
			rewardLabel.SetText(PrototypeHelper.FormatValueWithPoints(posReward.rewards[0].Value));
			rewardSprite.spriteName = GameResourcesManager.GetIconResource(posReward.rewards[0]);
		}
		else
		{
			rewardLabel.Clear();
			rewardSprite.spriteName = string.Empty;
		}
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(rcd.category, previous ? MPTournamentStates.LAST : MPTournamentStates.TOURNAMENT));
		if (userRankingData != null)
		{
			promoteSprite.gameObject.SetActive(rcd.id == userRankingData.id && rcd.promotion == 0 && rcd.category != MPCategory.GOLD);
			demoteSprite.gameObject.SetActive(rcd.id == userRankingData.id && rcd.promotion == 2 && rcd.category != MPCategory.BRONZE);
			equalSprite.gameObject.SetActive(rcd.id == userRankingData.id && rcd.promotion == 1);
		}
		else
		{
			promoteSprite.gameObject.SetActive(false);
			demoteSprite.gameObject.SetActive(false);
			equalSprite.gameObject.SetActive(false);
		}
		spsciv = base.gameObject.GetComponent<SPScrollItemView>();
		if (!(spsciv == null))
		{
			spsciv.verifyVisibilityDel = VerifyVisibility;
			background = base.gameObject.GetComponent<SPScrollItemView>().backgroundSprite;
			if (userFrame != null)
			{
				userFrame.spriteName = ((rcd.id != HttpConnectionManager.Instance.UserId) ? "gr-otherbackground" : "gr-playerbackground");
			}
		}
	}

	public bool VerifyVisibility()
	{
		if (spsciv == null || spsciv.panel == null)
		{
			return false;
		}
		bool flag = spsciv.panel.IsVisible(background);
		if (rcd.id == HttpConnectionManager.Instance.UserId)
		{
			if (flag)
			{
				mrc.ShownCellHidden(base.gameObject);
			}
			else
			{
				mrc.ShownCellHidden(null);
			}
		}
		return flag;
	}
}
