public class CollectableItemsLevelData
{
	private int _lvlId;

	private int _collectableItemId;

	private int _spawnPoint;

	public int lvlId
	{
		get
		{
			return _lvlId;
		}
	}

	public int CollectableItemId
	{
		get
		{
			return _collectableItemId;
		}
	}

	public int SpawnPoint
	{
		get
		{
			return _spawnPoint;
		}
	}

	public CollectableItemsLevelData(int lvlId, int collectableItemId, int spawnPoint)
	{
		_lvlId = lvlId;
		_collectableItemId = collectableItemId;
		_spawnPoint = spawnPoint;
	}
}
