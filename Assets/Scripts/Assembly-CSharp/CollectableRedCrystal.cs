using DarkTonic.MasterAudio;

public class CollectableRedCrystal : SpawnableResource
{
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.RED_CRYSTAL;
	}

	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.RED_CRYSTAL;
	}

	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.RED_CRYSTAL);
	}

	protected override void PlayCatchSound()
	{
		MasterAudio.PlaySoundAndForget("GPSpecialGem");
	}
}
