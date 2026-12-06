using System.Collections.Generic;
using UnityEngine;

public class NetworkGameInfo
{
	private static NetworkGameInfo _instance;

	public float RoomCreatedTime;

	public float LoadLevelTime;

	public int LevelId;

	public PhotonPlayer[] Players;

	public List<int> Dragons;

	public List<int> Skins;

	public List<int> Levels;

	public bool[] BotsList;

	public List<GameObject> DragonHolders;

	public List<Pair<int, int>> Ranking;

	public int RankingPos;

	public Dictionary<int, string> NameByID = new Dictionary<int, string>();

	public Dictionary<int, long> BackendByID = new Dictionary<int, long>();

	public bool WinnerReceivedGem;

	public MPCategory Category;

	public Dictionary<int, BotData> BotDataByID = new Dictionary<int, BotData>();

	public NetworkBoosterType debugBoosterType = NetworkBoosterType.NONE;

	public static NetworkGameInfo Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new NetworkGameInfo();
			}
			return _instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return _instance != null;
		}
	}

	private NetworkGameInfo()
	{
		DragonHolders = new List<GameObject>();
	}

	public void Init()
	{
		LevelId = -1;
		Players = null;
		Dragons = new List<int>(4);
		Skins = new List<int>(4);
		Levels = new List<int>(4);
		BotsList = new bool[4];
		Ranking = new List<Pair<int, int>>();
		for (int i = 0; i < 4; i++)
		{
			Ranking.Add(new Pair<int, int>(i, i));
		}
		RankingPos = -1;
		WinnerReceivedGem = false;
	}

	public void SetupDragons(int[] dragons, int[] skins, int[] levels)
	{
		Dragons = new List<int>(dragons);
		Skins = new List<int>(skins);
		Levels = new List<int>(levels);
		SetupGameObjects();
	}

	public void SetCategory(MPCategory category)
	{
		Category = category;
	}

	public void SetPlayerAsBot(int index, bool value, BotData botData)
	{
		BotsList[index] = value;
		BotDataByID[index] = botData;
	}

	private void SetupGameObjects()
	{
		ClearGameObjects();
		for (int i = 0; i < Dragons.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(Dragons[i]).PrefabName)) as GameObject;
			gameObject.name = "UserPrefabAssetReference";
			gameObject.SetActive(false);
			Object.DontDestroyOnLoad(gameObject);
			SkinEffect component = gameObject.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.ApplySkin(Dragons[i], Skins[i]);
			}
			DragonHolders.Add(gameObject);
		}
	}

	public void ClearGameObjects()
	{
		for (int i = 0; i < DragonHolders.Count; i++)
		{
			Object.Destroy(DragonHolders[i]);
		}
		DragonHolders.Clear();
	}

	public bool IsBot(int index)
	{
		int num = index - 1;
		if (BotsList.Length > num)
		{
			return BotsList[num];
		}
		return false;
	}

	public BotData GetBotData(int index)
	{
		if (BotDataByID.ContainsKey(index))
		{
			return BotDataByID[index];
		}
		return null;
	}

	public bool IsAnyBot()
	{
		if (Players == null)
		{
			return false;
		}
		for (int i = 0; i < Players.Length; i++)
		{
			if (BotsList[i])
			{
				return true;
			}
		}
		return false;
	}

	public int BotCount()
	{
		if (Players == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < Players.Length; i++)
		{
			if (Players[i] == null)
			{
				num++;
			}
		}
		return num;
	}

	public void SetRanking(int playerId, int rankingPos)
	{
		Ranking[playerId] = new Pair<int, int>(playerId, rankingPos);
	}
}
