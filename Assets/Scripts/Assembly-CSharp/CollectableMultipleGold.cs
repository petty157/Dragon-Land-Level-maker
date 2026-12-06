using UnityEngine;

public class CollectableMultipleGold : SpawnableResource
{
	public GameObject insideCoin;

	public GameObject outsideCoin;

	private int _maxSpawns = 10;

	private float FollowDistanceSqrt = 5.0625f;

	private bool _end;

	public override StackableElementType GetStackElement()
	{
		return StackableElementType.MULTIPLE_GOLD;
	}

	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.MULTIPLE_GOLD;
	}

	protected override void Init()
	{
		_maxSpawns = (int)GameData.Instance.GetGlobalSettingsByKey("multiple_gold_resource_reward", _maxSpawns);
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COINS);
		base.Init();
	}

	private void Update()
	{
		if (_end)
		{
			return;
		}
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.ProxyPlayers != null)
		{
			for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
				if (proxyPlayer != null && proxyPlayer.IsValidDragon() && proxyPlayer.GetDragon() != null)
				{
					if (Vector3.SqrMagnitude(base.transform.position - proxyPlayer.GetDragon().transform.position) <= FollowDistanceSqrt)
					{
						StartSpawn(proxyPlayer);
					}
				}
			}
		}
	}

	private void StartSpawn(ProxyPlayer player)
	{
		PlayCatchSound();
		if (HaveIdToSpawn())
		{
			StoreInGameController();
		}
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position);
		}
		insideCoin.SetActive(false);
		outsideCoin.SetActive(false);
		_end = true;
		GameObject gameObject = new GameObject("SpawnedCoins");
		ThowMultipleCoins thowMultipleCoins = gameObject.AddComponent<ThowMultipleCoins>();
		thowMultipleCoins.MaxCoinsToThrow = _maxSpawns;
		thowMultipleCoins.Target = player;
		Object.Destroy(base.gameObject);
	}
}
