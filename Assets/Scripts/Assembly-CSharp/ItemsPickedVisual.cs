using System.Collections.Generic;
using UnityEngine;

public class ItemsPickedVisual : MonoBehaviour
{
	public Camera MyCamera;

	public UIWidget ContainerLeft;

	public UIWidget ContainerMiddleLeft;

	public UIWidget ContainerMiddle;

	public UIWidget ContainerMiddleRight;

	public UIWidget ContainerRight;

	private Dictionary<int, UIWidget> _spawnWidgets = new Dictionary<int, UIWidget>();

	private List<GameObject> _items = new List<GameObject>();

	private float kRotationSpeed = 60f;

	private float KTimeShown = 3f;

	private float kTimeFlaserAfter = 0.6f;

	private bool _isShown;

	private float _timer;

	public void Reset()
	{
		_isShown = false;
		_timer = 0f;
		_spawnWidgets.Clear();
		_items.Clear();
	}

	private void Update()
	{
		if (!_isShown)
		{
			return;
		}
		for (int i = 0; i < _items.Count; i++)
		{
			_items[i].transform.localRotation = Quaternion.Euler(new Vector3(0f, kRotationSpeed * Time.time, 0f));
		}
		_timer += Time.deltaTime;
		if (_timer > KTimeShown)
		{
			if (_timer > KTimeShown + kTimeFlaserAfter)
			{
				_isShown = false;
				return;
			}
			iTween.MoveTo(base.gameObject, iTween.Hash("position", Vector3.up * 400f, "time", 0.5f, "easetype", "easeInQuad", "islocal", true));
		}
	}

	public void PlaceItem(int itemId, int spawnPoint)
	{
		ShowCollectableItemInWidget(new CollectableMapItemInfo(itemId, spawnPoint), _spawnWidgets[spawnPoint], true);
		ShowFlareItemPicked(_spawnWidgets[spawnPoint]);
	}

	private CollectableMapItemInfo GetCollectableItemInSpawnPosition(List<CollectableMapItemInfo> items, int spawnPosition)
	{
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i].SpawnPoint == spawnPosition)
			{
				return items[i];
			}
		}
		return new CollectableMapItemInfo(-1, -1);
	}

	private void ShowCollectableItemInWidget(CollectableMapItemInfo item, UIWidget widget, bool isNew)
	{
		_spawnWidgets[item.SpawnPoint] = widget;
		bool flag = isNew;
		if (!isNew)
		{
			LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel);
			flag = levelUserStateById.ItemIsCollected(item.ItemId, item.SpawnPoint);
		}
		CollectableItemData collectableItemById = GameData.Instance.GetCollectableItemById(item.ItemId);
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load(collectableItemById.Prefab), base.transform.position, Quaternion.identity);
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		CollectableItem component = gameObject.GetComponent<CollectableItem>();
		component.InitializeUI(!flag);
		component.transform.parent = widget.transform;
		component.transform.localPosition = Vector3.zero;
		component.transform.localScale = Vector3.one * 70f;
		_items.Add(component.gameObject);
	}

	private void ShowFlareItemPicked(UIWidget widget)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("Particle Item Disappear")) as GameObject;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject.transform.parent = widget.transform;
		gameObject.transform.localPosition = Vector3.zero;
		Object.Destroy(gameObject, 3f);
	}

	public void RemoveObjectAtSpawnPoint(int spawnPoint)
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Transform item in _spawnWidgets[spawnPoint].transform)
		{
			list.Add(item.gameObject);
		}
		list.ForEach(delegate(GameObject child)
		{
			_items.Remove(child);
		});
		list.ForEach(delegate(GameObject child)
		{
			Object.Destroy(child);
		});
	}

	public Vector3 GetViewportPositionForSpawnItem(int spawnPoint)
	{
		return MyCamera.WorldToViewportPoint(_spawnWidgets[spawnPoint].transform.position);
	}

	public Vector3 GetViewportPositionForSpawnItem(GameObject widget)
	{
		return MyCamera.WorldToViewportPoint(widget.transform.position);
	}

	public void ShowAndHide()
	{
		_timer = 0f;
		_isShown = true;
		iTween.MoveTo(base.gameObject, iTween.Hash("position", Vector3.up * 259f, "time", 0.5f, "easetype", "easeOutQuad", "islocal", true));
	}
}
