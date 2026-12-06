using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class TreasureReward : MonoBehaviour
{
	private float _timeOpen = 1f;

	private float _rewardRadius = 4f;

	private bool _openning;

	private float _timeCount;

	private bool _throwingTreasures;

	private Transform tapa;

	private Vector3 ClosedRotation;

	private Vector3 OpenRotation;

	private int _objectsThrown;

	private int _objectToThrow;

	private int _objectsQ;

	private float TimeBetweenCoins = 0.25f;

	private float _timeBetweenCoinsCount;

	private Treasure.UseToBuy _reward;

	private GameObject _openChestEmitter;

	private void Start()
	{
		base.transform.Rotate(180f * Vector3.up);
		tapa = base.transform.Find("prp_chest_lid_01");
		ClosedRotation = tapa.transform.rotation.eulerAngles;
		ClosedRotation.x = -90f;
		OpenRotation = ClosedRotation;
		OpenRotation.x = 90f;
		_throwingTreasures = false;
		_objectsThrown = 0;
		_timeBetweenCoinsCount = 0f;
		_objectsQ = _objectToThrow;
		_objectToThrow = Mathf.Min(_objectToThrow, 20);
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.L))
		{
			GameController.instance.PlayerControllerProxyRef.GetDragon().transform.position = base.transform.position + Vector3.up * 10f;
		}
		if (_openning && _timeCount < _timeOpen)
		{
			_timeCount += Time.deltaTime;
			Vector3 euler = Vector3.Lerp(ClosedRotation, OpenRotation, _timeCount / _timeOpen);
			tapa.rotation = Quaternion.Euler(euler);
			if (_timeCount >= _timeOpen)
			{
				_throwingTreasures = true;
			}
		}
		if (_throwingTreasures && _objectsThrown < _objectToThrow)
		{
			_timeBetweenCoinsCount += Time.deltaTime;
			if (_timeBetweenCoinsCount >= TimeBetweenCoins)
			{
				_timeBetweenCoinsCount -= TimeBetweenCoins;
				GameObject gameObject = InstantiateTreasure();
				ChestItemThrowPhysics chestItemThrowPhysics = gameObject.AddComponent<ChestItemThrowPhysics>();
				chestItemThrowPhysics.RewardRadius = _rewardRadius;
				chestItemThrowPhysics.GetComponent<Collider>().enabled = false;
				Object.Destroy(gameObject, 2f);
				_objectsThrown++;
			}
		}
	}

	private void OpenChest()
	{
		_timeCount = 0f;
		_openning = true;
		_openChestEmitter = Object.Instantiate(ResourcesEx.Load("chestSpark")) as GameObject;
		_openChestEmitter.gameObject.transform.parent = base.transform;
		_openChestEmitter.transform.localPosition = Vector3.up / 2f;
		MasterAudio.PlaySoundAndForget("LVLOpenChest");
		StartCoroutine(StopEmittingParticles());
	}

	private IEnumerator StopEmittingParticles()
	{
		yield return new WaitForSeconds(2f);
		_openChestEmitter.GetComponent<ParticleEmitter>().emit = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !_openning)
		{
			GameObject gameObject = other.gameObject;
			gameObject.GetComponent<DragonCharacterController>().DragonCollisionController.IsInmune = true;
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(gameObject.GetComponent<DragonCharacterController>());
			OpenChest();
			EventController.instance.LevelComplete(proxyPlayer);
			SumTreasure();
			StartCoroutine(RotateCamera(other));
		}
	}

	private IEnumerator RotateCamera(Collider other)
	{
		yield return new WaitForSeconds(3f);
		GameController.instance.GameMode.GameWins(3f);
		Object.Destroy(base.gameObject);
	}

	private GameObject InstantiateTreasure()
	{
		GameObject gameObject = null;
		switch (_reward)
		{
		case Treasure.UseToBuy.COINS:
			gameObject = InstantiateCoin();
			break;
		case Treasure.UseToBuy.GEMS:
			gameObject = InstantiateGem();
			break;
		case Treasure.UseToBuy.LIVES:
			gameObject = InstantiateHeart();
			break;
		}
		if ((bool)gameObject)
		{
			Object.Destroy(gameObject, 2f);
		}
		return gameObject;
	}

	private void SumTreasure()
	{
		switch (_reward)
		{
		case Treasure.UseToBuy.COINS:
			GameController.instance.CoinsPicked(_objectsQ);
			break;
		case Treasure.UseToBuy.GEMS:
			AddResources(GameResourcesManager.ResourceType.GEMS, _objectsQ);
			break;
		case Treasure.UseToBuy.LIVES:
			AddResources(GameResourcesManager.ResourceType.GEMS, _objectToThrow);
			break;
		}
	}

	private void AddResources(GameResourcesManager.ResourceType resourceType, int numberToSpawn)
	{
		List<ItemCollected> value = new List<ItemCollected>();
		ResourceData resource = new ResourceData(resourceType, 1);
		for (int i = 0; i < numberToSpawn; i++)
		{
			if (GameController.instance.collectedItemsGenericCatched.TryGetValue(resourceType, out value))
			{
				GameController.instance.collectedItemsGenericCatched[resourceType].Add(new ItemCollected(i + 1000, resource));
				continue;
			}
			GameController.instance.collectedItemsGenericCatched[resourceType] = new List<ItemCollected>
			{
				new ItemCollected(i + 1000, resource)
			};
		}
	}

	private GameObject InstantiateGem()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Collectable_Gem", ResourcesFolderPathHelper.COLLECTABLES)), base.transform.position + Vector3.up, Quaternion.identity) as GameObject;
		gameObject.GetComponent<Collider>().enabled = false;
		return gameObject;
	}

	private GameObject InstantiateCoin()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Coin", ResourcesFolderPathHelper.COINS)), base.transform.position + Vector3.up, Quaternion.identity) as GameObject;
		Object.Destroy(gameObject.GetComponent<CherryPrefab>());
		return gameObject;
	}

	private GameObject InstantiateHeart()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Collectable_Heart", ResourcesFolderPathHelper.COLLECTABLES)), base.transform.position + Vector3.up, Quaternion.identity) as GameObject;
		gameObject.GetComponent<Collider>().enabled = false;
		return gameObject;
	}
}
