public class PotionItem
{
	public const int SmallPotionId = 0;

	public const int MediumPotionId = 1;

	public const int BigPotionId = 2;

	private static readonly string[] PotionNames = new string[3] { "xp1", "xp2", "xp3" };

	public int ID { get; private set; }

	public string Name { get; private set; }

	public int Experience { get; private set; }

	public string Image { get; private set; }

	public string Prefab { get; private set; }

	public ResourceData Cost { get; private set; }

	public bool InShop { get; private set; }

	public string PrefabGUI { get; private set; }

	public string ResourceImage { get; private set; }

	public PotionItem(int id, string name, int experience, string image, string prefab, ResourceData cost, bool inShop, string prefabGUI, string resourceImage)
	{
		ID = id;
		Name = name;
		Experience = experience;
		Image = image;
		Prefab = prefab;
		Cost = cost;
		InShop = inShop;
		PrefabGUI = prefabGUI;
		ResourceImage = resourceImage;
	}

	public static string GetPotionName(int potionId)
	{
		if (potionId < 0 || potionId > 2)
		{
			return string.Empty;
		}
		return PotionNames[potionId];
	}
}
