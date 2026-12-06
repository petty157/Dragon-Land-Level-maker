using System;
using System.Collections.Generic;
using UnityEngine;

public class CoreographyPenguin : MonoBehaviour
{
	[Serializable]
	public class Step
	{
		[SerializeField]
		public int NumberEggs = 4;

		[SerializeField]
		public int NumBombs = 2;

		[SerializeField]
		[Tooltip("0 is NONE,1 is PENGUIN, 2 is BOMB")]
		public int[] ForceEgg;

		[SerializeField]
		public float SpeedMovement = 10f;

		[SerializeField]
		public float AccelTime = 2f;

		[SerializeField]
		public float MaxRotation = 5f;

		[SerializeField]
		public float MaxTimeStunned = 2f;

		[SerializeField]
		public float DelayAppearEgg = 0.3f;

		[SerializeField]
		public float TimeWaitingToSpawnEggs = 2f;

		public int currentPointer { get; set; }
	}

	public delegate bool BreakEggs(EggPenguin egg);

	public delegate bool NeedOverrideEgg();

	public delegate EggPenguin.TypeEggEnum OverrideEgg();

	public delegate bool CallbackBombDestroy(EnemyKickingBomb bomb);

	public delegate void CallbackBombCreate(EnemyKickingBomb bomb);

	private const int kFramesDelayDestroyEnemies = 1;

	private const int kAttemptsRandomSpawn = 5;

	public GameObject SpawnParent;

	public PenguinBoss Penguin;

	public float ForceImpactDamage = 5f;

	public float HeightDistanceDamage = 2f;

	public float DistanceDamage = 2f;

	[SerializeField]
	public List<Step> Steps = new List<Step>();

	private Dictionary<EggPenguin, Transform> _spawnsUsed = new Dictionary<EggPenguin, Transform>();

	private List<EnemyKickingBomb> _bombsInUse = new List<EnemyKickingBomb>();

	private List<EggPenguin> _eggsUnused = new List<EggPenguin>();

	private List<EnemyKickingBomb> _bombsUnused = new List<EnemyKickingBomb>();

	private Transform[] _listSpawners;

	private int _step;

	private int _numBombSpawned;

	private int _numSpawnedObjects;

	private int _activeBombs;

	private bool _spawning;

	private float _deltaTime;

	private int _framesToDestroyEnemies;

	private bool _destroyAllEnemies;

	private void Start()
	{
		Transform transform = SpawnParent.transform;
		int childCount = transform.childCount;
		_listSpawners = new Transform[childCount];
		for (int i = 0; i < childCount; i++)
		{
			_listSpawners[i] = transform.GetChild(i);
		}
		BossPresentationDialogEffect component = GetComponent<BossPresentationDialogEffect>();
		component.SetCallbackEndCinatic(InitCoregraphy);
		component.RespawnPlayer.transform.position = Penguin.transform.position;
	}

	public void InitCoregraphy()
	{
		Step step = Steps[_step];
		Penguin.InitCallbacks(SpawnInNextStep, DecrementSpawn, IncrementStep, RemoveAllSpawnedEggs, DestroyBomb);
		Penguin.InitParameters(step.AccelTime, step.SpeedMovement, step.MaxRotation, step.MaxTimeStunned, step.TimeWaitingToSpawnEggs, _step, DistanceDamage, HeightDistanceDamage, ForceImpactDamage);
		Penguin.NeedRespawn();
		BossPresentationDialogEffect component = GetComponent<BossPresentationDialogEffect>();
		GameController.instance.RestartController.SetForcePosition(component.RespawnPlayer.transform);
	}

	private void DestroyAllBombs()
	{
		for (int i = 0; i < _bombsInUse.Count; i++)
		{
			if (_bombsInUse[i] != null)
			{
				_bombsInUse[i].Explosion();
			}
		}
	}

	private void IncrementStep()
	{
		DestroyAllBombs();
		RemoveAllSpawnedEggs();
		_numBombSpawned = (_numSpawnedObjects = 0);
		_step++;
		_deltaTime = 0f;
		_step = Mathf.Min(_step, Steps.Count - 1);
		Step step = Steps[_step];
		Penguin.InitParameters(step.AccelTime, step.SpeedMovement, step.MaxRotation, step.MaxTimeStunned, step.TimeWaitingToSpawnEggs, _step, DistanceDamage, HeightDistanceDamage, ForceImpactDamage);
	}

	private void CreateBomb(EnemyKickingBomb bomb)
	{
		_activeBombs++;
		_bombsInUse.Add(bomb);
	}

	private bool DestroyBomb(EnemyKickingBomb bomb)
	{
		_activeBombs--;
		_activeBombs = Mathf.Max(0, _activeBombs);
		_bombsInUse.Remove(bomb);
		return _numSpawnedObjects == 0 && _activeBombs == 0;
	}

	private void IncrementSpawn(EggPenguin.TypeEggEnum egg)
	{
		if (egg == EggPenguin.TypeEggEnum.BOMB)
		{
			_numBombSpawned++;
		}
		_numSpawnedObjects++;
	}

	private bool DecrementSpawn(EggPenguin egg)
	{
		if (egg.TypeEgg == EggPenguin.TypeEggEnum.BOMB)
		{
			_numBombSpawned--;
		}
		egg.gameObject.SetActive(false);
		if (_spawnsUsed.ContainsKey(egg))
		{
			_spawnsUsed.Remove(egg);
		}
		_eggsUnused.Add(egg);
		_numSpawnedObjects--;
		return _numSpawnedObjects == 0 && _activeBombs == 0;
	}

	private Transform GetSpawn()
	{
		int[] array = new int[_listSpawners.Length];
		int num = 0;
		for (int i = 0; i < _listSpawners.Length; i++)
		{
			if (!_spawnsUsed.ContainsValue(_listSpawners[i]))
			{
				array[num] = i;
				num++;
			}
		}
		UnityEngine.Random.seed = (int)Time.time;
		int num2 = array[UnityEngine.Random.Range(0, num)];
		return _listSpawners[num2];
	}

	public bool NeedOverrideCurrentEgg()
	{
		Step step = Steps[_step];
		return step.ForceEgg.Length > 0;
	}

	public EggPenguin.TypeEggEnum OverrideCurrentEgg()
	{
		EggPenguin.TypeEggEnum typeEggEnum = EggPenguin.TypeEggEnum.BOMB;
		Step step = Steps[_step];
		typeEggEnum = (EggPenguin.TypeEggEnum)step.ForceEgg[step.currentPointer % step.ForceEgg.Length];
		step.currentPointer++;
		return typeEggEnum;
	}

	private void RemoveKickingBomb(EnemyKickingBomb bomb)
	{
		_bombsUnused.Add(bomb);
		bomb.gameObject.SetActive(false);
	}

	private EnemyKickingBomb AddKickingBomb()
	{
		EnemyKickingBomb enemyKickingBomb = null;
		if (_bombsUnused.Count == 0)
		{
			enemyKickingBomb = (UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Kicking_Bomb", ResourcesFolderPathHelper.ENEMY))) as GameObject).GetComponent<EnemyKickingBomb>();
		}
		else
		{
			enemyKickingBomb = _bombsUnused[0];
			enemyKickingBomb.gameObject.SetActive(true);
			_bombsUnused.Remove(enemyKickingBomb);
		}
		return enemyKickingBomb;
	}

	private void SpawnEgg()
	{
		_deltaTime = 0f;
		Step step = Steps[_step];
		EggPenguin.TypeEggEnum typeEggEnum = EggPenguin.TypeEggEnum.BOMB;
		typeEggEnum = ((_numBombSpawned >= step.NumBombs) ? EggPenguin.TypeEggEnum.PENGUIN : EggPenguin.TypeEggEnum.BOMB);
		IncrementSpawn(typeEggEnum);
		Transform spawn = GetSpawn();
		EggPenguin eggPenguin = null;
		if (_eggsUnused.Count == 0)
		{
			eggPenguin = (UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("PenguinEgg", ResourcesFolderPathHelper.SPAWNERS)), spawn.position, spawn.transform.rotation) as GameObject).GetComponent<EggPenguin>();
		}
		else
		{
			eggPenguin = _eggsUnused[0];
			eggPenguin.transform.position = spawn.position;
			eggPenguin.transform.rotation = spawn.transform.rotation;
			eggPenguin.gameObject.SetActive(true);
			_eggsUnused.Remove(eggPenguin);
		}
		eggPenguin.Init(typeEggEnum, NeedOverrideCurrentEgg, OverrideCurrentEgg, Penguin.BreakEgg, CreateBomb, Penguin.DecrementBomb, Penguin.CanDestroyEgg, RemoveKickingBomb, AddKickingBomb);
		eggPenguin.TargetBomb = Penguin.gameObject;
		_spawnsUsed[eggPenguin] = spawn;
		if (_numSpawnedObjects == step.NumberEggs)
		{
			step.currentPointer = 0;
			_spawning = false;
		}
	}

	private void SpawnInNextStep()
	{
		_spawning = true;
	}

	private void DestroyAllEnemies()
	{
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		for (int i = 0; i < enemies.Count; i++)
		{
			if (enemies[i] != null && enemies[i].Tier != IEnemy.EnemyTier.TBOSS)
			{
				enemies[i].InstantDeath();
			}
		}
	}

	private void DestroyEnemy()
	{
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		if (enemies.Count == 0)
		{
			_destroyAllEnemies = false;
			return;
		}
		IEnemy enemy = enemies[0];
		if (enemy != null && enemy.Tier != IEnemy.EnemyTier.TBOSS)
		{
			enemy.InstantDeath();
		}
		enemies.Remove(enemy);
		IGameController.IGCInstance.RemoveEnemy(enemy);
		if (enemies.Count == 0)
		{
			_destroyAllEnemies = false;
		}
	}

	private void RemoveAllSpawnedEggs()
	{
		if (Penguin.IsDead())
		{
			_destroyAllEnemies = true;
			DestroyAllBombs();
		}
		foreach (KeyValuePair<EggPenguin, Transform> item in _spawnsUsed)
		{
			EggPenguin key = item.Key;
			if (key != null)
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, key.transform.position + Vector3.up * 0.5f);
				if (Penguin.IsDead())
				{
					UnityEngine.Object.Destroy(key.gameObject);
					continue;
				}
				_eggsUnused.Add(key);
				key.gameObject.SetActive(false);
			}
		}
		_spawnsUsed.Clear();
	}

	private void Update()
	{
		if (_spawning)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime >= Steps[_step].DelayAppearEgg)
			{
				SpawnEgg();
			}
		}
		if (_destroyAllEnemies)
		{
			_framesToDestroyEnemies++;
			if (_framesToDestroyEnemies % 1 == 0)
			{
				DestroyEnemy();
			}
		}
	}

	private void OnDrawGizmos()
	{
		if ((bool)Penguin)
		{
			Gizmos.DrawWireSphere(Penguin.transform.position, DistanceDamage);
		}
	}
}
