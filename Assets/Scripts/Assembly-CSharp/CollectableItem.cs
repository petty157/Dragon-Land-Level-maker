using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class CollectableItem : MonoBehaviour
{
	private const float TimeToPlaceUI = 1.5f;

	public Material catchedMaterial;

	private bool _collectedItemIsCatched;

	private LevelUserState _lvlUserState;

	private Renderer[] _renderer;

	private int _collectableItemId;

	private int _spawnPoint;

	private SphereCollider[] _sphereCollider;

	private MeshCollider[] _meshCollider;

	private ParticleSystem[] _particleSystems;

	private float speed = 60f;

	private float ForwardCam = 19f;

	private bool isFake;

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.ITEMS);
	}

	public void Initialize(int itemId, int spawnPoint)
	{
		isFake = false;
		_collectableItemId = itemId;
		_spawnPoint = spawnPoint;
		_renderer = GetComponentsInChildren<Renderer>();
		_sphereCollider = GetComponentsInChildren<SphereCollider>();
		_meshCollider = GetComponentsInChildren<MeshCollider>();
		_particleSystems = GetComponentsInChildren<ParticleSystem>();
		_lvlUserState = UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel);
		_collectedItemIsCatched = _lvlUserState.ItemIsCollected(_collectableItemId, _spawnPoint);
		if (_collectedItemIsCatched)
		{
			disableColliders();
			ChangeMaterial(_collectedItemIsCatched, false);
		}
	}

	public void Initialize(int spawnPoint)
	{
		isFake = true;
		_spawnPoint = spawnPoint;
		_renderer = GetComponentsInChildren<Renderer>();
		_sphereCollider = GetComponentsInChildren<SphereCollider>();
		_meshCollider = GetComponentsInChildren<MeshCollider>();
		_particleSystems = GetComponentsInChildren<ParticleSystem>();
	}

	public void InitializeUI(bool picked)
	{
		Object.Destroy(base.gameObject.GetComponentInChildren<RotateCollectable>());
		_renderer = GetComponentsInChildren<Renderer>();
		_sphereCollider = GetComponentsInChildren<SphereCollider>();
		_meshCollider = GetComponentsInChildren<MeshCollider>();
		_particleSystems = GetComponentsInChildren<ParticleSystem>();
		disableColliders();
		ChangeMaterial(picked, true);
	}

	private void disableColliders()
	{
		for (int i = 0; i < _sphereCollider.Length; i++)
		{
			_sphereCollider[i].enabled = false;
		}
		for (int j = 0; j < _meshCollider.Length; j++)
		{
			_meshCollider[j].enabled = false;
		}
		for (int k = 0; k < _particleSystems.Length; k++)
		{
			_particleSystems[k].Stop();
			_particleSystems[k].Clear();
		}
	}

	private void ChangeMaterial(bool catched, bool isUI)
	{
		if (catched)
		{
			for (int i = 0; i < _renderer.Length; i++)
			{
				_renderer[i].material = catchedMaterial;
			}
		}
	}

	private void PlaceItemUI()
	{
		GameController.instance.GuiMain.ItemsVisualContainer.PlaceItem(_collectableItemId, _spawnPoint);
		GameController.instance.GameMode.RemoveElementToGUI(base.gameObject);
		Object.Destroy(base.gameObject);
	}

	private Vector3 GetSpawnPoint()
	{
		return GameController.instance.GuiMain.ItemsVisualContainer.GetViewportPositionForSpawnItem(_spawnPoint);
	}

	private void AddElementToCatched()
	{
		if (isFake)
		{
			return;
		}
		List<int> list = new List<int>();
		list.Add(_spawnPoint);
		List<int> list2 = list;
		if (GameController.instance.collectedItemsCatched.Count > 0)
		{
			if (!GameController.instance.collectedItemsCatched.ContainsKey(_collectableItemId))
			{
				GameController.instance.collectedItemsCatched.Add(_collectableItemId, list2);
			}
			else if (!GameController.instance.collectedItemsCatched[_collectableItemId].Contains(_spawnPoint))
			{
				GameController.instance.collectedItemsCatched[_collectableItemId].AddRange(list2);
			}
		}
		else
		{
			GameController.instance.collectedItemsCatched.Add(_collectableItemId, list2);
		}
	}

	private void CatchColletableItem(bool catched)
	{
		GameController.instance.GameMode.SetElementToGUI(base.gameObject);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, base.transform.position);
		MasterAudio.PlaySoundAndForget("GPExtraItem");
		_collectedItemIsCatched = catched;
		disableColliders();
		base.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		CollectableItemEffect collectableItemEffect = base.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = ForwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = speed;
		collectableItemEffect.SetFinishAction(PlaceItemUI);
		collectableItemEffect.SetPositionAction(GetSpawnPoint);
		Object.Destroy(base.gameObject.GetComponentInChildren<RotateCollectable>());
		AddElementToCatched();
		GameController.instance.GuiMain.ItemsVisualContainer.RemoveObjectAtSpawnPoint(_spawnPoint);
		GameController.instance.GuiMain.ItemsVisualContainer.ShowAndHide();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!_collectedItemIsCatched && other.gameObject.tag == "Player")
		{
			Shadow component = GetComponent<Shadow>();
			if ((bool)component)
			{
				Object.Destroy(component);
			}
			CatchColletableItem(true);
		}
	}
}
