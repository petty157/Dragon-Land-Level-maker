using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class DynamicBox : Box
{
	private const float kOffsetSpawnObject = 1.25f;

	public int numHitsMax = 1;

	public int ItemId = -1;

	public bool HasMagnet = true;

	public bool IsGift;

	private int _numHits;

	private GameResourcesManager.ResourceType SpawnObject;

	private GameResourcesManager.ResourceType EndSpawnObject;

	private PowerUpType boosterType = PowerUpType.NONE;

	private ProxyPlayer _targetHit;

	private SpawnResourceData _spawnResourceData;

	private ResourceData _resourceData;

	private bool _lastHit;

	private bool _spawnedReward;

	private void Start()
	{
		IdBox = TypeBox.Dynamic;
		BoxParameters component = base.transform.parent.GetComponent<BoxParameters>();
		if ((bool)component)
		{
			typeDestruction = component.typeDestruction;
			numHitsMax = component.numHitsMax;
			SpawnObject = component.SpawnObject;
			EndSpawnObject = component.EndSpawnObject;
			boosterType = component.boosterType;
			ItemId = component.ItemId;
		}
		if (HasMagnet)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxMagnetZone", ResourcesFolderPathHelper.BOXES)), base.transform.parent.position, base.transform.parent.rotation) as GameObject;
			gameObject.transform.parent = base.transform.parent;
			gameObject.transform.position -= Vector3.up * 2f;
		}
		InitBox();
	}

	protected override void OnHit()
	{
		if (_destroyed)
		{
			return;
		}
		base.OnHit();
		_canInstantiateCollider = numHitsMax > 1;
		Init();
		_numHits++;
		if (_isPhysicAttack)
		{
			_targetHit.GetDragon().GetComponent<DragonCharacterController>().DragonMovementController.SetYSpeed(0f);
		}
		GameResourcesManager.ResourceType localTypeSpawn = SpawnObject;
		_hit = true;
		if (_numHits == numHitsMax)
		{
			if (_callbackDestroyed != null)
			{
				if (base.transform.parent != null)
				{
					_callbackDestroyed(base.transform.parent.gameObject);
				}
				else
				{
					_callbackDestroyed(base.gameObject);
				}
			}
			_destroyed = true;
			StartCoroutine(OnDestroyBox());
			localTypeSpawn = EndSpawnObject;
			_lastHit = true;
		}
		StartCoroutine(OnSpawn(localTypeSpawn));
	}

	private bool HavePickedResource(GameResourcesManager.ResourceType localTypeSpawn)
	{
		return UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel).HasItemCollected(_spawnResourceData.ResourceToSpawn.TypeResource, ItemId);
	}

	private bool HaveIdToSpawn()
	{
		return ItemId != -1;
	}

	private IEnumerator OnSpawn(GameResourcesManager.ResourceType localTypeSpawn)
	{
		yield return new WaitForSeconds(timeRebount / 2f);
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BOX);
		if (HaveIdToSpawn() && _lastHit)
		{
			_spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(ItemId);
			if (_spawnResourceData == null || HavePickedResource(localTypeSpawn))
			{
				SpawnRandomOrMultipleGold();
				yield break;
			}
			if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.GOLD)
			{
				SpawnCoin();
				yield break;
			}
			if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
			{
				SpawnBooster();
				yield break;
			}
			if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.POTION)
			{
				SpawnBoosterByType(PowerUpType.HEALTH);
				yield break;
			}
			if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
			{
				SpawnRandomOrMultipleGold();
				yield break;
			}
			string prefab = GameResourcesManager.GetPrefab(_spawnResourceData.ResourceToSpawn.TypeResource);
			if (!string.IsNullOrEmpty(prefab))
			{
				GameObject instantiated = (GameObject)Object.Instantiate(Resources.Load(prefab), GetSpawnPosition(), Quaternion.identity);
				if (instantiated != null)
				{
					SpawnableResource spawn = instantiated.GetComponent<SpawnableResource>();
					spawn.Initialize(_spawnResourceData.ResourceToSpawn, ItemId, null);
				}
			}
		}
		else if (localTypeSpawn == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
		{
			SpawnRandomOrMultipleGold();
		}
		else
		{
			SpawnLocalResource(localTypeSpawn);
		}
	}

	private void SpawnLocalResource(GameResourcesManager.ResourceType localTypeSpawn)
	{
		switch (localTypeSpawn)
		{
		case GameResourcesManager.ResourceType.NONE:
			return;
		case GameResourcesManager.ResourceType.BOOSTER:
			SpawnBooster();
			return;
		case GameResourcesManager.ResourceType.GOLD:
			SpawnCoin();
			return;
		case GameResourcesManager.ResourceType.POTION:
			SpawnBoosterByType(PowerUpType.HEALTH);
			return;
		}
		_resourceData = new ResourceData(localTypeSpawn, 1);
		string prefab = GameResourcesManager.GetPrefab(localTypeSpawn);
		if (!string.IsNullOrEmpty(prefab))
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load(prefab), GetSpawnPosition(), Quaternion.identity);
			if (gameObject != null)
			{
				SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
				component.Initialize(_resourceData, ItemId, null);
			}
		}
	}

	private void SpawnParticlesOnDestroy(bool isBlockedBox)
	{
		if (isBlockedBox)
		{
			if (IsGift)
			{
				Object.Destroy(Object.Instantiate(Resources.Load("PFX_giftbox_breaking"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			}
			else
			{
				Object.Destroy(Object.Instantiate(Resources.Load("Particle Kindling"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			}
		}
		else if (IsGift)
		{
			Object.Destroy(Object.Instantiate(Resources.Load("PFX_giftbox_breaking"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		}
		else
		{
			Object.Destroy(Object.Instantiate(Resources.Load("Particle box break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		}
	}

	protected virtual IEnumerator OnDestroyBox()
	{
		yield return new WaitForSeconds(timeRebount);
		EventDelegate.Execute(OnBoxHit);
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak");
		MasterAudio.PlaySoundAndForget("EFSmoke");
		if (typeDestruction == BoxDestruction.BlockedBox)
		{
			Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxBlocked", ResourcesFolderPathHelper.BOXES)), _startPosition, base.transform.parent.rotation);
			SpawnParticlesOnDestroy(true);
		}
		else
		{
			SpawnParticlesOnDestroy(false);
		}
		Object.Destroy(base.transform.parent.gameObject);
	}

	private void SpawnDynamicResource()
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
		string prefab = GameResourcesManager.GetPrefab(_spawnResourceData.ResourceToSpawn.TypeResource);
		if (!string.IsNullOrEmpty(prefab))
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load(prefab), GetSpawnPosition(), Quaternion.identity);
			if (gameObject != null)
			{
				SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
				component.Initialize(_spawnResourceData.ResourceToSpawn, ItemId, null);
			}
		}
	}

	public override void InstantlyDestroy()
	{
		if (_spawnedReward)
		{
			return;
		}
		_spawnedReward = true;
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak");
		MasterAudio.PlaySoundAndForget("EFSmoke");
		GameResourcesManager.ResourceType endSpawnObject = EndSpawnObject;
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BOX);
		if (ItemId != -1)
		{
			_spawnResourceData = GameData.Instance.GetSpawnResourceDataForCurrentLevel(ItemId);
			if (_spawnResourceData == null || HavePickedResource(endSpawnObject))
			{
				SpawnRandomOrMultipleGold();
			}
			else if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
			{
				SpawnBooster();
			}
			else if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.POTION)
			{
				SpawnBoosterByType(PowerUpType.HEALTH);
			}
			else if (_spawnResourceData.ResourceToSpawn.TypeResource == GameResourcesManager.ResourceType.MULTIPLE_GOLD)
			{
				SpawnRandomOrMultipleGold();
			}
			else
			{
				string prefab = GameResourcesManager.GetPrefab(_spawnResourceData.ResourceToSpawn.TypeResource);
				if (!string.IsNullOrEmpty(prefab))
				{
					GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load(prefab), GetSpawnPosition(), Quaternion.identity);
					if (gameObject != null)
					{
						SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
						component.Initialize(_spawnResourceData.ResourceToSpawn, ItemId, null);
					}
				}
			}
		}
		else
		{
			switch (endSpawnObject)
			{
			case GameResourcesManager.ResourceType.BOOSTER:
				SpawnBooster();
				break;
			case GameResourcesManager.ResourceType.GOLD:
				SpawnCoin();
				break;
			case GameResourcesManager.ResourceType.POTION:
				SpawnBoosterByType(PowerUpType.HEALTH);
				break;
			case GameResourcesManager.ResourceType.MULTIPLE_GOLD:
				SpawnRandomOrMultipleGold();
				break;
			default:
			{
				_resourceData = new ResourceData(endSpawnObject, 1);
				string prefab2 = GameResourcesManager.GetPrefab(endSpawnObject);
				if (!string.IsNullOrEmpty(prefab2))
				{
					GameObject gameObject2 = (GameObject)Object.Instantiate(Resources.Load(prefab2), GetSpawnPosition(), Quaternion.identity);
					if (gameObject2 != null)
					{
						SpawnableResource component2 = gameObject2.GetComponent<SpawnableResource>();
						component2.Initialize(_resourceData, ItemId, null);
					}
				}
				break;
			}
			case GameResourcesManager.ResourceType.NONE:
				break;
			}
		}
		if (typeDestruction == BoxDestruction.BlockedBox)
		{
			Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxBlocked", ResourcesFolderPathHelper.BOXES)), base.transform.position, base.transform.rotation);
			SpawnParticlesOnDestroy(true);
		}
		else
		{
			SpawnParticlesOnDestroy(false);
		}
		base.InstantlyDestroy();
		Object.Destroy(base.transform.parent.gameObject);
	}

	private void FixedUpdate()
	{
		UpdatePhysicMovement();
	}

	private Vector3 GetSpawnPosition()
	{
		if (IsGift)
		{
			return base.transform.parent.position;
		}
		return base.transform.parent.position + Vector3.up * 1.25f;
	}

	private void SpawnBooster()
	{
		PowerUpItem powerUpItem = null;
		powerUpItem = ((ItemId != -1) ? GameData.Instance.ItemManager.FindPowerUpById(_spawnResourceData.ResourceToSpawn.Type) : GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(boosterType, PowerUpCategory.PREMIUM));
		if (powerUpItem != null)
		{
			GameObject gameObject = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), GetSpawnPosition(), base.transform.parent.rotation) as GameObject;
			if (gameObject != null && gameObject.GetComponent<Booster>() != null)
			{
				gameObject.GetComponent<Booster>().IsAffectedByGravity = false;
				gameObject.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
			}
		}
	}

	private void SpawnBoosterByType(PowerUpType type)
	{
		if (type == PowerUpType.NONE)
		{
			return;
		}
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(type, PowerUpCategory.PREMIUM);
		if (powerUpItem != null)
		{
			GameObject gameObject = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(powerUpItem.PrefabName, ResourcesFolderPathHelper.BOOSTERS)), GetSpawnPosition(), base.transform.parent.rotation) as GameObject;
			if (gameObject != null && gameObject.GetComponent<Booster>() != null)
			{
				gameObject.GetComponent<Booster>().IsAffectedByGravity = false;
				gameObject.GetComponent<Booster>().PlayerCreatedPowerupWithId(powerUpItem);
			}
		}
	}

	private void SpawnCoin()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CoinSpawnBox", ResourcesFolderPathHelper.COINS)), GetSpawnPosition(), Quaternion.identity) as GameObject;
		gameObject.GetComponent<CoinSpawn>().directionSpawn = base.transform.up;
		MasterAudio.PlaySoundAndForget("GPCoinSpawn");
	}

	private void SpawnRandomOrMultipleGold()
	{
		if (GameData.Instance.NeedToSpawnRandomBalancedItems())
		{
			SpawnRandomDynamicResource();
		}
		else
		{
			SpawnMultipleGoldCoin();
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
		SpawnLocalResource(dynamicBalancingData.Resource.TypeResource);
	}

	private void SpawnMultipleGoldCoin()
	{
		ResourceData resourceData = new ResourceData(GameResourcesManager.ResourceType.MULTIPLE_GOLD, 1);
		string prefab = GameResourcesManager.GetPrefab(resourceData.TypeResource);
		if (!string.IsNullOrEmpty(prefab))
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load(prefab), GetSpawnPosition(), Quaternion.identity);
			if (gameObject != null)
			{
				SpawnableResource component = gameObject.GetComponent<SpawnableResource>();
				component.Initialize(resourceData, -1, null);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!_hit && other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component.DragonMovementController.GetYSpeed() > 0f)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
				_targetHit = proxyPlayer;
				OnHit();
			}
		}
	}

	public override void OnHitPlayer(bool isPhysicAttack = true)
	{
		_isPhysicAttack = isPhysicAttack;
		_numHits = numHitsMax - 1;
		_targetHit = IGameController.IGCInstance.PlayerControllerProxyRef;
		OnHit();
	}

	protected override void OnFinishActionMovementBox()
	{
		_targetHit = null;
	}
}
