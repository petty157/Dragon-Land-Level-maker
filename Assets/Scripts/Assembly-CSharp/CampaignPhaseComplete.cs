public class CampaignPhaseComplete
{
	public GAMEMODE GameMode { get; private set; }

	public string CampaignId { get; private set; }

	public bool IsValid
	{
		get
		{
			return GameMode != GAMEMODE.NONE && !string.IsNullOrEmpty(CampaignId);
		}
	}

	public CampaignPhaseComplete(GAMEMODE gameMode, string campaignId)
	{
		GameMode = gameMode;
		CampaignId = campaignId;
	}

	public void Process()
	{
		GameMode = GAMEMODE.NONE;
		CampaignId = string.Empty;
	}
}
