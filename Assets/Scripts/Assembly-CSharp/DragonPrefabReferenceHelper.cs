using UnityEngine;

public static class DragonPrefabReferenceHelper
{
	public static void SetupDragonAndSkin(ref int dragonId, ref int skinId)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		if (dragonById != null)
		{
			if (!AssetBundleManager.Instance.IsAssetReady(dragonById.Bundle))
			{
				SetupDefaultDragon(ref dragonId, ref skinId);
			}
		}
		else
		{
			SetupDefaultDragon(ref dragonId, ref skinId);
		}
	}

	public static void SetupDefaultDragon(ref int dragonId, ref int skinId)
	{
		dragonId = 0;
		skinId = 1;
	}

	public static void PrepareDefaultDragon(GameObject dragonPrefab)
	{
		if (!(dragonPrefab == null))
		{
			PrepareScale(dragonPrefab);
			AddSpriteSheetAnimation(dragonPrefab, "ctr_fire_sml_hig_fire_animated_wings");
			AddSpriteSheetAnimation(dragonPrefab, "ctr_fire_sml_hig_fire_animated_tail");
		}
	}

	public static void PrepareScale(GameObject dragonPrefab)
	{
		if (dragonPrefab.transform.parent != null)
		{
			dragonPrefab.transform.parent.localScale = Vector3.one;
		}
	}

	public static void AddSpriteSheetAnimation(GameObject dragonPrefab, string childName)
	{
		if (dragonPrefab == null) return;
		Transform[] allChildren = dragonPrefab.GetComponentsInChildren<Transform>(true);
		for (int i = 0; i < allChildren.Length; i++)
		{
			if (allChildren[i].name.Equals(childName, System.StringComparison.OrdinalIgnoreCase))
			{
				if (allChildren[i].gameObject.GetComponent<SpriteSheetAnimation>() == null)
				{
					allChildren[i].gameObject.AddComponent<SpriteSheetAnimation>();
				}
				// Preserve the prefab's serialized flame material.
				break;
			}
		}
	}
}
