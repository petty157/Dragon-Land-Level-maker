using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SPScrollView : MonoBehaviour
{
	[HideInInspector]
	public delegate void PopulateDelegate(Transform item, int dataIndex);

	public GameObject scrollView;

	public GameObject gridView;

	public UIPanel panel;

	[HideInInspector]
	public GameObject itemPrefab;

	private List<Transform> itemsPool = new List<Transform>();

	public int poolSize = 6;

	public int sizeCell = 50;

	private int extraBuffer = 10;

	[HideInInspector]
	public PopulateDelegate popDel;

	private ArrayList infoList;

	private Hashtable dataTracker = new Hashtable();

	private bool isUpdatingList;

	public void SetExtraBuffer(int val)
	{
		extraBuffer = val;
	}

	public void ClearTable()
	{
		foreach (Transform item in itemsPool)
		{
			item.parent = null;
			item.localPosition = -10000f * Vector3.up;
			Object.Destroy(item.gameObject);
		}
		itemsPool.Clear();
		scrollView.GetComponent<UIScrollView>().ResetPosition();
	}

	public void InitTableView(ArrayList inDataList, bool fixedSize = true)
	{
		RefreshPool();
		infoList = inDataList;
		dataTracker.Clear();
		for (int i = 0; i < infoList.Count; i++)
		{
			Transform itemFromPool = GetItemFromPool(i);
			if (itemFromPool != null)
			{
				InitListItemWithIndex(itemFromPool, i, i);
				continue;
			}
			break;
		}
		panel.RebuildAllDrawCalls();
	}

	private Transform GetItemFromPool(int i)
	{
		if (i >= 0 && i < poolSize)
		{
			itemsPool[i].gameObject.SetActive(true);
			return itemsPool[i];
		}
		return null;
	}

	private IEnumerator RepositionList()
	{
		yield return new WaitForSeconds(0.05f);
	}

	public void RefreshPool()
	{
		poolSize = (int)(scrollView.GetComponent<UIPanel>().baseClipRegion.w / (float)sizeCell) + extraBuffer;
		for (int i = 0; i < poolSize; i++)
		{
			GameObject gameObject = null;
			if (i < itemsPool.Count)
			{
				gameObject = itemsPool[i].gameObject;
			}
			else
			{
				gameObject = Object.Instantiate(itemPrefab);
				itemsPool.Add(gameObject.transform);
			}
			Transform transform = gameObject.transform;
			transform.gameObject.SetActive(false);
			SPScrollItemView component = transform.GetComponent<SPScrollItemView>();
			component.itemNumber = i;
			component.sizeCell = sizeCell;
			transform.name = "item" + i;
			if (gridView != null)
			{
				transform.parent = gridView.transform;
			}
			else
			{
				transform.parent = scrollView.transform;
			}
			transform.localScale = Vector3.one;
			transform.localPosition = new Vector3(0f, -GetSumSizes(i), 0f);
		}
	}

	public void AddElement(object anObject)
	{
		infoList.Add(anObject);
	}

	private void InitListItemWithIndex(Transform item, int dataIndex, int poolIndex)
	{
		SPScrollItemView spsciv = item.GetComponent<SPScrollItemView>();
		if (spsciv != null)
		{
			spsciv.itemDataIndex = dataIndex;
			spsciv.listPopulator = this;
			spsciv.panel = panel;
		}
		UIWidget component = item.gameObject.GetComponent<UIWidget>();
		if (component != null)
		{
			component.leftAnchor.target = null;
			component.rightAnchor.target = null;
			component.topAnchor.target = null;
			component.bottomAnchor.target = null;
			component.updateAnchors = UIRect.AnchorUpdate.OnEnable;
		}
		item.localPosition = new Vector3(0f, -GetSumSizes(dataIndex), 0f);
		item.localScale = Vector3.one;
		FillCell(item, dataIndex);
		if (spsciv != null)
		{
			if (dataTracker.ContainsKey(spsciv.itemDataIndex))
			{
				dataTracker[spsciv.itemDataIndex] = spsciv.itemNumber;
			}
			else
			{
				dataTracker.Add(spsciv.itemDataIndex, spsciv.itemNumber);
			}
		}
	}

	public void FillCell(Transform t, int withIndex)
	{
		if (popDel != null)
		{
			popDel(t, withIndex);
		}
	}

	private void OnDestroy()
	{
		if (popDel != null)
		{
			popDel = null;
		}
	}

	public IEnumerator ItemIsInvisible(int itemNumber)
	{
		if (isUpdatingList)
		{
			yield return null;
		}
		isUpdatingList = true;
		if (infoList.Count > poolSize)
		{
			Transform item = itemsPool[itemNumber];
			int itemDataIndex = 0;
			itemDataIndex = item.GetComponent<SPScrollItemView>().itemDataIndex;
			int indexToCheck = 0;
			SPScrollItemView infItem = null;
			if (dataTracker.ContainsKey(itemDataIndex + 1))
			{
				infItem = itemsPool[(int)dataTracker[itemDataIndex + 1]].GetComponent<SPScrollItemView>();
				if (infItem != null && infItem.verifyVisibility())
				{
					indexToCheck = itemDataIndex - extraBuffer / 2;
					if (dataTracker.ContainsKey(indexToCheck))
					{
						int i = indexToCheck;
						while (i >= 0 && dataTracker.ContainsKey(i))
						{
							infItem = itemsPool[(int)dataTracker[i]].GetComponent<SPScrollItemView>();
							if (infItem != null && !infItem.verifyVisibility())
							{
								item = itemsPool[(int)dataTracker[i]];
								if (i + poolSize < infoList.Count && i > -1)
								{
									PrepareListItemWithIndex(item, i + poolSize, i);
								}
							}
							i--;
						}
					}
				}
			}
			if (dataTracker.ContainsKey(itemDataIndex - 1))
			{
				infItem = itemsPool[(int)dataTracker[itemDataIndex - 1]].GetComponent<SPScrollItemView>();
				if (infItem != null && infItem.verifyVisibility())
				{
					indexToCheck = itemDataIndex + extraBuffer / 2;
					if (dataTracker.ContainsKey(indexToCheck))
					{
						for (int j = indexToCheck; j < infoList.Count && dataTracker.ContainsKey(j); j++)
						{
							infItem = itemsPool[(int)dataTracker[j]].GetComponent<SPScrollItemView>();
							if (infItem != null && !infItem.verifyVisibility())
							{
								item = itemsPool[(int)dataTracker[j]];
								if (j - poolSize > -1 && j < infoList.Count)
								{
									PrepareListItemWithIndex(item, j - poolSize, j);
								}
							}
						}
					}
				}
			}
		}
		isUpdatingList = false;
	}

	private int GetSumSizes(int toIndex = -1)
	{
		int num = 0;
		for (int i = 0; i < itemsPool.Count && (toIndex == -1 || i != toIndex); i++)
		{
			num += itemsPool[i].GetComponent<SPScrollItemView>().sizeCell;
		}
		return num;
	}

	public void UpdateInfoShown()
	{
		for (int i = 0; i < itemsPool.Count; i++)
		{
			FillCell(itemsPool[i], itemsPool[i].GetComponent<SPScrollItemView>().itemDataIndex);
		}
	}

	private void PrepareListItemWithIndex(Transform item, int newIndex, int oldIndex)
	{
		if (newIndex < oldIndex)
		{
			item.localPosition += new Vector3(0f, GetSumSizes(), 0f);
		}
		else
		{
			item.localPosition -= new Vector3(0f, GetSumSizes(), 0f);
		}
		item.GetComponent<SPScrollItemView>().itemDataIndex = newIndex;
		item.name = "item" + newIndex;
		FillCell(item, newIndex);
		dataTracker.Add(newIndex, (int)dataTracker[oldIndex]);
		dataTracker.Remove(oldIndex);
	}
}
