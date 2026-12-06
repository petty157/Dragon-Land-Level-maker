using System.Collections.Generic;
using UnityEngine;

public class ItemsGenericPickedVisual : MonoBehaviour
{
	private const float kMaxNumber = 5f;

	private const float OnScreenHeight = 259f;

	private const float OffScreenHeight = 400f;

	public Camera MyCamera;

	public UIWidget ContainerLeft;

	public UIWidget ContainerMiddleLeft;

	public UIWidget ContainerMiddle;

	public UIWidget ContainerMiddleRight;

	public UIWidget ContainerRight;

	public UISprite background;

	public UIGrid gridContainer;

	[HideInInspector]
	public float KTimeShown = 3f;

	private float KRotationSpeed = 60f;

	private float kTimeFlaserAfter = 0.6f;

	private List<GameObject> _items = new List<GameObject>();

	private int _defaultCellWidth;

	private int _defaultGridWidth;

	private int _defaultGridHeight;

	private bool _isShown;

	private float _timer;

	private bool _maxCapacity;

	private void Awake()
	{
		_defaultCellWidth = (int)gridContainer.cellWidth;
		_defaultGridWidth = background.width;
		_defaultGridHeight = background.height;
	}

	public void Reset()
	{
		_isShown = false;
		_timer = 0f;
		_maxCapacity = false;
		_items.Clear();
		ResetGrid(_defaultGridWidth, _defaultGridHeight);
		base.gameObject.transform.localPosition = Vector3.up * 400f;
	}

	private void ClearGrid()
	{
		List<Transform> childList = gridContainer.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			Object.Destroy(childList[i].gameObject);
		}
		gridContainer.Reposition();
	}

	private void ResetGrid(int defaultWidth, int defaultHeight)
	{
		ClearGrid();
		background.height = defaultHeight;
		background.width = defaultWidth;
	}

	private void Update()
	{
		if (!_isShown)
		{
			return;
		}
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i] != null)
			{
				_items[i].transform.localRotation = Quaternion.Euler(new Vector3(0f, KRotationSpeed * Time.time, 0f));
			}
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

	public GameObject GetGameObjectCurrentNewWidget()
	{
		GameObject gameObject = null;
		if (!_maxCapacity)
		{
			gameObject = NGUITools.AddChild(gridContainer.gameObject);
		}
		else
		{
			List<Transform> childList = gridContainer.GetChildList();
			GameObject gameObject2 = childList[0].gameObject;
			if (gameObject2.transform.childCount > 0)
			{
				RemoveItems(gameObject2.transform.GetChild(0).gameObject);
			}
			gridContainer.RemoveChild(childList[0]);
			Object.Destroy(gameObject2);
			gridContainer.Reposition();
			gameObject = NGUITools.AddChild(gridContainer.gameObject);
		}
		gridContainer.Reposition();
		return gameObject;
	}

	public void CheckDestroyGameObject()
	{
		if ((float)gridContainer.transform.childCount >= 5f)
		{
			_maxCapacity = true;
		}
	}

	public void ShowCollectableItemInWidget(GameObject objectItem, GameObject widget)
	{
		objectItem.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		objectItem.transform.parent = widget.transform;
		objectItem.transform.localPosition = -Vector3.forward * 50f;
		objectItem.transform.localScale = Vector3.one * 35f;
		ShowFlareItemPicked(widget);
		_items.Add(objectItem);
	}

	public void RemoveItems(GameObject item)
	{
		_items.Remove(item);
	}

	private static void ShowFlareItemPicked(GameObject widget)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.GET_OBJECT_COIN, Vector3.zero, Quaternion.identity, widget.transform);
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject.transform.localPosition = Vector3.zero;
	}

	public Vector3 GetViewportPositionForSpawnItem(GameObject widget)
	{
		return MyCamera.WorldToViewportPoint(widget.transform.position);
	}

	public void ShowAndHide()
	{
		_timer = 0f;
		_isShown = true;
		if (!_maxCapacity)
		{
			background.width += _defaultCellWidth;
		}
		iTween.MoveTo(base.gameObject, iTween.Hash("position", Vector3.up * 259f, "time", 0.5f, "easetype", "easeOutQuad", "islocal", true));
	}
}
