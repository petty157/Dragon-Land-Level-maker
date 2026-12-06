using DarkTonic.MasterAudio;

public class CollectableBlueCrystal : SpawnableResource
{
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.BLUE_CRYSTAL;
	}

	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.BLUE_CRYSTAL;
	}

	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BLUE_CRYSTAL);
	}

	protected override void PlayCatchSound()
	{
		MasterAudio.PlaySoundAndForget("GPSpecialGem");
	}
}
