public class RewardsData
{
	public float LevelCompletionTime;

	public int PlayerCoins;

	public int CoinsCollectedInLevel;

	public int TotalCoinsEarned
	{
		get
		{
			int itemsCollected = EndLevelInfo.Instance.GameMode.GetItemsCollected();
			int num = CoinsCollectedInLevel - itemsCollected;
			return num + (int)((float)num * CoinsGainedByDragonSkin);
		}
	}

	public int PartialCoinsEarned
	{
		get
		{
			int itemsCollected = EndLevelInfo.Instance.GameMode.GetItemsCollected();
			return CoinsCollectedInLevel - itemsCollected;
		}
	}

	public float CoinsGainedByDragonSkin
	{
		get
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
			SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(UserState.Instance.CurrentDragonID, dragonOwnedById.SelectedSkin);
			return (dragonSkinByDragonIdAndSkinId.BonusType != DragonBonusEffects.GOLD) ? 0f : dragonSkinByDragonIdAndSkinId.Bonus;
		}
	}

	public int GemsCollected
	{
		get
		{
			int result = 0;
			if (EndLevelInfo.Instance.collectedItemsGenericCatched.ContainsKey(GameResourcesManager.ResourceType.GEMS))
			{
				result = EndLevelInfo.Instance.collectedItemsGenericCatched[GameResourcesManager.ResourceType.GEMS].Count;
			}
			return result;
		}
	}
}
