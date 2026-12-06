using System.Collections.Generic;

public static class DLTrackerHelper
{
	public static void StageCompletedDragons(Dictionary<int, GamePlayDragonData> dragons)
	{
		string stageId = string.Empty;
		long stageUniqueId = -1L;
		int stageNodeId = -1;
		int stageEpisodeId = -1;
		string stageType = string.Empty;
		string stageSubType = string.Empty;
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			stageId = levelById.Name;
			stageUniqueId = levelById.Id;
			stageNodeId = levelById.NodeId;
			stageEpisodeId = levelById.lvlworld;
			stageType = GameData.Instance.GameModeString;
			stageSubType = levelById.CampaignId;
		}
		foreach (KeyValuePair<int, GamePlayDragonData> dragon in dragons)
		{
			StageCompletedDragon(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragon.Value);
			StageCompletedEnemies(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragon.Value.Id, dragon.Value.SkinId, dragon.Value.EnemiesKilled);
		}
	}

	private static void StageCompletedDragon(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, GamePlayDragonData dragon)
	{
		EventTrackerHelper.DragonStageCompleted(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragon.Id, dragon.Name, dragon.StartLevel, dragon.EndLevel, dragon.LevelUp, dragon.SkinId, dragon.DamageTaken, dragon.HP, dragon.DamageDealt);
	}

	private static void StageCompletedEnemies(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int dragonId, int skinId, Dictionary<EnemyType, int> enemies)
	{
		foreach (KeyValuePair<EnemyType, int> enemy in enemies)
		{
			StageCompletedEnemy(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragonId, skinId, enemy.Key, enemy.Value);
		}
	}

	private static void StageCompletedEnemy(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int dragonId, int skinId, EnemyType enemyType, int amount)
	{
		EventTrackerHelper.EnemyStageCompleted(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragonId, skinId, enemyType.ToString(), amount);
	}
}
