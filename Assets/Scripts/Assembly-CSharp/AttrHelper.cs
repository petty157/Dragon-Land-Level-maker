using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

public static class AttrHelper
{
	public static Attr Serialize(List<int> listInt)
	{
		AttrList attrList = new AttrList();
		for (int i = 0; i < listInt.Count; i++)
		{
			attrList.AddValue(listInt[i]);
		}
		return attrList;
	}

	public static Attr Serialize(Dictionary<int, bool> dictionaryIntBool)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, bool> item in dictionaryIntBool)
		{
			attrDic.SetValue(item.Key.ToString(), item.Value);
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<int, int> dictionaryIntInt)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, int> item in dictionaryIntInt)
		{
			attrDic.SetValue(item.Key.ToString(), item.Value);
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<int, double> dictionaryIntDouble)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, double> item in dictionaryIntDouble)
		{
			attrDic.SetValue(item.Key.ToString(), item.Value);
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<int, List<int>> dictionaryIntListInt)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, List<int>> item in dictionaryIntListInt)
		{
			attrDic.Set(item.Key.ToString(), Serialize(item.Value));
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<int, KeyValuePair<int, int>> dictionaryPairInt)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, KeyValuePair<int, int>> item in dictionaryPairInt)
		{
			AttrDic attrDic2 = new AttrDic();
			attrDic2.SetValue(item.Value.Key.ToString(), item.Value.Value);
			attrDic.Set(item.Key.ToString(), attrDic2);
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<GameResourcesManager.ResourceType, List<int>> dictionaryResourceTypeListInt)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<GameResourcesManager.ResourceType, List<int>> item in dictionaryResourceTypeListInt)
		{
			attrDic.Set(item.Key.ToString(), Serialize(item.Value));
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<int, DragonUserState> dragons)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, DragonUserState> dragon in dragons)
		{
			attrDic.Set(dragon.Key.ToString(), dragon.Value.Serialize());
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<int, DragonSkinsUserState> dragonsSkins)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, DragonSkinsUserState> dragonsSkin in dragonsSkins)
		{
			attrDic.Set(dragonsSkin.Key.ToString(), dragonsSkin.Value.Serialize());
		}
		return attrDic;
	}

	public static Attr Serialize(List<ItemUserState> items)
	{
		AttrList attrList = new AttrList();
		for (int i = 0; i < items.Count; i++)
		{
			attrList.Add(items[i].Serialize());
		}
		return attrList;
	}

	public static Attr Serialize(Dictionary<int, LevelUserState> levels)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<int, LevelUserState> level in levels)
		{
			attrDic.Set(level.Key.ToString(), level.Value.Serialize());
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<string, GameModeUserState> gameModes)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<string, GameModeUserState> gameMode in gameModes)
		{
			attrDic.Set(gameMode.Key, gameMode.Value.Serialize());
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<string, CampaignPhaseUserState> campaign in campaigns)
		{
			attrDic.Set(campaign.Key, campaign.Value.Serialize());
		}
		return attrDic;
	}

	public static Attr Serialize(Dictionary<string, bool> cinematics)
	{
		AttrDic attrDic = new AttrDic();
		foreach (KeyValuePair<string, bool> cinematic in cinematics)
		{
			attrDic.SetValue(cinematic.Key, cinematic.Value);
		}
		return attrDic;
	}

	public static List<int> ParseListInt(AttrList node)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < node.Count; i++)
		{
			list.Add(node.GetValue(i).ToInt());
		}
		return list;
	}

	public static Dictionary<int, List<int>> ParseDictionaryIntListInt(AttrDic node)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			dictionary.Add(enumerator.Current.Key.ToInt(), ParseListInt(enumerator.Current.Value.AsList));
		}
		return dictionary;
	}

	public static Dictionary<GameResourcesManager.ResourceType, List<int>> ParseDictionaryResourceTypeListInt(AttrDic node)
	{
		Dictionary<GameResourcesManager.ResourceType, List<int>> dictionary = new Dictionary<GameResourcesManager.ResourceType, List<int>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			dictionary.Add((GameResourcesManager.ResourceType)(int)Enum.Parse(typeof(GameResourcesManager.ResourceType), enumerator.Current.Key.ToString()), ParseListInt(enumerator.Current.Value.AsList));
		}
		return dictionary;
	}

	public static Dictionary<int, int> ParseDictionaryIntInt(AttrDic node)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			dictionary.Add(enumerator.Current.Key.ToInt(), enumerator.Current.Value.AsValue.ToInt());
		}
		return dictionary;
	}

	public static Dictionary<int, bool> ParseDictionaryIntBool(AttrDic node)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			dictionary.Add(enumerator.Current.Key.ToInt(), enumerator.Current.Value.AsValue.ToBool());
		}
		return dictionary;
	}

	public static Dictionary<int, double> ParseDictionaryIntDouble(AttrDic node)
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dictionary.Add(enumerator.Current.Key.ToInt(), enumerator.Current.Value.AsValue.ToDouble());
			}
		}
		return dictionary;
	}

	public static Dictionary<string, bool> ParserDictionaryStringBool(AttrDic node)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dictionary.Add(enumerator.Current.Key, enumerator.Current.Value.ToString().ToBool());
			}
		}
		return dictionary;
	}

	public static Dictionary<int, DragonUserState> ParseDragons(AttrDic node)
	{
		Dictionary<int, DragonUserState> dictionary = new Dictionary<int, DragonUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dictionary.Add(enumerator.Current.Key.ToInt(), new DragonUserState(enumerator.Current.Value.AsDic));
			}
		}
		return dictionary;
	}

	public static Dictionary<int, DragonSkinsUserState> ParseDragonsSkins(AttrDic node)
	{
		Dictionary<int, DragonSkinsUserState> dictionary = new Dictionary<int, DragonSkinsUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dictionary.Add(enumerator.Current.Key.ToInt(), new DragonSkinsUserState(enumerator.Current.Value.AsDic));
			}
		}
		return dictionary;
	}

	public static List<ItemUserState> ParseItems(AttrList node)
	{
		List<ItemUserState> list = new List<ItemUserState>();
		if (node != null)
		{
			for (int i = 0; i < node.Count; i++)
			{
				list.Add(new ItemUserState(node.Get(i).AsDic));
			}
		}
		return list;
	}

	public static Dictionary<int, LevelUserState> ParseLevels(AttrDic node)
	{
		Dictionary<int, LevelUserState> dictionary = new Dictionary<int, LevelUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dictionary.Add(enumerator.Current.Key.ToInt(), new LevelUserState(enumerator.Current.Value.AsDic));
			}
		}
		return dictionary;
	}

	public static Dictionary<string, GameModeUserState> ParseGameModes(AttrDic node)
	{
		Dictionary<string, GameModeUserState> dictionary = new Dictionary<string, GameModeUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dictionary.Add(enumerator.Current.Key, new GameModeUserState(enumerator.Current.Value.AsDic));
			}
		}
		return dictionary;
	}

	public static Dictionary<string, CampaignPhaseUserState> ParseCampaigns(AttrDic node)
	{
		Dictionary<string, CampaignPhaseUserState> dictionary = new Dictionary<string, CampaignPhaseUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dictionary.Add(enumerator.Current.Key, new CampaignPhaseUserState(enumerator.Current.Value.AsDic));
			}
		}
		return dictionary;
	}

	public static Dictionary<int, KeyValuePair<int, int>> ParseDictionaryIntPairInt(AttrDic node)
	{
		Dictionary<int, KeyValuePair<int, int>> dictionary = new Dictionary<int, KeyValuePair<int, int>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			List<string> list = new List<string>(enumerator.Current.Value.AsDic.Keys);
			KeyValuePair<int, int> value = new KeyValuePair<int, int>(int.Parse(list[0]), enumerator.Current.Value.AsDic.Get(list[0]).AsValue.ToInt());
			dictionary.Add(enumerator.Current.Key.ToInt(), value);
		}
		return dictionary;
	}

	public static VideoAdsUserState ParseVideoAds(AttrDic node)
	{
		return new VideoAdsUserState(node);
	}
}
