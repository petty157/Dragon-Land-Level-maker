public class CollectableHeart : SpawnableResource
{
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.HEART;
	}

	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.LIVES;
	}

	protected override void AddResource()
	{
		GameController.instance._lifePickedCounter++;
	}

	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.LIVE);
	}
}
