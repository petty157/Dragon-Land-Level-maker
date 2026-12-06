using UnityEngine;

public class TournamentRewardCellController : MonoBehaviour
{
	public TypeRankingCell trc;

	public UILabel rankGeneric;

	public UILabel rankTop3;

	public UISprite medalSprite;

	public UISprite rewardSprite;

	public UILabel rewardAmount;

	public UISprite userFrame;

	public int rankCell;

	private UISprite background;

	private SPScrollItemView spsciv;

	private PopupMPTournamentInfoController mrc;

	private PosReward rcd;

	private int numCellPlayer = -2;

	private int index;

	public void Init(int aindex, int rankPlayer, PosReward arcd, PopupMPTournamentInfoController amrc, MPCategory categ, bool fake = false)
	{
		mrc = amrc;
		rcd = arcd;
		rankCell = rankPlayer;
		index = aindex;
		bool flag = rankPlayer >= rcd.From && rankPlayer <= rcd.To;
		if (flag)
		{
			numCellPlayer = index;
		}
		else
		{
			numCellPlayer = -2;
		}
		if (userFrame != null)
		{
			userFrame.spriteName = ((!flag) ? "gr-otherbackground" : "gr-playerbackground");
		}
		bool flag2 = rcd.To > 3;
		rankGeneric.enabled = flag2;
		rankTop3.enabled = !flag2;
		medalSprite.enabled = !flag2;
		if (!flag2)
		{
			rankTop3.SetKey(DLUtils.GetPositionString(rcd.To));
			switch (rcd.To)
			{
			case 1:
				medalSprite.spriteName = "ic-medal1-gold";
				break;
			case 2:
				medalSprite.spriteName = "ic-medal2-silver";
				break;
			case 3:
				medalSprite.spriteName = "ic-medal3-bronze";
				break;
			}
		}
		else
		{
			rankGeneric.SetText(PrototypeHelper.FormatValueWithPoints(rcd.From) + "-" + PrototypeHelper.FormatValueWithPoints(rcd.To));
		}
		rewardSprite.spriteName = GameResourcesManager.GetIconResource(rcd.rewards[0]);
		rewardAmount.SetText(PrototypeHelper.FormatValueWithPoints(rcd.rewards[0].Value));
		if (fake)
		{
		}
		spsciv = base.gameObject.GetComponent<SPScrollItemView>();
		if (!(spsciv == null))
		{
			spsciv.verifyVisibilityDel = VerifyVisibility;
			background = base.gameObject.GetComponent<SPScrollItemView>().backgroundSprite;
		}
	}

	public bool VerifyVisibility()
	{
		if (spsciv == null || spsciv.panel == null)
		{
			return false;
		}
		bool flag = spsciv.panel.IsVisible(background);
		if (numCellPlayer == index)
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
