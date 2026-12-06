using UnityEngine;

public class DragonPlantReferenceComponent : PrefabReferenceComponent
{
	protected override void PreparePrefab()
	{
		if (_prefabClone != null)
		{
			DragonPrefabReferenceHelper.PrepareDefaultDragon(_prefabClone);
			if (_prefabClone.GetComponent<ParticlesController>() == null)
			{
				_prefabClone.AddComponent<ParticlesController>();
			}
		}
	}
}

