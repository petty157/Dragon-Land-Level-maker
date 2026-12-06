public class CollectableKey : SpawnableResource
{
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.KEY;
	}

	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.KEY;
	}

	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.KEY);
	}
}
