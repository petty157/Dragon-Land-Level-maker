public class OverrideDragonsLevelsData
{
	public int LevelId { get; private set; }

	public int DragonIdOverride { get; private set; }

	public OverrideDragonsLevelsData(int levelId, int dragonIdOverride)
	{
		LevelId = levelId;
		DragonIdOverride = dragonIdOverride;
	}
}
