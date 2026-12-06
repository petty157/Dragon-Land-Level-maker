using System;
using System.Collections.Generic;
using UnityEngine;

public class DragonFireReferenceComponent : PrefabReferenceComponent
{
	[Serializable]
	public class MaterialSpriteSheet
	{
		public string spriteSheetName;

		public string nameMaterial;
	}

	public List<MaterialSpriteSheet> SpriteSheetGameObjects;

	protected override void PreparePrefab()
	{
		if (base.IsDefaultPrefabLoaded)
		{
			DragonPrefabReferenceHelper.PrepareDefaultDragon(_prefabClone);
		}
		else
		{
			if (!(_prefabClone != null) || SpriteSheetGameObjects == null)
			{
				return;
			}
			for (int i = 0; i < SpriteSheetGameObjects.Count; i++)
			{
				string targetName = SpriteSheetGameObjects[i].spriteSheetName;
				Transform transform = null;
				Transform[] allChildren = _prefabClone.GetComponentsInChildren<Transform>(true);
				for (int c = 0; c < allChildren.Length; c++)
				{
					if (allChildren[c].name.Equals(targetName, StringComparison.OrdinalIgnoreCase))
					{
						transform = allChildren[c];
						break;
					}
				}
				if (transform != null)
				{
					if (transform.gameObject.GetComponent<SpriteSheetAnimation>() == null)
					{
						transform.gameObject.AddComponent<SpriteSheetAnimation>();
					}
					Renderer component = transform.gameObject.GetComponent<Renderer>();
					if (component != null)
					{
						Material mat = Resources.Load<Material>(SpriteSheetGameObjects[i].nameMaterial);
						if (mat == null)
						{
							mat = Resources.Load<Material>("materials/" + SpriteSheetGameObjects[i].nameMaterial);
						}
						if (mat != null)
						{
							component.material = mat;
						}
					}
				}
			}
		}
		Apk03SettingsRuntime.TryApplyCustomFireTextures(_prefabClone);
	}
}
