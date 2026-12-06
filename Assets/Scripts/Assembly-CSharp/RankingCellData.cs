public class RankingCellData
{
	public ulong id;

	public string name;

	public int position = -1;

	public int points = -1;

	public int levelDragon;

	public int dragonID;

	public int skinID;

	public int promotion;

	public ulong fastTrackLastScoreTS;

	public string provider;

	public ulong externalID;

	public int campaignLastNode;

	public bool fake;

	public MPCategory category;

	public string GetDisplayName()
	{
		if (!string.IsNullOrEmpty(name) && name != "UNKNOWN")
		{
			return name;
		}
		if (HttpConnectionManager.Instance != null && id == HttpConnectionManager.Instance.UserId)
		{
			string myName = HttpConnectionManager.Instance.GetUserName();
			if (!string.IsNullOrEmpty(myName))
			{
				return myName;
			}
			if (UserState.Instance != null && !string.IsNullOrEmpty(UserState.Instance.UserName))
			{
				return UserState.Instance.UserName;
			}
		}
		if (id != 0)
		{
			return "User #" + id;
		}
		return "Player";
	}
}
