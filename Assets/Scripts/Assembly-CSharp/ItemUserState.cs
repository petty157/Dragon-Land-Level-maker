using SocialPoint.Attributes;

public class ItemUserState
{
	private const string ItemIdAttrKey = "ItemId";

	private const string ItemCountAttrKey = "Count";

	private int _itemsCount;

	private ItemData _itemDataRef;

	public int ItemId { get; private set; }

	public int Count
	{
		get
		{
			return _itemsCount;
		}
		set
		{
			_itemsCount = value;
			if (_itemsCount < 0)
			{
				_itemsCount = 0;
			}
		}
	}

	public ItemData ItemDataRef
	{
		get
		{
			if (_itemDataRef == null)
			{
				_itemDataRef = GameData.Instance.GetItemById(ItemId);
			}
			return _itemDataRef;
		}
	}

	public ItemUserState(int itemId)
		: this(itemId, 0)
	{
	}

	public ItemUserState(int itemId, int count)
	{
		ItemId = itemId;
		Count = count;
	}

	public ItemUserState(AttrDic node)
	{
		ItemId = node["ItemId"].AsValue.ToInt();
		Count = node["Count"].AsValue.ToInt();
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("ItemId", ItemId);
		attrDic.SetValue("Count", Count);
		return attrDic;
	}
}
