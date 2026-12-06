using System.Collections;
using System.Collections.Generic;
using SocialPoint.ObjectPool;
using SocialPoint.Utils;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
	public enum ParticleType
	{
		NONE = -1,
		COIN = 0,
		FRUIT = 1,
		ITEM = 2,
		EGG = 3,
		COIN_GUI = 4,
		FRUIT_GUI = 5,
		ITEM_GUI = 6,
		COMBO = 7,
		FLAME = 8,
		FLAME_BIG = 9,
		FIREBALL_SHOT = 10,
		BOUNCING_FIREBALL = 11,
		FIREBALL = 12,
		FIREBALL_EXPLOSION = 13,
		BOUNCING_FIREBALL_EXPLOSION = 14,
		BURNING_ENEMIES = 15,
		FINAL_COIN = 16,
		METAL_SPECIALATTACK = 17,
		EARTH_SPECIALATTACK = 18,
		ENEMY_STARS1 = 19,
		PLANT_SPECIALATTACK1 = 20,
		PLANT_SPECIALATTACK2 = 21,
		CANNON_WALL_SHOT = 22,
		CANNON_WALL_BALL = 23,
		CANNON_WALL_BALL_EXPLOSION = 24,
		CANNON_WALL_BALL_EXPLOSION_AIR = 25,
		GET_OBJECT_COIN = 26,
		SPAWN = 27,
		SPAWN_SHORT = 28,
		SPAWN_ENEMY = 29,
		SPAWN_COIN = 30,
		BOOSTERTAKEN = 31,
		BUY_SMALL = 32,
		BLIZZARD_SPECIALATTACK = 33,
		ICECUBE_SPECIALATTACK = 34,
		PHARAOH_SPECIALATTACK = 35,
		DARK_SPECIALATTACK = 36,
		ICE = 37,
		LIGHT = 38,
		DARK = 39,
		PIRATE = 40,
		ENEMY_DIE = 41,
		DRAGON_LEVEL_COOLDOWN = 42,
		DRAGON_LEVEL_UPGRADE = 43,
		DRAGON_LEVEL_UP = 44,
		DRAGON_LEVEL_UPGRADE_COINS = 45,
		NETWORK_STORM = 46,
		NETWORK_MISSILE_EXPLOSION = 47,
		NETWORK_BOMB_EXPLOSION = 48,
		NETWORK_BOMB_EXPLOSION_BIG = 49,
		NETWORK_TELEPORT_START = 50,
		NETWORK_TELEPORT_END = 51,
		GIFT_CONTROLLER_CONSTANT = 52,
		GIFT_CONTROLLER = 53,
		WATER_SPLASH_IN_OUT = 54,
		WATER_SPLASH_STAY = 55,
		EXPLOSION_CANNON = 56,
		EXPLOSION_BOMB = 57,
		TENTACLE_HIT = 58,
		TENTACLE_EMERGE = 59,
		PARTICLE_SMASH = 60
	}

	public static int LowPoolSize = 2;

	public static int MediumPoolSize = 5;

	public static int HighPoolSize = 10;

	[HideInInspector]
	public GameObject ObjectCoin;

	private Dictionary<ParticleType, string> _particleDict = new Dictionary<ParticleType, string>();

	private Dictionary<ParticleGroup, List<ParticlePool>> _particlesGroup = new Dictionary<ParticleGroup, List<ParticlePool>>();

	private List<SpawnedParticles> _spawnedParticles = new List<SpawnedParticles>();

	private List<SpawnedParticles> _recycledObjects = new List<SpawnedParticles>();

	private static ParticleManager _instance;

	public Dictionary<ParticleType, string> ParticleDict
	{
		get
		{
			return _particleDict;
		}
	}

	public Dictionary<ParticleGroup, List<ParticlePool>> ParticlesGroup
	{
		get
		{
			return _particlesGroup;
		}
	}

	public static ParticleManager Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("_ParticleManager");
				_instance = gameObject.AddComponent<ParticleManager>();
			}
			return _instance;
		}
	}

	private void Awake()
	{
		CreateDefaultParticles();
		SetupParticleGroups();
		StartCoroutine(RecycleIfNotAlive());
	}

	private void SetupParticleGroups()
	{
		_particlesGroup.Add(ParticleGroup.COINS, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.COIN, MediumPoolSize),
			new ParticlePool(ParticleType.SPAWN_COIN, MediumPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.ENEMIES, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.ENEMY_DIE, MediumPoolSize),
			new ParticlePool(ParticleType.ENEMY_STARS1, MediumPoolSize),
			new ParticlePool(ParticleType.SPAWN_ENEMY, MediumPoolSize),
			new ParticlePool(ParticleType.EXPLOSION_BOMB, MediumPoolSize),
			new ParticlePool(ParticleType.PARTICLE_SMASH, MediumPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.FRUITS_CLOCKS, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.ITEM, MediumPoolSize),
			new ParticlePool(ParticleType.FRUIT_GUI, MediumPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.EGGS, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.EGG, LowPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.ITEMS, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.ITEM, MediumPoolSize),
			new ParticlePool(ParticleType.GET_OBJECT_COIN, MediumPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.WALL_CANNONS, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.CANNON_WALL_SHOT, MediumPoolSize),
			new ParticlePool(ParticleType.CANNON_WALL_BALL, MediumPoolSize),
			new ParticlePool(ParticleType.CANNON_WALL_BALL_EXPLOSION, MediumPoolSize),
			new ParticlePool(ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, MediumPoolSize),
			new ParticlePool(ParticleType.SPAWN, MediumPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.TENTACLES, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.TENTACLE_HIT, LowPoolSize),
			new ParticlePool(ParticleType.TENTACLE_EMERGE, MediumPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.CHEST, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.SPAWN, LowPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.COMBO, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.COMBO, LowPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.CANNON, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.EXPLOSION_CANNON, LowPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.WATER_SPLASH, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.WATER_SPLASH_IN_OUT, LowPoolSize),
			new ParticlePool(ParticleType.WATER_SPLASH_STAY, MediumPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.PUFFS, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.SPAWN, LowPoolSize),
			new ParticlePool(ParticleType.SPAWN_ENEMY, LowPoolSize),
			new ParticlePool(ParticleType.SPAWN_COIN, LowPoolSize),
			new ParticlePool(ParticleType.SPAWN_SHORT, LowPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.NETWORK, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.NETWORK_STORM, MediumPoolSize),
			new ParticlePool(ParticleType.NETWORK_MISSILE_EXPLOSION, LowPoolSize),
			new ParticlePool(ParticleType.NETWORK_BOMB_EXPLOSION, LowPoolSize),
			new ParticlePool(ParticleType.NETWORK_BOMB_EXPLOSION_BIG, LowPoolSize),
			new ParticlePool(ParticleType.NETWORK_TELEPORT_START, LowPoolSize),
			new ParticlePool(ParticleType.NETWORK_TELEPORT_END, LowPoolSize)
		});
		_particlesGroup.Add(ParticleGroup.UI, new List<ParticlePool>
		{
			new ParticlePool(ParticleType.BUY_SMALL, LowPoolSize),
			new ParticlePool(ParticleType.DRAGON_LEVEL_COOLDOWN, LowPoolSize),
			new ParticlePool(ParticleType.DRAGON_LEVEL_UP, LowPoolSize),
			new ParticlePool(ParticleType.DRAGON_LEVEL_UPGRADE, LowPoolSize),
			new ParticlePool(ParticleType.DRAGON_LEVEL_UPGRADE_COINS, LowPoolSize)
		});
	}

	private void CreateDefaultParticles()
	{
		_particleDict.Add(ParticleType.COIN, "sparkCoin");
		_particleDict.Add(ParticleType.ITEM, "Particle Item_take");
		_particleDict.Add(ParticleType.FRUIT, "sparkFruit");
		_particleDict.Add(ParticleType.GET_OBJECT_COIN, "Particle Item Disappear");
		_particleDict.Add(ParticleType.FRUIT_GUI, "Particle Item Disappear_little");
		_particleDict.Add(ParticleType.EGG, "broken_egg");
		_particleDict.Add(ParticleType.COMBO, "SparkComboCoins");
		_particleDict.Add(ParticleType.FLAME, "flame");
		_particleDict.Add(ParticleType.FIREBALL_SHOT, "flareFireball");
		_particleDict.Add(ParticleType.BOUNCING_FIREBALL, "BouncingFireball");
		_particleDict.Add(ParticleType.BOUNCING_FIREBALL_EXPLOSION, "explosionBallBouncing");
		_particleDict.Add(ParticleType.FIREBALL, "fireballSmoke");
		_particleDict.Add(ParticleType.FIREBALL_EXPLOSION, "explosionBall");
		_particleDict.Add(ParticleType.FINAL_COIN, "SuperCoinSparks");
		_particleDict.Add(ParticleType.BURNING_ENEMIES, ResourcesFolderPathHelper.GetFullPath("burning", ResourcesFolderPathHelper.ENEMY_PARTICLES));
		_particleDict.Add(ParticleType.FLAME_BIG, "FlameBig");
		_particleDict.Add(ParticleType.METAL_SPECIALATTACK, "MetalBall");
		_particleDict.Add(ParticleType.EARTH_SPECIALATTACK, "Particle_Max_Velocity");
		_particleDict.Add(ParticleType.ENEMY_STARS1, ResourcesFolderPathHelper.GetFullPath("PFX_StarsDamage_A_01", ResourcesFolderPathHelper.ENEMY_PARTICLES));
		_particleDict.Add(ParticleType.PLANT_SPECIALATTACK1, "Particle Whirlwind_plant");
		_particleDict.Add(ParticleType.PLANT_SPECIALATTACK2, "Particle Area Damage");
		_particleDict.Add(ParticleType.CANNON_WALL_SHOT, "Particle_Cannon_Wall");
		_particleDict.Add(ParticleType.CANNON_WALL_BALL_EXPLOSION, "PFX_CartoonBombExplosion");
		_particleDict.Add(ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, "PFX_CartoonBombExplosionRing");
		_particleDict.Add(ParticleType.SPAWN, "PFX_CartoonSpawn");
		_particleDict.Add(ParticleType.SPAWN_SHORT, "PFX_CartoonSpawn_short");
		_particleDict.Add(ParticleType.SPAWN_COIN, "PFX_CoinSpawn");
		_particleDict.Add(ParticleType.SPAWN_ENEMY, "PFX_CartoonSpawn_dark");
		_particleDict.Add(ParticleType.BOOSTERTAKEN, "PFX_BoosterTaken");
		_particleDict.Add(ParticleType.BUY_SMALL, "GUI/Particle_Buy_Dragon_Small");
		_particleDict.Add(ParticleType.BLIZZARD_SPECIALATTACK, "PFX_BlizzardAttack_A_01");
		_particleDict.Add(ParticleType.ICECUBE_SPECIALATTACK, "PFX_IceCube_A_01");
		_particleDict.Add(ParticleType.PHARAOH_SPECIALATTACK, "PFX_LightingPharaohAttack_A_01");
		_particleDict.Add(ParticleType.DARK_SPECIALATTACK, "PFX_DarkAttack_A_01");
		_particleDict.Add(ParticleType.ICE, "PFX_BlizzardAttack_Enemy");
		_particleDict.Add(ParticleType.DARK, "PFX_DarkAttack_Enemy");
		_particleDict.Add(ParticleType.LIGHT, "PFX_LightingPharaohAttack_Enemy");
		_particleDict.Add(ParticleType.PIRATE, "PFX_PirateAttackSword_A_02");
		_particleDict.Add(ParticleType.ENEMY_DIE, "Particle_Enemy_Die");
		_particleDict.Add(ParticleType.DRAGON_LEVEL_COOLDOWN, "GUI/PFX_StatusBar2");
		_particleDict.Add(ParticleType.DRAGON_LEVEL_UP, "GUI/PFX_DragonLevelUp");
		_particleDict.Add(ParticleType.DRAGON_LEVEL_UPGRADE, "GUI/PFX_UpgradeBottom");
		_particleDict.Add(ParticleType.DRAGON_LEVEL_UPGRADE_COINS, "PanelFeedDragon");
		_particleDict.Add(ParticleType.NETWORK_STORM, "fxLightning");
		_particleDict.Add(ParticleType.NETWORK_MISSILE_EXPLOSION, "PFX_CartoonBombExplosion");
		_particleDict.Add(ParticleType.NETWORK_BOMB_EXPLOSION, "PFX_MPBombExplosion");
		_particleDict.Add(ParticleType.NETWORK_BOMB_EXPLOSION_BIG, "PFX_MPBombExplosionBIG");
		_particleDict.Add(ParticleType.NETWORK_TELEPORT_START, "Particle teleport START");
		_particleDict.Add(ParticleType.NETWORK_TELEPORT_END, "Particle teleport END");
		_particleDict.Add(ParticleType.GIFT_CONTROLLER_CONSTANT, "PFX_GiftControllerConstant");
		_particleDict.Add(ParticleType.GIFT_CONTROLLER, "PFX_GiftController");
		_particleDict.Add(ParticleType.WATER_SPLASH_IN_OUT, "PFX_SplashInOut_A_01");
		_particleDict.Add(ParticleType.WATER_SPLASH_STAY, "PFX_SplashConstant_A_01");
		_particleDict.Add(ParticleType.EXPLOSION_CANNON, "ExplosionCannon");
		_particleDict.Add(ParticleType.EXPLOSION_BOMB, "PFX_WalkerBombExplosion");
		_particleDict.Add(ParticleType.TENTACLE_EMERGE, "PFX_TentacleEmerge_A_01");
		_particleDict.Add(ParticleType.TENTACLE_HIT, "PFX_TentacleHit_A_01");
		_particleDict.Add(ParticleType.PARTICLE_SMASH, "Particle log smash");
	}

	public void CreatePoolParticles(ParticleGroup group)
	{
		List<ParticlePool> value;
		if (Instance.ParticlesGroup.TryGetValue(group, out value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				Instance.GetParticleSystemByParticleType(value[i].particleType).CreatePool(value[i].number);
			}
			Instance.ParticlesGroup.Remove(group);
		}
	}

	public void AddParticle(ParticleType type, string name)
	{
		if (!_particleDict.ContainsKey(type))
		{
			_particleDict.Add(type, name);
		}
	}

	private IEnumerator RecycleIfNotAlive()
	{
		while (true)
		{
			if (_spawnedParticles.Count == 0)
			{
				yield return null;
			}
			foreach (SpawnedParticles spawned in _spawnedParticles)
			{
				if (!(spawned.gameObject == null) && spawned.particleSystems.Length != 0 && !spawned.particleSystems[0].IsAlive(true))
				{
					spawned.gameObject.Recycle();
					_recycledObjects.Add(spawned);
				}
			}
			foreach (SpawnedParticles recicled in _recycledObjects)
			{
				_spawnedParticles.Remove(recicled);
			}
			_recycledObjects.Clear();
			yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.25f));
		}
	}

	public GameObject GetParticleSystemByParticleType(ParticleType particleType)
	{
		string value;
		if (_particleDict.TryGetValue(particleType, out value))
		{
			return ResourcesEx.Load(value) as GameObject;
		}
		return null;
	}

	public void ShowRenderers(bool show, MeshRenderer[] m_rendererers)
	{
		for (int i = 0; i < m_rendererers.Length; i++)
		{
			m_rendererers[i].enabled = show;
		}
	}

	public void StopParticles(ParticleSystem[] m_particleSystems, bool useClear = true)
	{
		for (int i = 0; i < m_particleSystems.Length; i++)
		{
			m_particleSystems[i].Stop();
			if (useClear)
			{
				m_particleSystems[i].Clear();
			}
			m_particleSystems[i].enableEmission = false;
		}
	}

	public GameObject SpawnCoin(Vector3 position)
	{
		if (ObjectCoin == null)
		{
			string fullPath = ResourcesFolderPathHelper.GetFullPath("Coin_pool", ResourcesFolderPathHelper.COINS);
			ObjectCoin = Resources.Load<GameObject>(fullPath);
			ObjectCoin.CreatePool(1);
		}
		return ObjectCoin.Spawn(position);
	}

	public GameObject SpawnParticle(ParticleType particleType, Vector3 position, int layer = -1)
	{
		return SpawnParticle(particleType, position, Quaternion.identity, null, layer);
	}

	public GameObject SpawnParticle(ParticleType particleType, Vector3 position, Transform parent, int layer = -1)
	{
		if (parent == null)
		{
			Debug.LogWarning("SpawnParticle : Parent transform is null. Please, check your code.");
		}
		return SpawnParticle(particleType, position, Quaternion.identity, parent, layer);
	}

	public GameObject SpawnParticle(ParticleType particleType, Vector3 position, Quaternion rotation, int layer = -1)
	{
		return SpawnParticle(particleType, position, rotation, null, layer);
	}

	public GameObject SpawnParticle(ParticleType particleType, Vector3 position, Quaternion rotation, Transform parent, int layer = -1)
	{
		GameObject particleSystemByParticleType = GetParticleSystemByParticleType(particleType);
		if (particleSystemByParticleType == null)
		{
			return null;
		}
		GameObject gameObject = particleSystemByParticleType.Spawn(parent, position, rotation);
		if (gameObject != null)
		{
			if (layer == -1)
			{
				layer = LayerMask.NameToLayer("TransparentFX");
			}
			gameObject.transform.ChangeLayerAndChildrens(layer);
			_spawnedParticles.Add(new SpawnedParticles(gameObject));
		}
		return gameObject;
	}
}
