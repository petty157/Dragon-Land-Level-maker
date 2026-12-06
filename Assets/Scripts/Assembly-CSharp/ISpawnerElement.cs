using DarkTonic.MasterAudio;
using UnityEngine;

public class ISpawnerElement : StackableElement
{
	public int ItemId = -1;

	public GameResourcesManager.ResourceType SpawnObject = GameResourcesManager.ResourceType.NONE;

	public PowerUpType boosterType = PowerUpType.NONE;

	public PotionType potionType = PotionType.NONE;

	protected SpawnResourceData _spawnResourceData;

	protected ResourceData _resourceData;

	public SpawnerUse Use = SpawnerUse.USE_DYNAMIC_SPAWN;

	protected GameObject _instantiatedGO;

	private void SpawnRandomOrMultipleGold()
	{
		if (GameData.Instance.NeedToSpawnRandomBalancedItems())
		{
			SpawnRandomDynamicResource();
		}
		else
		{
			SpawnMultipleGold();
		}
	}

	private void SpawnRandomDynamicResource()
	{
		CampaignDynamicBalancingData dynamicBalancingData = GameData.Instance.GetDynamicBalancingData();
		ItemId = -1;
		SpawnObject = dynamicBalancingData.Resource.TypeResource;
		if (dynamicBalancingData.Resource.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			ItemData itemById = GameData.Instance.GetItemById(dynamicBalancingData.Resource.Type);
			boosterType = itemById.ItemType;
		}
		SpawnLocalResource();
	}

	protected virtual bool DestroyParent()
	{
		return false;
	}

	protected virtual bool HaveIdToSpawn()
	{
		return ItemId != -1;
	}

	protected virtual void Spawn()
	{
		if (HaveIdToSpawn())
		{
			_spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(ItemId);
			if (_spawnResourceData != null && !HavePickedResource())
			{
				SpawnResourceWithId();
			}
		}
		else
		{
			SpawnResourceWithoutId();
		}
	}

	protected virtual void SpawnCoinIfPicked()
	{
		if (HaveIdToSpawn())
		{
			_spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(ItemId);
			if (_spawnResourceData == null || HavePickedResource())
			{
				SpawnRandomOrMultipleGold();
			}
			else
			{
				SpawnResourceWithId();
			}
		}
		else if (SpawnObject == GameResourcesManager.ResourceType.NONE)
		{
			SpawnRandomOrMultipleGold();
		}
		else
		{
			SpawnResourceWithoutId();
		}
	}

	protected virtual void SpawnDestroyIfPicked()
	{
		if (HaveIdToSpawn())
		{
			_spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(ItemId);
			if (_spawnResourceData == null || HavePickedResource())
			{
				Object.Destroy(base.gameObject);
			}
			else
			{
				SpawnResourceWithId();
			}
		}
		else if (SpawnObject == GameResourcesManager.ResourceType.NONE)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			SpawnResourceWithoutId();
		}
	}

	protected virtual void SpawnWithCoin(GameObject player)
	{
		if (HaveIdToSpawn())
		{
			_spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(ItemId);
			if (_spawnResourceData == null || HavePickedResource())
			{
				SpawnCoin(base.gameObject);
			}
			else
			{
				SpawnResourceWithId();
			}
		}
		else if (SpawnObject == GameResourcesManager.ResourceType.NONE)
		{
			SpawnCoin(base.gameObject);
		}
		else
		{
			SpawnResourceWithoutId();
		}
	}

	protected virtual bool HasSpecialUse()
	{
		return Use == SpawnerUse.USE_DYNAMIC_SPAWN;
	}

	protected virtual void SpawnResourceWithId()
	{
		if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
		{
			SpawnBooster();
			return;
		}
		if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.POTION)
		{
			SpawnBoosterByType(PowerUpType.HEALTH);
			return;
		}
		if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
		{
			SpawnRandomOrMultipleGold();
			return;
		}
		string prefab = GameResourcesManager.GetPrefab(_spawnResourceData.ResourceToSpawn.TypeResource);
		if (string.IsNullOrEmpty(prefab))
		{
			return;
		}
		_instantiatedGO = (GameObject)Object.Instantiate(Resources.Load(prefab), base.transform.position, Quaternion.identity);
		if (_instantiatedGO != null)
		{
			if (HasSpecialUse())
			{
				_instantiatedGO.transform.parent = base.gameObject.transform;
			}
			SpawnableResource component = _instantiatedGO.GetComponent<SpawnableResource>();
			component.Initialize(_spawnResourceData.ResourceToSpawn, ItemId, (!DestroyParent()) ? null : base.gameObject);
		}
	}

	protected virtual void SpawnResourceWithoutId()
	{
		if (SpawnObject == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
		{
			SpawnRandomOrMultipleGold();
		}
		else
		{
			SpawnLocalResource();
		}
	}

	private void SpawnLocalResource()
	{
		switch (SpawnObject)
		{
		case GameResourcesManager.ResourceType.NONE:
			return;
		case GameResourcesManager.ResourceType.BOOSTER:
			SpawnBooster();
			return;
		case GameResourcesManager.ResourceType.POTION:
			SpawnBoosterByType(PowerUpType.HEALTH);
			return;
		}
		_resourceData = new ResourceData(SpawnObject, 1);
		string prefab = GameResourcesManager.GetPrefab(SpawnObject);
		if (string.IsNullOrEmpty(prefab))
		{
			return;
		}
		_instantiatedGO = (GameObject)Object.Instantiate(Resources.Load(prefab), base.transform.position, Quaternion.identity);
		if (_instantiatedGO != null)
		{
			if (HasSpecialUse())
			{
				_instantiatedGO.transform.parent = base.gameObject.transform;
			}
			SpawnableResource component = _instantiatedGO.GetComponent<SpawnableResource>();
			component.Initialize(_resourceData, ItemId, (!DestroyParent()) ? null : base.gameObject);
		}
	}

	protected virtual bool HavePickedResource()
	{
		return UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel).HasItemCollected(_spawnResourceData.ResourceToSpawn.TypeResource, ItemId);
	}

	protected virtual void SpawnBooster()
	{
		PowerUpItem powerUpItem = null;
		powerUpItem = ((ItemId != -1) ? GameData.Instance.ItemManager.FindPowerUpById(_spawnResourceData.ResourceToSpawn.Type) : GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(boosterType, PowerUpCategory.PREMIUM));
		_instantiatedGO = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), base.transform.position, base.transform.rotation) as GameObject;
		if (HasSpecialUse())
		{
			_instantiatedGO.transform.parent = base.gameObject.transform;
		}
		if (_instantiatedGO != null && _instantiatedGO.GetComponent<Booster>() != null)
		{
			_instantiatedGO.GetComponent<Booster>().IsAffectedByGravity = false;
			_instantiatedGO.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
		}
	}

	private void SpawnBoosterByType(PowerUpType type)
	{
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(type, PowerUpCategory.PREMIUM);
		GameObject gameObject = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), base.transform.parent.position + Vector3.up * 1.5f, base.transform.parent.rotation) as GameObject;
		if (HasSpecialUse())
		{
			gameObject.transform.parent = base.gameObject.transform;
		}
		if (gameObject != null && gameObject.GetComponent<Booster>() != null)
		{
			gameObject.GetComponent<Booster>().IsAffectedByGravity = false;
			gameObject.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
		}
	}

	protected virtual void SpawnCoin(GameObject player)
	{
		GameObject gameObject = null;
		DragonCharacterController component = player.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			gameObject = CherryPrefab.Spawn(base.transform.position + Vector3.up / 2f, true, null, proxyPlayer);
		}
		else
		{
			gameObject = CherryPrefab.Spawn(base.transform.position + Vector3.up / 2f, true, player);
		}
		ChestItemThrowPhysics chestItemThrowPhysics = gameObject.AddComponent<ChestItemThrowPhysics>();
		chestItemThrowPhysics.RewardRadius = 1f;
		MasterAudio.PlaySoundAndForget("GPCoinSpawn");
	}

	protected virtual void SpawnMultipleGold()
	{
		ResourceData resourceData = new ResourceData(GameResourcesManager.ResourceType.MULTIPLE_GOLD, 1);
		string prefab = GameResourcesManager.GetPrefab(resourceData.TypeResource);
		if (string.IsNullOrEmpty(prefab))
		{
			return;
		}
		_instantiatedGO = (GameObject)Object.Instantiate(Resources.Load(prefab), base.transform.position, Quaternion.identity);
		if (_instantiatedGO != null)
		{
			if (HasSpecialUse())
			{
				_instantiatedGO.transform.parent = base.gameObject.transform;
			}
			SpawnableResource component = _instantiatedGO.GetComponent<SpawnableResource>();
			component.Initialize(resourceData, -1, (!DestroyParent()) ? null : base.gameObject);
		}
	}

	public void OnDrawGizmos()
	{
	}
}
