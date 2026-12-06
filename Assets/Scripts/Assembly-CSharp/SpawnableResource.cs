using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SpawnableResource : ISpawnableResource
{
	private const float _timeToPlaceUI = 1.5f;

	[HideInInspector]
	public bool IsPicked;

	[HideInInspector]
	public ResourceData _resourceData;

	public bool useElementWithoutSpawn;

	public int ItemId = -1;

	public List<EventDelegate> OnResourcePicked;

	protected GameObject _parentGO;

	private float _speed = 60f;

	private float _forwardCam = 19f;

	private bool _firstEnter = true;

	private GameObject _widget;

	private Vector3 _initialScale;

	private SpawnObjects.CallbackSpawnObject _callbackPicked;

	protected virtual bool HaveIdToSpawn()
	{
		return ItemId != -1;
	}

	public void Awake()
	{
		_initialScale = base.transform.localScale;
	}

	public void SetCallbackPicked(SpawnObjects.CallbackSpawnObject callback)
	{
		_callbackPicked = (SpawnObjects.CallbackSpawnObject)Delegate.Combine(_callbackPicked, callback);
	}

	public void Start()
	{
		Init();
	}

	protected virtual void Init()
	{
		if (useElementWithoutSpawn)
		{
			if (HaveIdToSpawn())
			{
				SpawnResourceData spawnResourceDataForCurrentLevel = GameData.Instance.GetSpawnResourceDataForCurrentLevel(ItemId);
				Initialize(spawnResourceDataForCurrentLevel.ResourceToSpawn, ItemId, null);
			}
			else
			{
				ResourceData resourceData = new ResourceData(GetResourcetype(), 1);
				Initialize(resourceData, ItemId, null);
			}
		}
	}

	public void Initialize(ResourceData resourceData, int itemId, GameObject parentGO)
	{
		_resourceData = resourceData;
		_parentGO = parentGO;
		ItemId = itemId;
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.ITEMS);
		_initialScale *= GameResourcesManager.InGameGetLocalScale(_resourceData.TypeResource);
		base.transform.localScale = _initialScale;
	}

	protected virtual GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.GOLD;
	}

	protected virtual void OnTriggerEnter(Collider other)
	{
		if (!_firstEnter || !(other.gameObject.tag == "Player"))
		{
			return;
		}
		_firstEnter = false;
		IsPicked = true;
		if (_callbackPicked != null)
		{
			if (base.transform.parent != null)
			{
				_callbackPicked(base.transform.parent.gameObject);
			}
			else
			{
				_callbackPicked(base.gameObject);
			}
		}
		if (_resourceData != null)
		{
			CatchCollectableItem(GameResourcesManager.UseLabelToNotificate(_resourceData.TypeResource));
		}
	}

	protected virtual void StoreInGameController()
	{
		List<ItemCollected> value = null;
		if (GameController.instance.collectedItemsGenericCatched.TryGetValue(_resourceData.TypeResource, out value))
		{
			value.Add(new ItemCollected(ItemId, _resourceData));
			return;
		}
		GameController.instance.collectedItemsGenericCatched[_resourceData.TypeResource] = new List<ItemCollected>
		{
			new ItemCollected(ItemId, _resourceData)
		};
	}

	protected virtual void AddResource()
	{
	}

	protected virtual void CatchCollectableItem(bool applyLabel = true, bool gotoWidget = true)
	{
		DestroyShadow();
		EventDelegate.Execute(OnResourcePicked);
		if (IsStackEnemy())
		{
			StackableEnemy.DestroyElement(base.gameObject);
		}
		GameController.instance.GameMode.SetElementToGUI(base.gameObject);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, base.transform.position);
		PlayCatchSound();
		StoreInGameController();
		AddResource();
		if (gotoWidget)
		{
			GetFinalPositionWidget();
		}
		CollectableItemEffect collectableItemEffect = base.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = _forwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = _speed;
		collectableItemEffect.SetFinishAction(PlaceItem);
		collectableItemEffect.SetPositionAction(PositionWidget);
		if (gotoWidget)
		{
			GameController.instance.GuiMain.ItemsGenericVisualContainer.KTimeShown = 1.25f;
			GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowAndHide();
		}
		if (applyLabel)
		{
			ShowLabelInfoIfNeeded();
		}
		base.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
	}

	private void DestroyShadow()
	{
		Shadow component = GetComponent<Shadow>();
		if ((bool)component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	protected virtual void PlayCatchSound()
	{
		MasterAudio.PlaySoundAndForget("GPExtraItem");
	}

	protected virtual void ShowLabelInfoIfNeeded()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("LabelCollectedResource")) as GameObject;
		gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UILabel component = gameObject.GetComponent<UILabel>();
		if (component != null)
		{
			component.SetText("+" + GemCurrencyMult.DisplayValue(_resourceData) + " " + GameResourcesManager.GetResourceLocalized(_resourceData));
		}
	}

	protected virtual void PlaceItem()
	{
		if ((bool)GameController.instance && (bool)GameController.instance.GuiMain)
		{
			string uIPrefab = GameResourcesManager.GetUIPrefab(_resourceData.TypeResource);
			if (!string.IsNullOrEmpty(uIPrefab))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(uIPrefab)) as GameObject;
				gameObject.transform.localScale = base.transform.localScale;
				GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowCollectableItemInWidget(gameObject, _widget);
				GameController.instance.GameMode.RemoveElementToGUI(base.gameObject);
				AddExperience();
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnDestroy()
	{
		if (_parentGO != null)
		{
			UnityEngine.Object.Destroy(_parentGO);
		}
	}

	protected virtual void AddExperience()
	{
	}

	private void GetFinalPositionWidget()
	{
		_widget = GameController.instance.GuiMain.ItemsGenericVisualContainer.GetGameObjectCurrentNewWidget();
	}

	protected virtual Vector3 PositionWidget()
	{
		if ((bool)GameController.instance && (bool)GameController.instance.GuiMain && (bool)GameController.instance.GuiMain.ItemsGenericVisualContainer)
		{
			return GameController.instance.GuiMain.ItemsGenericVisualContainer.GetViewportPositionForSpawnItem(_widget);
		}
		return Vector3.zero;
	}
}
