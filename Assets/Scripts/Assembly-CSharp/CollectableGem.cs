public class CollectableGem : SpawnableResource
{
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.GEM;
	}

	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.GEMS;
	}

	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.GEM);
	}
}
