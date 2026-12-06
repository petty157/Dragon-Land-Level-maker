using System.Collections.Generic;
using UnityEngine;

public class TournamentGlobalCellController : MonoBehaviour
{
	public TypeRankingCell trc;

	public UILabel rankLabel;

	public UILabel nameLabel;

	public UILabel scoreLabel;

	public UISprite categoryTexture;

	public UILabel levelDragonLabel;

	public DragonFaceRace dragonFace;

	public List<Texture2D> categories;

	public UISprite userFrame;

	public int rankCell;

	private UISprite background;

	private SPScrollItemView spsciv;

	private RankingCellData rcd;

	private PopupMPTournamentInfoController mrc;

	public void Init(int rank, RankingCellData arcd, PopupMPTournamentInfoController amrc, string categ, bool fake = false)
	{
		mrc = amrc;
		rcd = arcd;
		rankCell = rank;
		rankLabel.SetText(PrototypeHelper.FormatValueWithPoints(arcd.position));
		nameLabel.SetText((arcd != null) ? arcd.GetDisplayName() : "Player");
		scoreLabel.SetText(PrototypeHelper.FormatValueWithPoints(arcd.points));
		levelDragonLabel.SetText(arcd.levelDragon.ToString());
		categoryTexture.spriteName = categ;
		if (userFrame != null)
		{
			userFrame.spriteName = ((rcd.id != HttpConnectionManager.Instance.UserId) ? "gr-otherbackground" : "gr-playerbackground");
		}
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(arcd.dragonID, arcd.skinID);
		if (dragonSkinByDragonIdAndSkinId != null)
		{
			dragonFace.SetThumbDragon(dragonSkinByDragonIdAndSkinId.Thumb);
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
