public class SpawnResourceData
{
	public const int ItemSpawnedInvalidId = -1;

	public int LevelID { get; private set; }

	public int ResourceId { get; private set; }

	public ResourceData ResourceToSpawn { get; private set; }

	public SpawnResourceData(int levelID, int resourceId, ResourceData resourceToSpawn)
	{
		LevelID = levelID;
		ResourceId = resourceId;
		ResourceToSpawn = resourceToSpawn;
	}
}
