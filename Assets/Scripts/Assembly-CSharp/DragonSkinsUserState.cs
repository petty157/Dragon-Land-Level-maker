using System.Collections.Generic;
using SocialPoint.Attributes;

public class DragonSkinsUserState
{
	private const string DragonsOwnedSkinAttrKey = "OwnedSkins";

	public List<int> OwnedSkins { get; private set; }

	public DragonSkinsUserState()
		: this(new List<int>())
	{
	}

	public DragonSkinsUserState(int skinId)
	{
		if (OwnedSkins != null)
		{
			OwnedSkins.Add(skinId);
			return;
		}
		OwnedSkins = new List<int> { skinId };
	}

	public DragonSkinsUserState(List<int> ownedSkins)
	{
		OwnedSkins = ownedSkins;
	}

	public DragonSkinsUserState(AttrDic node)
	{
		OwnedSkins = AttrHelper.ParseListInt(node["OwnedSkins"].AsList);
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.Set("OwnedSkins", AttrHelper.Serialize(OwnedSkins));
		return attrDic;
	}

	public void BuySkin(int skinId)
	{
		if (!OwnedSkins.Contains(skinId))
		{
			OwnedSkins.Add(skinId);
		}
	}
}
