using System.Collections.Generic;
using SocialPoint.Attributes;

public class LevelUserState
{
	private const string LevelCompleteTypeAttrKey = "_typeLevelComplete";

	private const string LevelKeysSpendAttrKey = "_keysSpend";

	private const string LevelItemsAttrKey = "_itemsPicked";

	private CompleteType _typeLevelComplete;

	private bool _keysSpend;

	private Dictionary<GameResourcesManager.ResourceType, List<int>> _resourcesPicked;

	public Dictionary<GameResourcesManager.ResourceType, List<int>> ItemsPickedColletedInLevel
	{
		get
		{
			return _resourcesPicked;
		}
	}

	public Dictionary<int, List<int>> ItemsColletedInLevel
	{
		get
		{
			return null;
		}
	}

	public bool IsLocked
	{
		get
		{
			return _typeLevelComplete.Equals(CompleteType.Locked);
		}
	}

	public bool IsUnlocked
	{
		get
		{
			return _typeLevelComplete.Equals(CompleteType.Unlocked);
		}
	}

	public bool IsComplete
	{
		get
		{
			return _typeLevelComplete.Equals(CompleteType.Complete);
		}
	}

	public bool IsToBuy
	{
		get
		{
			return _typeLevelComplete.Equals(CompleteType.ToBuy);
		}
	}

	public int CountItemsCollected
	{
		get
		{
			return 0;
		}
	}

	public bool KeysSpend
	{
		get
		{
			return _keysSpend;
		}
	}

	public LevelUserState()
	{
		_typeLevelComplete = CompleteType.Locked;
		_keysSpend = false;
		_resourcesPicked = new Dictionary<GameResourcesManager.ResourceType, List<int>>();
	}

	public LevelUserState(AttrDic node)
	{
		_typeLevelComplete = (CompleteType)node["_typeLevelComplete"].AsValue.ToInt();
		_keysSpend = node["_keysSpend"].AsValue.ToBool();
		_resourcesPicked = AttrHelper.ParseDictionaryResourceTypeListInt(node["_itemsPicked"].AsDic);
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("_typeLevelComplete", (int)_typeLevelComplete);
		attrDic.SetValue("_keysSpend", KeysSpend);
		attrDic.Set("_itemsPicked", AttrHelper.Serialize(_resourcesPicked));
		return attrDic;
	}

	public bool HasItemCollected(GameResourcesManager.ResourceType type, int id)
	{
		if (_resourcesPicked.Count > 0)
		{
			List<int> value = new List<int>();
			if (_resourcesPicked.TryGetValue(type, out value))
			{
				return value.Contains(id);
			}
		}
		return false;
	}

	public List<int> GetItemsCollectedByResource(GameResourcesManager.ResourceType type)
	{
		List<int> value = null;
		if (_resourcesPicked.Count > 0)
		{
			_resourcesPicked.TryGetValue(type, out value);
		}
		return value;
	}

	public void AddItemPickedToCollected(GameResourcesManager.ResourceType type, int id)
	{
		if (!HasItemCollected(type, id))
		{
			if (!_resourcesPicked.ContainsKey(type))
			{
				List<int> list = new List<int>();
				list.Add(id);
				List<int> value = list;
				_resourcesPicked.Add(type, value);
			}
			else
			{
				_resourcesPicked[type].Add(id);
			}
		}
	}

	public void AddItemToCollected(int id, int spawnPoint)
	{
	}

	public bool ExistGem(int id)
	{
		return HasItemCollected(GameResourcesManager.ResourceType.GEMS, id);
	}

	public bool ExistLife(int id)
	{
		return HasItemCollected(GameResourcesManager.ResourceType.LIVES, id);
	}

	public void ResetGem()
	{
		if (_resourcesPicked.Count > 0)
		{
			List<int> value = new List<int>();
			if (_resourcesPicked.TryGetValue(GameResourcesManager.ResourceType.GEMS, out value))
			{
				value.Clear();
			}
		}
	}

	public void RemoveResource(GameResourcesManager.ResourceType type)
	{
		if (_resourcesPicked.Count > 0 && _resourcesPicked.ContainsKey(type))
		{
			_resourcesPicked.Remove(type);
		}
	}

	public bool ItemIsCollected(int id, int spawnPoint)
	{
		return false;
	}

	public bool ItemIsCollected(int id)
	{
		return false;
	}

	public void ChangeStateLevel(CompleteType stateLevel)
	{
		_typeLevelComplete = stateLevel;
	}

	public bool UnlockLevel()
	{
		if (_typeLevelComplete.Equals(CompleteType.Locked))
		{
			_typeLevelComplete = CompleteType.Unlocked;
			return true;
		}
		return false;
	}

	public void UnlockLevelWithKeys()
	{
		_keysSpend = true;
	}
}
