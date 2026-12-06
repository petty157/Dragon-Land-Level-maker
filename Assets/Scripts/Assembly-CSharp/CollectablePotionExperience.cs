public class CollectablePotionExperience : SpawnableResource
{
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.POTION_EXPERIENCE;
	}

	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.POTION_EXPERIENCE;
	}
}
