using System;

public class GameResourcesData
{
	public GameResourcesManager.ResourceType ResourceType { get; private set; }

	public string LocalizationStringSingular { get; private set; }

	public string LocalizationStringPlural { get; private set; }

	public string Prefab { get; private set; }

	public string PrefabUI { get; private set; }

	public string PrefabGacha { get; private set; }

	public string IconResource { get; private set; }

	public float LocalScale { get; private set; }

	public bool UseLabelWhenCatch { get; private set; }

	public GameResourcesData(string resourceType, string localizationStringSingular, string localizationStringPlural, string prefab, string prefabUI, string prefabGacha, string iconResource, float localScale, bool useLabelWhenCatch)
	{
		ResourceType = (GameResourcesManager.ResourceType)(int)Enum.Parse(typeof(GameResourcesManager.ResourceType), resourceType);
		LocalizationStringSingular = localizationStringSingular;
		LocalizationStringPlural = localizationStringPlural;
		Prefab = prefab;
		PrefabUI = prefabUI;
		PrefabGacha = prefabGacha;
		IconResource = iconResource;
		LocalScale = localScale;
		UseLabelWhenCatch = useLabelWhenCatch;
	}
}
