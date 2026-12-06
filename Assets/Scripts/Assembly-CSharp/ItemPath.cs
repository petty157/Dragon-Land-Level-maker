using System;
using UnityEngine;

public class ItemPath : MonoBehaviour
{
	public enum ItemPositionMode
	{
		FIXED_ITEMS = 0,
		ITEM_SEPARATION = 1
	}

	public enum ItemDirectionMode
	{
		ORIGINAL_DIRECTION = 0,
		PATH_DIRECTION = 1
	}

	public enum PathMode
	{
		LINEAR = 0,
		BEZIER = 1
	}

	[SerializeField]
	protected GameObject _item;

	[SerializeField]
	protected PathMode _pathMode;

	[SerializeField]
	protected ItemDirectionMode _itemDirectionMode;

	[SerializeField]
	protected ItemPositionMode _itemPositionMode;

	[SerializeField]
	protected Vector3 _v3PathBegin;

	[SerializeField]
	protected Vector3 _v3PathEnd;

	[SerializeField]
	protected Vector3 _v3PathBeginDirection;

	[SerializeField]
	protected Vector3 _v3PathEndDirection;

	[SerializeField]
	protected int _numItems;

	[SerializeField]
	protected float _itemDistance;

	[SerializeField]
	protected float _itemOffsetBegin;

	[SerializeField]
	protected float _itemOffsetEnd;

	[SerializeField]
	protected BezierCurve _bezier;

	public GameObject item
	{
		get
		{
			return _item;
		}
		set
		{
			_item = value;
			RemoveItemsFrom(0);
			Refresh();
		}
	}

	public PathMode pathMode
	{
		get
		{
			return _pathMode;
		}
		set
		{
			_pathMode = value;
			Refresh();
		}
	}

	public ItemDirectionMode itemDirectionMode
	{
		get
		{
			return _itemDirectionMode;
		}
		set
		{
			_itemDirectionMode = value;
			Refresh();
		}
	}

	public ItemPositionMode itemPositionMode
	{
		get
		{
			return _itemPositionMode;
		}
		set
		{
			_itemPositionMode = value;
			Refresh();
		}
	}

	public Vector3 pathBegin
	{
		get
		{
			return _v3PathBegin;
		}
		set
		{
			_v3PathBegin = value;
			Refresh();
		}
	}

	public Vector3 pathEnd
	{
		get
		{
			return _v3PathEnd;
		}
		set
		{
			_v3PathEnd = value;
			Refresh();
		}
	}

	public Vector3 pathBeginDirection
	{
		get
		{
			return _v3PathBeginDirection;
		}
		set
		{
			_v3PathBeginDirection = value;
			Refresh();
		}
	}

	public Vector3 pathEndDirection
	{
		get
		{
			return _v3PathEndDirection;
		}
		set
		{
			_v3PathEndDirection = value;
			Refresh();
		}
	}

	public int numItems
	{
		get
		{
			return _numItems;
		}
		set
		{
			if (value < 2)
			{
				value = 2;
			}
			_numItems = value;
			Refresh();
		}
	}

	public float itemDistance
	{
		get
		{
			return _itemDistance;
		}
		set
		{
			if (value < 0.1f)
			{
				value = 0.1f;
			}
			_itemDistance = value;
			Refresh();
		}
	}

	public float itemOffsetBegin
	{
		get
		{
			return _itemOffsetBegin;
		}
		set
		{
			if (value < 0f)
			{
				value = 0f;
			}
			_itemOffsetBegin = value;
			Refresh();
		}
	}

	public float itemOffsetEnd
	{
		get
		{
			return _itemOffsetEnd;
		}
		set
		{
			if (value < 0f)
			{
				value = 0f;
			}
			_itemOffsetEnd = value;
			Refresh();
		}
	}

	private void Awake()
	{
		UnityEngine.Object.Destroy(this);
	}

	private void Refresh()
	{
		if (_pathMode == PathMode.LINEAR)
		{
			if (_itemPositionMode == ItemPositionMode.ITEM_SEPARATION)
			{
				PlaceElementsLinearSeparation();
			}
			else if (_itemPositionMode == ItemPositionMode.FIXED_ITEMS)
			{
				PlaceElementsLinearFixed();
			}
		}
		else if (_pathMode == PathMode.BEZIER)
		{
			RefreshBezier();
			if (_itemPositionMode == ItemPositionMode.ITEM_SEPARATION)
			{
				PlaceElementsBezierDistance(_itemDistance);
			}
			else if (_itemPositionMode == ItemPositionMode.FIXED_ITEMS)
			{
				float distance = (_bezier.distance - _itemOffsetBegin - _itemOffsetEnd) / (float)_numItems;
				PlaceElementsBezierDistance(distance);
			}
		}
	}

	private void RefreshBezier()
	{
		if (_bezier == null)
		{
			_bezier = new BezierCurve(_v3PathBegin, _v3PathBeginDirection, _v3PathEndDirection, _v3PathEnd);
		}
		else
		{
			_bezier.Set(_v3PathBegin, _v3PathBeginDirection, _v3PathEndDirection, _v3PathEnd);
		}
	}

	private void PlaceElementsLinearFixed()
	{
		int i = 0;
		Vector3 v3PathBegin = _v3PathBegin;
		Vector3 forward = new Vector3(_v3PathEnd.x - _v3PathBegin.x, _v3PathEnd.y - _v3PathBegin.y, _v3PathEnd.z - _v3PathBegin.z);
		float num = forward.magnitude - _itemOffsetBegin - _itemOffsetEnd;
		if (num < 0f)
		{
			num = 0f;
		}
		if (forward.magnitude - _itemOffsetBegin >= 0f)
		{
			float num2 = num / (float)(_numItems - 1);
			forward.Normalize();
			Quaternion qtRotation = ((_itemDirectionMode != ItemDirectionMode.PATH_DIRECTION) ? Quaternion.identity : Quaternion.LookRotation(forward));
			for (i = 0; i < _numItems; i++)
			{
				v3PathBegin.Set(_v3PathBegin.x + _itemOffsetBegin * forward.x + num2 * (float)i * forward.x, _v3PathBegin.y + _itemOffsetBegin * forward.y + num2 * (float)i * forward.y, _v3PathBegin.z + _itemOffsetBegin * forward.z + num2 * (float)i * forward.z);
				PlaceItem(i, v3PathBegin, qtRotation);
			}
		}
		RemoveItemsFrom(i);
	}

	private void PlaceElementsLinearSeparation()
	{
		Vector3 forward = new Vector3(_v3PathEnd.x - _v3PathBegin.x, _v3PathEnd.y - _v3PathBegin.y, _v3PathEnd.z - _v3PathBegin.z);
		forward.Normalize();
		Vector3 vector = new Vector3(_v3PathBegin.x + _itemOffsetBegin * forward.x, _v3PathBegin.y + _itemOffsetBegin * forward.y, _v3PathBegin.z + _itemOffsetBegin * forward.z);
		Vector3 v3Pos = vector;
		Vector3 vector2 = new Vector3(_v3PathEnd.x - _itemOffsetEnd * forward.x, _v3PathEnd.y - _itemOffsetEnd * forward.y, _v3PathEnd.z - _itemOffsetEnd * forward.z);
		Quaternion qtRotation = ((_itemDirectionMode != ItemDirectionMode.PATH_DIRECTION) ? Quaternion.identity : Quaternion.LookRotation(forward));
		int num = 200;
		int num2 = 0;
		if (!(_itemDistance > 0f))
		{
			return;
		}
		while ((!(forward.x > 0f) || !(v3Pos.x > vector2.x)) && (!(forward.x < 0f) || !(v3Pos.x < vector2.x)) && (!(forward.y > 0f) || !(v3Pos.y > vector2.y)) && (!(forward.y < 0f) || !(v3Pos.y < vector2.y)) && (!(forward.z > 0f) || !(v3Pos.z > vector2.z)) && (!(forward.z < 0f) || !(v3Pos.z < vector2.z)))
		{
			PlaceItem(num2, v3Pos, qtRotation);
			v3Pos.Set(v3Pos.x + _itemDistance * forward.x, v3Pos.y + _itemDistance * forward.y, v3Pos.z + _itemDistance * forward.z);
			num2++;
			if (num2 > num)
			{
				Debug.Log("Broken, too many");
				break;
			}
		}
		RemoveItemsFrom(num2);
	}

	private void PlaceElementsBezierDistance(float distance)
	{
		float num = _itemOffsetBegin;
		if (!(distance > 0f))
		{
			return;
		}
		int num2 = 0;
		int num3 = 200;
		if (num + _itemOffsetEnd <= _bezier.distance)
		{
			Vector4 atDistance = _bezier.GetAtDistance(num);
			while (atDistance.w <= 1f && num + _itemOffsetEnd <= _bezier.distance)
			{
				PlaceItem(qtRotation: (_itemDirectionMode != ItemDirectionMode.PATH_DIRECTION) ? Quaternion.identity : Quaternion.LookRotation(_bezier.EvalDerivative(atDistance.w)), index: num2, v3Pos: new Vector3(atDistance.x, atDistance.y, atDistance.z));
				num += distance;
				atDistance = _bezier.GetAtDistance(num);
				num2++;
				if (num2 > num3)
				{
					Debug.Log("Broken, too many");
					break;
				}
			}
		}
		RemoveItemsFrom(num2);
	}

	private void PlaceItem(int index, Vector3 v3Pos, Quaternion qtRotation)
	{
		if (base.transform.childCount <= index)
		{
			GameObject gameObject;
			try
			{
				gameObject = UnityEngine.Object.Instantiate(_item);
				gameObject.transform.position = v3Pos;
				gameObject.transform.rotation = qtRotation;
			}
			catch (Exception)
			{
				gameObject = (GameObject)UnityEngine.Object.Instantiate(_item, v3Pos, qtRotation);
			}
			gameObject.name = _item.name + "_" + (index + 1);
			gameObject.transform.parent = base.transform;
		}
		else
		{
			Transform child = base.transform.GetChild(index);
			child.position = v3Pos;
			child.rotation = qtRotation;
		}
	}

	private void RemoveItemsFrom(int index)
	{
		int num = 0;
		while (base.transform.childCount > index)
		{
			Transform child = base.transform.GetChild(index);
			UnityEngine.Object.DestroyImmediate(child.gameObject);
			num++;
			if (num > 200)
			{
				Debug.Log("Break, too much");
				break;
			}
		}
	}
}
