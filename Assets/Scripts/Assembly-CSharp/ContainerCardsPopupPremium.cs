public class ContainerCardsPopupPremium : CardAssetReferenceComponent
{
	public void InitCards(CampaignPhaseUserState campaign, string episodeId, bool needUnlockCard)
	{
		CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(episodeId);
		string cardName = campaign2.CardName;
		if (NodeMapHelper.IsPremiumEpisodeLock(campaign2.Id, campaign) && needUnlockCard)
		{
			cardName = NodeMapHelper.SetupPremiumEpisodeCardName(cardName);
		}
		SetupCardTexture(cardName, "card_little_coming_soon", false);
	}
}
