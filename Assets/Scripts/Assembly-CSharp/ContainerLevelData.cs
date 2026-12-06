using System.Collections.Generic;

public class ContainerLevelData
{
	public Dictionary<string, Dictionary<int, LevelData>> Levels { get; private set; }

	public ContainerLevelData(Dictionary<string, Dictionary<int, LevelData>> levels)
	{
		Levels = levels;
	}

	public LevelData GetLevelById(string containerId, int levelId)
	{
		Dictionary<int, LevelData> value = null;
		if (Levels.TryGetValue(containerId, out value))
		{
			LevelData value2 = null;
			if (value.TryGetValue(levelId, out value2))
			{
				return value2;
			}
			return null;
		}
		return null;
	}

	public LevelData GetLevelById(int levelId)
	{
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> level in Levels)
		{
			if (level.Value.ContainsKey(levelId))
			{
				return level.Value[levelId];
			}
		}
		return null;
	}

	public LevelData GetLevelBySceneName(string sceneName, out string campaignName)
	{
		campaignName = null;
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> level in Levels)
		{
			foreach (KeyValuePair<int, LevelData> item in level.Value)
			{
				if (item.Value.SceneName.Equals(sceneName))
				{
					campaignName = level.Key;
					return item.Value;
				}
			}
		}
		return null;
	}

	public Dictionary<int, LevelData> GetLevels(string containerId)
	{
		Dictionary<int, LevelData> value = null;
		if (Levels.TryGetValue(containerId, out value))
		{
			return value;
		}
		return null;
	}

	public int GetLevelCount(string containerId)
	{
		if (Levels.ContainsKey(containerId))
		{
			return Levels[containerId].Count;
		}
		return 1;
	}

	public List<int> GetRequiredLevels(int id)
	{
		List<int> list = new List<int>();
		for (LevelData levelById = GetLevelById(id); levelById != null; levelById = GetLevelById(levelById.lvlRequirement))
		{
			list.Add(levelById.Id);
		}
		list.Reverse();
		return list;
	}

	public LevelData GetLevelByDownloadPriority(string containerId, int priority)
	{
		Dictionary<int, LevelData> value = null;
		if (Levels.TryGetValue(containerId, out value))
		{
			foreach (KeyValuePair<int, LevelData> item in value)
			{
				if (item.Value.DownloadPriority == priority)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public LevelData GetFirstLevelInCampaign(string containerId)
	{
		Dictionary<int, LevelData> value = null;
		if (Levels.TryGetValue(containerId, out value))
		{
			foreach (KeyValuePair<int, LevelData> item in value)
			{
				if (item.Value.IsStartNode)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public List<LevelData> GetAllLevels()
	{
		List<LevelData> list = new List<LevelData>();
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> level in Levels)
		{
			foreach (KeyValuePair<int, LevelData> item in level.Value)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public List<int> GetLevelsByDifficulty(LevelData.Difficulty difficulty)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<string, Dictionary<int, LevelData>> level in Levels)
		{
			foreach (KeyValuePair<int, LevelData> item in level.Value)
			{
				if (difficulty == item.Value.Dificulty)
				{
					list.Add(item.Value.Id);
				}
			}
		}
		return list;
	}

	public int GetLevelNodeId(string containerId, int id)
	{
		Dictionary<int, LevelData> value = null;
		int result = -1;
		if (Levels.TryGetValue(containerId, out value))
		{
			Dictionary<int, LevelData>.Enumerator enumerator = value.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Id == id)
				{
					result = enumerator.Current.Value.NodeId;
					break;
				}
			}
			enumerator.Dispose();
		}
		return result;
	}
}
