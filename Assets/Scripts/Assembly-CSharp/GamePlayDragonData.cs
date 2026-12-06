using System.Collections.Generic;

public class GamePlayDragonData
{
	public int Id;

	public int StartLevel;

	public int EndLevel;

	public int DamageTaken;

	public int HP;

	public int DamageDealt;

	public int SkinId;

	public bool LevelUp;

	public string Name;

	public Dictionary<EnemyType, int> EnemiesKilled;

	public GamePlayDragonData(int id, string name, int startLevel, int hp, int skinId)
	{
		Id = id;
		Name = name;
		StartLevel = startLevel;
		EndLevel = startLevel;
		DamageTaken = 0;
		HP = hp;
		DamageDealt = 0;
		SkinId = skinId;
		LevelUp = false;
		EnemiesKilled = new Dictionary<EnemyType, int>();
	}

	public void UpdateDamageTaken(int hp, int damage)
	{
		HP = hp;
		DamageTaken += damage;
	}

	public void UpdateDamageDealt(int damage)
	{
		DamageDealt += damage;
	}

	public void UpdateLevel(int level)
	{
		EndLevel = level;
		LevelUp = StartLevel != EndLevel;
	}

	public void EnemyKilled(EnemyType enemyType)
	{
		if (EnemiesKilled.ContainsKey(enemyType))
		{
			Dictionary<EnemyType, int> enemiesKilled;
			Dictionary<EnemyType, int> dictionary = (enemiesKilled = EnemiesKilled);
			EnemyType key2;
			EnemyType key = (key2 = enemyType);
			int num = enemiesKilled[key2];
			dictionary[key] = num + 1;
		}
		else
		{
			EnemiesKilled.Add(enemyType, 1);
		}
	}
}
