public struct CollectableMapItemInfo
{
	public int ItemId { get; private set; }

	public int SpawnPoint { get; private set; }

	public CollectableMapItemInfo(int itemId, int spawnPoint) : this()
	{
		ItemId = itemId;
		SpawnPoint = spawnPoint;
	}
}
