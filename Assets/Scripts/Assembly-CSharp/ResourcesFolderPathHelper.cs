using System.Text;

public static class ResourcesFolderPathHelper
{
	public static readonly string ENEMY = "Enemies/";

	public static readonly string ENEMY_ICONS_BOSSES = "Enemies/Icons_Bosses/";

	public static readonly string ENEMY_PARTICLES = "Enemies/Particles/";

	public static readonly string DRAGONS = "Dragons/";

	public static readonly string BOXES = "Gameplay/Boxes/";

	public static readonly string BOOSTERS = "Gameplay/Boosters/";

	public static readonly string GAME_MODES = "Gameplay/GameModes/";

	public static readonly string CAMERAS = "Gameplay/Cameras/";

	public static readonly string SPAWNERS = "Gameplay/Spawners/";

	public static readonly string COINS = "Gameplay/Coins/";

	public static readonly string COLLECTABLES = "Gameplay/Spawners/Collectables/";

	public static readonly string TRAPS = "Traps/";

	public static readonly string PROJECTILES = "Projectiles/";

	public static readonly string UI = "Interface/UI/";

	public static readonly string GamePlayCards = "GamePlayCards/";

	private static StringBuilder _stringBuilder = new StringBuilder();

	public static string GetFullPath(string namePrefab, string path)
	{
		return CompoundString(path, namePrefab);
	}

	private static string CompoundString(string path, string namePrefab)
	{
		_stringBuilder.Length = 0;
		_stringBuilder.Append(path);
		_stringBuilder.Append(namePrefab);
		return _stringBuilder.ToString();
	}
}
