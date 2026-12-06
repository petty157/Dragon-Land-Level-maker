public class DragonReferenceComponent : PrefabReferenceComponent
{
	protected override void PreparePrefab()
	{
		if (_prefabClone != null)
		{
			DragonPrefabReferenceHelper.PrepareDefaultDragon(_prefabClone);
		}
	}
}

