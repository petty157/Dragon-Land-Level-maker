using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

public class ResourceData
{
	public const int NoDragonskinSelected = -1;

	private const string TypeKey = "type";

	private const string AmountKey = "amount";

	private const string TierKey = "tier";

	public int Type { get; private set; }

	public DragonTier Tier { get; private set; }

	public int Value { get; set; }

	public float Multiplier { get; private set; }

	public GameResourcesManager.ResourceType TypeResource { get; private set; }

	public ResourceData(GameResourcesManager.ResourceType typeResource, int quantity, int tier = 0, int itemType = 0)
	{
		TypeResource = typeResource;
		Value = quantity;
		Type = itemType;
		Tier = (DragonTier)tier;
	}

	public ResourceData(string type, int quantity, int tier = 0, int itemType = 0)
		: this(GetTypeResource(type), quantity, tier, itemType)
	{
	}

	public ResourceData(AttrDic node)
	{
		if (node.Count > 0)
		{
			KeyValuePair<string, Attr> keyValuePair = node.ElementAt(0);
			string key = keyValuePair.Key;
			TypeResource = GetTypeResource(key);
			switch (TypeResource)
			{
			case GameResourcesManager.ResourceType.GOLD:
			case GameResourcesManager.ResourceType.GEMS:
			case GameResourcesManager.ResourceType.BRICKS:
			case GameResourcesManager.ResourceType.LIVES:
			case GameResourcesManager.ResourceType.POTION:
			case GameResourcesManager.ResourceType.ENERGY:
			case GameResourcesManager.ResourceType.RED_CRYSTAL:
			case GameResourcesManager.ResourceType.BLUE_CRYSTAL:
			case GameResourcesManager.ResourceType.KEY:
			case GameResourcesManager.ResourceType.MULTIPLE_GOLD:
				Type = 0;
				Value = keyValuePair.Value.AsValue.ToInt();
				Multiplier = keyValuePair.Value.AsValue.ToFloat();
				break;
			case GameResourcesManager.ResourceType.DRAGON:
			case GameResourcesManager.ResourceType.SKIN:
			{
				AttrDic asDic2 = keyValuePair.Value.AsDic;
				Type = ((!asDic2.ContainsKey("type")) ? (-1) : asDic2["type"].AsValue.ToInt());
				Value = 1;
				Tier = (asDic2.ContainsKey("tier") ? ((DragonTier)asDic2["tier"].AsValue.ToInt()) : DragonTier.NONE);
				Multiplier = 0f;
				break;
			}
			case GameResourcesManager.ResourceType.POTION_EXPERIENCE:
				break;
			case GameResourcesManager.ResourceType.BOOSTER:
			{
				AttrDic asDic = keyValuePair.Value.AsDic;
				Type = asDic["type"].AsValue.ToInt();
				Value = asDic["amount"].AsValue.ToInt();
				break;
			}
			case GameResourcesManager.ResourceType.CHALLENGE_POINT:
				break;
			}
		}
		else
		{
			Debug.LogError("Error parsing resource data. JSON info is null or incorrect");
		}
	}

	public void SetType(int type)
	{
		Type = type;
	}

	public static GameResourcesManager.ResourceType GetTypeResource(string type)
	{
		switch (type)
		{
		case "g":
			return GameResourcesManager.ResourceType.GOLD;
		case "c":
			return GameResourcesManager.ResourceType.GEMS;
		case "bricks":
			return GameResourcesManager.ResourceType.BRICKS;
		case "lives":
			return GameResourcesManager.ResourceType.LIVES;
		case "energy":
			return GameResourcesManager.ResourceType.ENERGY;
		case "booster":
			return GameResourcesManager.ResourceType.BOOSTER;
		case "dragon":
			return GameResourcesManager.ResourceType.DRAGON;
		case "skin":
			return GameResourcesManager.ResourceType.SKIN;
		case "rc":
			return GameResourcesManager.ResourceType.RED_CRYSTAL;
		case "bc":
			return GameResourcesManager.ResourceType.BLUE_CRYSTAL;
		case "key":
			return GameResourcesManager.ResourceType.KEY;
		case "potion":
			return GameResourcesManager.ResourceType.POTION;
		case "xp":
			return GameResourcesManager.ResourceType.POTION_EXPERIENCE;
		case "mg":
			return GameResourcesManager.ResourceType.MULTIPLE_GOLD;
		default:
			return GameResourcesManager.ResourceType.GOLD;
		}
	}

	public static string GetStringResource(GameResourcesManager.ResourceType resourceType)
	{
		switch (resourceType)
		{
		case GameResourcesManager.ResourceType.GOLD:
			return "g";
		case GameResourcesManager.ResourceType.GEMS:
			return "c";
		case GameResourcesManager.ResourceType.BRICKS:
			return "bricks";
		case GameResourcesManager.ResourceType.LIVES:
			return "lives";
		case GameResourcesManager.ResourceType.ENERGY:
			return "energy";
		case GameResourcesManager.ResourceType.BOOSTER:
			return "booster";
		case GameResourcesManager.ResourceType.DRAGON:
			return "dragon";
		case GameResourcesManager.ResourceType.SKIN:
			return "skin";
		case GameResourcesManager.ResourceType.RED_CRYSTAL:
			return "rc";
		case GameResourcesManager.ResourceType.BLUE_CRYSTAL:
			return "bc";
		case GameResourcesManager.ResourceType.KEY:
			return "key";
		case GameResourcesManager.ResourceType.POTION:
			return "potion";
		case GameResourcesManager.ResourceType.POTION_EXPERIENCE:
			return "xp";
		case GameResourcesManager.ResourceType.MULTIPLE_GOLD:
			return "mg";
		default:
			return string.Empty;
		}
	}

	public bool CanGetDragonRewardByTier()
	{
		bool result = false;
		List<SkinsDragon> dragonsByTier = GetDragonsByTier();
		if (dragonsByTier.Count > 0)
		{
			result = true;
		}
		return result;
	}

	private List<SkinsDragon> GetDragonsByTier()
	{
		List<SkinsDragon> dragonsByTier = GameData.Instance.GetDragonsByTier(Tier);
		for (int num = dragonsByTier.Count - 1; num >= 0; num--)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonsByTier[num].DragonID);
			if (dragonOwnedById != null)
			{
				dragonsByTier.RemoveAt(num);
			}
		}
		return dragonsByTier;
	}

	public bool CanGetDragonSkinRewardByTier()
	{
		List<SkinsDragon> skinsByTier = GetSkinsByTier();
		return skinsByTier.Count > 0;
	}

	private List<SkinsDragon> GetSkinsByTier()
	{
		List<SkinsDragon> dragonSkinsByTier = GameData.Instance.GetDragonSkinsByTier(Tier);
		for (int i = 0; i < dragonSkinsByTier.Count; i++)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonSkinsByTier[i].DragonID);
			if (UserState.Instance.HasSkinOwned(dragonById, dragonSkinsByTier[i].SkinID))
			{
				dragonSkinsByTier.RemoveAt(i);
			}
		}
		return dragonSkinsByTier;
	}

	public void GetDragonResourceRewardByTier()
	{
		List<SkinsDragon> dragonsByTier = GetDragonsByTier();
		if (dragonsByTier.Count > 0)
		{
			int index = Random.Range(0, dragonsByTier.Count);
			SetType(dragonsByTier[index].SkinUniqueID);
		}
	}

	public void GetSkinResourceRewardByTier()
	{
		List<SkinsDragon> skinsByTier = GetSkinsByTier();
		if (skinsByTier.Count > 0)
		{
			int index = Random.Range(0, skinsByTier.Count);
			SetType(skinsByTier[index].SkinUniqueID);
		}
	}

	public bool HasValidDragonOrSkin()
	{
		return Type != -1;
	}
}
