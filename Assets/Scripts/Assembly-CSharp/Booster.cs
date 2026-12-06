using DarkTonic.MasterAudio;
using UnityEngine;

public class Booster : ISpawnableResource
{
	private const int kIdPotionHealth = 8;

	private const float _timeToPlaceUI = 1.5f;

	public PowerUpType PowerUpType;

	public PowerUpCategory PowerUpCategory;

	private PowerUpItem _powerUpItem;

	private GameController _gameController;

	private InitializeBooster _initialize;

	public bool IsAffectedByGravity;

	private float GravityForceMultiplier = 1f;

	private bool _goToDragon;

	private float _goToDragonTimer;

	private Vector3 _startPosition = Vector3.zero;

	private float _speed = 60f;

	private float _forwardCam = 19f;

	private GameObject _widget;

	private float _elapsedTimeSincePickUp;

	private float _powerUpRespawnTime;

	private bool _inLevel = true;

	private bool IsWaitingForRespawn { get; set; }

	public void SetInLevel(bool inLevel)
	{
		_inLevel = inLevel;
	}

	public override StackableElementType GetStackElement()
	{
		return StackableElementType.BOOSTER;
	}

	public override bool IsBooster()
	{
		return true;
	}

	public void PlayerCreatedPowerupWithId(PowerUpItem item)
	{
		IsAffectedByGravity = true;
		GravityForceMultiplier = 0.3f;
		_goToDragon = true;
		_goToDragonTimer = 0f;
		_powerUpItem = item;
		_startPosition = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + Vector3.up * 3f;
		if (item.Id == GameData.Instance.GetItemByType(PowerUpType.HEALTH).Id)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.SetInmuneUsingPotion(true);
		}
	}

	private void OnEnable()
	{
		_powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(PowerUpType, PowerUpCategory.PREMIUM);
		_initialize = GetComponentInParent<InitializeBooster>();
	}

	private void Update()
	{
		if (_initialize.gameObject != null)
		{
			_initialize.RendererObject.transform.Rotate(Vector3.forward * 360f * Time.deltaTime * -0.25f);
		}
		ComputeRespawn(Time.deltaTime);
	}

	private void ComputeRespawn(float deltaTime)
	{
		if (IsWaitingForRespawn)
		{
			_elapsedTimeSincePickUp += deltaTime;
			if (_elapsedTimeSincePickUp >= _powerUpRespawnTime)
			{
				EnablePowerUp();
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!IGameController.IGCInstance || !IGameController.IGCInstance.LevelStarted || (!other.CompareTag("Player") && !other.CompareTag("PlayerBot")))
		{
			return;
		}
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if (component == null)
		{
			return;
		}
		if ((bool)GameController.instance)
		{
			if (IsStackEnemy())
			{
				StackableEnemy.DestroyElement(base.transform.parent.gameObject);
			}
			GameController.instance._itemPickedCounter++;
			if (PowerUpType == PowerUpType.HEALTH)
			{
				GameController.instance._itemPickedPotionHpCounter++;
			}
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOOSTERTAKEN, base.transform.position);
		}
		if (IsWaitingForRespawn)
		{
			return;
		}
		if (CanCatchItemToUI())
		{
			CatchItemToUI();
			component.PowerUpDragonController.ProcessPickedUpPowerUp(_powerUpItem, _inLevel);
			return;
		}
		MasterAudio.PlaySoundAndForget("GPPowerUpPicked");
		SkillEffect component2 = other.GetComponent<SkillEffect>();
		if ((bool)component2)
		{
			bool reload = component.PowerUpDragonController.PowerUpControllerRef.CurrentActivePowerup == null || (component.PowerUpDragonController.PowerUpControllerRef.CurrentActivePowerup != null && component.PowerUpDragonController.PowerUpControllerRef.CurrentActivePowerup.ItemType != _powerUpItem.ItemType);
			component2.CheckSkillsDragon(_powerUpItem, reload);
		}
		component.PowerUpDragonController.PickedUpPowerUpWithId(_powerUpItem, _inLevel);
		_initialize.gameObject.DestroyAfterThisSeconds(0.2f);
		if (component == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			GameController.instance.AddExperience(GAMEPLAY_ITEM.BOOSTER_COLLECT);
			GameObject gameObject = Object.Instantiate(Resources.Load("PanelBooster")) as GameObject;
			gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localRotation = Quaternion.identity;
			UILabel component3 = gameObject.GetComponent<UILabel>();
			if (component3 != null)
			{
				component3.SetKey("tid_booster_message", false, _powerUpItem.Name, "activated");
			}
			if (_powerUpItem.ItemType == PowerUpType.ATTACK && TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.BOOSTER_ATTACK, EnableDragon))
			{
				component.GetInputController().IgnoreInput = true;
			}
		}
	}

	private void CatchItemToUI()
	{
		_initialize.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		GameController.instance.GameMode.SetElementToGUI(base.gameObject);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, base.transform.position);
		if (PowerUpType == PowerUpType.HEALTH)
		{
			MasterAudio.PlaySoundAndForget("GPHealthItem");
		}
		else
		{
			MasterAudio.PlaySoundAndForget("GPExtraItem");
		}
		CollectableItemEffect collectableItemEffect = _initialize.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = _forwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = _speed;
		collectableItemEffect.SetFinishAction(PlaceItem);
		collectableItemEffect.SetPositionAction(PositionWidget);
	}

	private void PlaceItem()
	{
		float asFloat = GameData.Instance.GetGlobalByKey("life_to_gain_by_potion").AsFloat;
		int idDragon = 0;
		int dragonId = ((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon)) ? IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonID : UserState.Instance.CurrentDragonID);
		float num = UserState.Instance.GetDragonOwnedById(dragonId).MaxHealth();
		int lives = (int)(num * asFloat);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().AddHeart(lives);
		if (_powerUpItem.Id == GameData.Instance.GetItemByType(PowerUpType.HEALTH).Id)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.SetInmuneUsingPotion(false);
		}
		GameController.instance.GameMode.RemoveElementToGUI(base.gameObject);
		Object.Destroy(_initialize.gameObject);
	}

	private Vector3 PositionWidget()
	{
		GameObject widget = null;
		if (PowerUpType == PowerUpType.HEALTH)
		{
			widget = GameController.instance.GuiMain.LifeDragon.gameObject;
		}
		return GameController.instance.GuiMain.ItemsGenericVisualContainer.GetViewportPositionForSpawnItem(widget);
	}

	private bool CanCatchItemToUI()
	{
		return PowerUpType == PowerUpType.HEALTH;
	}

	private void EnableDragon()
	{
		TutorialManager.Instance.EnableDragon(UserState.Instance.CurrentDragonID == 1);
	}

	private void ActivateTutorial()
	{
		GameObject gameObject = GameObject.Find("TutorialAttackController");
		if ((bool)gameObject)
		{
			gameObject.GetComponent<TutorialAttackController>().StartTutorial();
		}
	}

	private void ApplyGravityForce()
	{
		if (IsAffectedByGravity)
		{
			if (PhysicsHelper.CanApplyGravityForce(_initialize.transform))
			{
				IsAffectedByGravity = false;
			}
			else
			{
				_initialize.transform.position = new Vector3(_initialize.transform.position.x, _initialize.transform.position.y + -4f * Time.fixedDeltaTime * GravityForceMultiplier, _initialize.transform.position.z);
			}
		}
	}

	private void DisablePowerUpForThisSeconds(float time)
	{
		IsWaitingForRespawn = true;
		SetEnabled(false);
		_elapsedTimeSincePickUp = 0f;
		_powerUpRespawnTime = Mathf.Max(0f, time);
	}

	private void DisablePowerUpForEver()
	{
		IsWaitingForRespawn = false;
		SetEnabled(false);
	}

	private void EnablePowerUp()
	{
		IsWaitingForRespawn = false;
		SetEnabled(true);
	}

	private void ApplyGoToDragon()
	{
		if (_goToDragon)
		{
			_goToDragonTimer += Time.deltaTime;
			Vector3 b = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + Vector3.up;
			_initialize.transform.position = Vector3.Lerp(_startPosition, b, _goToDragonTimer);
			if (_goToDragonTimer > 1f)
			{
				_goToDragon = false;
			}
		}
	}

	private void FixedUpdate()
	{
		ApplyGravityForce();
		if (IsAffectedByGravity)
		{
			ApplyGoToDragon();
		}
	}

	private void SetEnabled(bool isEnabled)
	{
		base.transform.GetComponent<SphereCollider>().enabled = isEnabled;
		_initialize.RendererObject.SetRecursiveActive(isEnabled);
		_initialize.Particles.SetRecursiveActive(isEnabled);
	}
}
