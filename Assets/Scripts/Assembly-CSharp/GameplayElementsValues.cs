using System;
using System.Collections.Generic;
using UnityEngine;

public class GameplayElementsValues
{
	public class EnemyValues
	{
		public int Health;

		public int Damage;

		public EnemyValues()
		{
			Health = -1;
			Damage = -1;
		}

		public EnemyValues(int health, int damage)
		{
			Health = health;
			Damage = damage;
		}

		public EnemyValues(EnemyValues values)
		{
			Health = values.Health;
			Damage = values.Damage;
		}
	}

	public class TrapValues
	{
		public int Damage;

		public TrapValues()
		{
			Damage = -1;
		}

		public TrapValues(int damage)
		{
			Damage = damage;
		}

		public TrapValues(TrapValues values)
		{
			Damage = values.Damage;
		}
	}

	public class GameplayBalancingValues
	{
		public enum GameplayDifficulty
		{
			EASY = 0,
			MEDIUM = 1,
			HARD = 2,
			EXPERT = 3
		}

		public float EnemyHealthMultiplier;

		public float EnemyDamageMultiplier;

		public float TrapDamageMultiplier;

		public Dictionary<string, EnemyValues> SpecificEnemyData;

		public Dictionary<string, TrapValues> SpecificTrapData;

		public GameplayDifficulty Difficulty;

		public GameplayBalancingValues(float enemyHealth, float enemyDamage, float trapDamage, Dictionary<string, EnemyValues> specificEnemies, Dictionary<string, TrapValues> specificTraps, string difficulty)
		{
			EnemyHealthMultiplier = enemyHealth;
			EnemyDamageMultiplier = enemyDamage;
			TrapDamageMultiplier = trapDamage;
			SpecificEnemyData = specificEnemies;
			SpecificTrapData = specificTraps;
			if (Enum.IsDefined(typeof(GameplayDifficulty), difficulty))
			{
				Difficulty = (GameplayDifficulty)(int)Enum.Parse(typeof(GameplayDifficulty), difficulty, true);
			}
			else
			{
				Difficulty = GameplayDifficulty.MEDIUM;
			}
		}
	}

	private Dictionary<string, EnemyValues> _baseEnemyData;

	private Dictionary<string, TrapValues> _baseTrapData;

	private Dictionary<int, GameplayBalancingValues> _episodesLevelBalancing;

	public GameplayElementsValues(Dictionary<string, EnemyValues> baseEnemyData, Dictionary<string, TrapValues> baseTrapData, Dictionary<int, GameplayBalancingValues> episodesLevelBalancing)
	{
		_baseEnemyData = baseEnemyData;
		_baseTrapData = baseTrapData;
		_episodesLevelBalancing = episodesLevelBalancing;
	}

	public EnemyValues GetEnemyValues(GAMEMODE gameMode, int level, string enemyIdentifier, string enemyName)
	{
		GameplayBalancingValues gameplayBalancingValues = null;
		if (gameMode == GAMEMODE.EPISODE)
		{
			if (_episodesLevelBalancing != null && _episodesLevelBalancing.ContainsKey(level))
			{
				gameplayBalancingValues = _episodesLevelBalancing[level];
			}
			else
			{
				LogWarning("Could not find balancing values for episodes level: " + level);
			}
		}
		if (gameplayBalancingValues != null)
		{
			EnemyValues enemyValues = null;
			if (gameplayBalancingValues.SpecificEnemyData.ContainsKey(enemyIdentifier))
			{
				enemyValues = gameplayBalancingValues.SpecificEnemyData[enemyIdentifier];
			}
			if (gameplayBalancingValues.SpecificEnemyData.ContainsKey(enemyName))
			{
				enemyValues = gameplayBalancingValues.SpecificEnemyData[enemyName];
			}
			if (enemyValues != null)
			{
				return enemyValues;
			}
		}
		if (_baseEnemyData.ContainsKey(enemyIdentifier))
		{
			EnemyValues values = _baseEnemyData[enemyIdentifier];
			EnemyValues enemyValues2 = new EnemyValues(values);
			if (gameplayBalancingValues != null)
			{
				enemyValues2.Health = (int)Mathf.Round((float)enemyValues2.Health * gameplayBalancingValues.EnemyHealthMultiplier);
				enemyValues2.Damage = (int)Mathf.Round((float)enemyValues2.Damage * gameplayBalancingValues.EnemyDamageMultiplier);
			}
			return enemyValues2;
		}
		LogWarning("Could not find base values for enemy identifier: " + enemyIdentifier);
		return null;
	}

	public GameplayBalancingValues.GameplayDifficulty GetLevelDifficulty(GAMEMODE gameMode, int level)
	{
		if (gameMode == GAMEMODE.EPISODE)
		{
			if (_episodesLevelBalancing != null && _episodesLevelBalancing.ContainsKey(level))
			{
				return _episodesLevelBalancing[level].Difficulty;
			}
			LogWarning("Could not find balancing values for episodes level: " + level);
			return GameplayBalancingValues.GameplayDifficulty.MEDIUM;
		}
		return GameplayBalancingValues.GameplayDifficulty.MEDIUM;
	}

	public TrapValues GetTrapValues(GAMEMODE gameMode, int level, string trapIdentifier, string trapName)
	{
		if (!_baseTrapData.ContainsKey(trapIdentifier))
		{
			LogWarning("Could not find base values for trap identifier: " + trapIdentifier);
			return null;
		}
		TrapValues trapValues = _baseTrapData[trapIdentifier];
		GameplayBalancingValues gameplayBalancingValues = null;
		if (gameMode == GAMEMODE.EPISODE)
		{
			if (_episodesLevelBalancing == null || !_episodesLevelBalancing.ContainsKey(level))
			{
				LogWarning("Could not find balancing values for episodes level: " + level);
				return trapValues;
			}
			gameplayBalancingValues = _episodesLevelBalancing[level];
			TrapValues trapValues2 = null;
			if (gameplayBalancingValues.SpecificTrapData.ContainsKey(trapIdentifier))
			{
				trapValues2 = gameplayBalancingValues.SpecificTrapData[trapIdentifier];
			}
			if (gameplayBalancingValues.SpecificTrapData.ContainsKey(trapName))
			{
				trapValues2 = gameplayBalancingValues.SpecificTrapData[trapName];
			}
			TrapValues trapValues3 = new TrapValues(trapValues);
			if (trapValues2 != null)
			{
				if (trapValues2.Damage >= 0)
				{
					trapValues3.Damage = trapValues2.Damage;
				}
			}
			else
			{
				trapValues3.Damage = (int)Mathf.Round((float)trapValues3.Damage * gameplayBalancingValues.TrapDamageMultiplier);
			}
			return trapValues3;
		}
		return trapValues;
	}

	private void LogWarning(object message)
	{
	}
}
