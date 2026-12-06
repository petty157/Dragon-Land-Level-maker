using SocialPoint.Attributes;

public class DragonOverrideData
{
	private const string DragonOverrideDataDragonIdAttrKey = "dragon";

	private const string DragonOverrideDataSkinIdAttrKey = "skin";

	public int DragonId { get; private set; }

	public int SkinId { get; private set; }

	public DragonOverrideData(int dragonId, int skinId)
	{
		DragonId = dragonId;
		SkinId = skinId;
	}

	public DragonOverrideData(AttrDic attr)
	{
		DragonId = attr["dragon"].AsValue.ToInt();
		SkinId = attr["skin"].AsValue.ToInt();
	}
}
