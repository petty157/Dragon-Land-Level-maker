public class LevelResourceSpawnPoint : ISpawnerElement
{
	protected override bool DestroyParent()
	{
		return true;
	}

	private void Start()
	{
		SpawnCoinIfPicked();
	}
}
