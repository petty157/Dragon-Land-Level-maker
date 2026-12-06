public class GameResourcesManager
{
	public enum ResourceType
	{
		NONE = -1,
		GOLD = 0,
		GEMS = 1,
		BRICKS = 2,
		LIVES = 3,
		POTION = 4,
		ENERGY = 5,
		BOOSTER = 6,
		DRAGON = 7,
		SKIN = 8,
		RED_CRYSTAL = 9,
		BLUE_CRYSTAL = 10,
		KEY = 11,
		POTION_EXPERIENCE = 12,
		CHALLENGE_POINT = 13,
		MULTIPLE_GOLD = 14
	}

	public const string GOLD = "g";

	public const string GEMS = "c";

	public const string BOOSTER = "booster";

	public const string BRICKS = "bricks";

	public const string LIVES = "lives";

	public const string ENERGY = "energy";

	public const string DRAGON = "dragon";

	public const string SKIN = "skin";

	public const string RED_CRYSTAL = "rc";

	public const string BLUE_CRYSTAL = "bc";

	public const string POTION = "potion";

	public const string KEY = "key";

	public const string POTION_EXPERIENCE = "xp";

	public const string MULTIPLE_GOLD = "mg";

	public static float InGameGetLocalScale(ResourceType type)
	{
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
		return resourceFromType.LocalScale;
	}

	public static bool UseLabelToNotificate(ResourceType type)
	{
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
		return resourceFromType.UseLabelWhenCatch;
	}

	public static string GetResourceLocalized(ResourceData resourceData)
	{
		return (GemCurrencyMult.DisplayValue(resourceData) != 1) ? GetResourceNameLocalizedPlural(resourceData) : GetResourceNameLocalizedSingular(resourceData);
	}

	public static string GetResourceNameLocalizedSingular(ResourceData resourceData)
	{
		string empty = string.Empty;
		if (resourceData.TypeResource == ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			return ServiceLocator.Instance.LocalizationManager.GetWord(itemById.Name);
		}
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
		return ServiceLocator.Instance.LocalizationManager.GetWord(resourceFromType.LocalizationStringSingular);
	}

	public static string GetResourceNameLocalizedPlural(ResourceData resourceData)
	{
		string empty = string.Empty;
		if (resourceData.TypeResource == ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			return ServiceLocator.Instance.LocalizationManager.GetWord(itemById.Name);
		}
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
		return ServiceLocator.Instance.LocalizationManager.GetWord(resourceFromType.LocalizationStringPlural);
	}

	public static string GetResourceNotLocalized(ResourceData resourceData)
	{
		return (GemCurrencyMult.DisplayValue(resourceData) != 1) ? GetResourceNameNotLocalizedPlural(resourceData) : GetResourceNameNotLocalizedSingular(resourceData);
	}

	public static string GetResourceNameNotLocalized(ResourceData resourceData, int value)
	{
		return (value != 1) ? GetResourceNameNotLocalizedPlural(resourceData) : GetResourceNameNotLocalizedSingular(resourceData);
	}

	public static string GetResourceNameNotLocalizedSingular(ResourceData resourceData)
	{
		string empty = string.Empty;
		if (resourceData.TypeResource == ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			return itemById.Name;
		}
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
		return resourceFromType.LocalizationStringSingular;
	}

	public static string GetResourceNameNotLocalizedPlural(ResourceData resourceData)
	{
		string empty = string.Empty;
		if (resourceData.TypeResource == ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(resourceData.Type);
			return itemById.Name;
		}
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
		return resourceFromType.LocalizationStringPlural;
	}

	public static string GetPrefab(ResourceType type, int id = 0)
	{
		string empty = string.Empty;
		if (type == ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(id);
			empty = ResourcesFolderPathHelper.GetFullPath(itemById.PrefabName, ResourcesFolderPathHelper.BOOSTERS);
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
			empty = resourceFromType.Prefab;
		}
		if (!string.IsNullOrEmpty(empty))
		{
			empty = ResourcesFolderPathHelper.GetFullPath(empty, ResourcesFolderPathHelper.COLLECTABLES);
		}
		return empty;
	}

	public static string GetUIPrefab(ResourceType type, int id = 0)
	{
		string empty = string.Empty;
		if (type == ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(id);
			empty = itemById.PrefabGUIName;
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
			empty = resourceFromType.PrefabUI;
		}
		return ResourcesFolderPathHelper.GetFullPath(empty, ResourcesFolderPathHelper.COLLECTABLES);
	}

	public static string GetGachaPrefab(ResourceType type, int id = 0)
	{
		string empty = string.Empty;
		if (type == ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(id);
			if (itemById == null || string.IsNullOrEmpty(itemById.PrefabGUIName))
			{
				return string.Empty;
			}
			empty = itemById.PrefabGUIName;
		}
		else
		{
			GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
			if (resourceFromType == null || string.IsNullOrEmpty(resourceFromType.PrefabGacha))
			{
				return string.Empty;
			}
			empty = resourceFromType.PrefabGacha;
		}
		return ResourcesFolderPathHelper.GetFullPath(empty, ResourcesFolderPathHelper.COLLECTABLES);
	}

	public static string GetBoosterIconResourceByType(PowerUpType itemType)
	{
		string result = string.Empty;
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemType, PowerUpCategory.PREMIUM);
		if (powerUpItem != null)
		{
			result = powerUpItem.SpriteName;
		}
		return result;
	}

	public static string GetIconResource(ResourceData resourceData)
	{
		string empty = string.Empty;
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(resourceData.TypeResource);
		return resourceFromType.IconResource;
	}

	public static string GetIconResource(ResourceType type, int id = 0)
	{
		string empty = string.Empty;
		GameResourcesData resourceFromType = GameData.Instance.GetResourceFromType(type);
		return resourceFromType.IconResource;
	}

	public static ResourceType ConversionJsonToResource(string key)
	{
		if ("g".Equals(key))
		{
			return ResourceType.GOLD;
		}
		if ("c".Equals(key))
		{
			return ResourceType.GEMS;
		}
		return ResourceType.GOLD;
	}

	public static string GetResourceByKey(string key)
	{
		return GetIconResource(ConversionJsonToResource(key));
	}
}
