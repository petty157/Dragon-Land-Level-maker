public class CollectableItemData
{
	public enum CollectableItemType
	{
		TYPE_A = 0,
		TYPE_B = 1,
		TYPE_C = 2,
		TYPE_D = 3,
		TYPE_E = 4,
		TYPE_F = 5,
		KEY = 6,
		OTHER = 7
	}

	private int _id;

	private int _type;

	private string _prefab;

	private string _spriteEnabled;

	private string _spriteDisabled;

	private int _world;

	public int Id
	{
		get
		{
			return _id;
		}
	}

	public int Type
	{
		get
		{
			return _type;
		}
	}

	public string Prefab
	{
		get
		{
			return _prefab;
		}
	}

	public string SpriteEnabled
	{
		get
		{
			return _spriteEnabled;
		}
	}

	public string SpriteDisabled
	{
		get
		{
			return _spriteDisabled;
		}
	}

	public int World
	{
		get
		{
			return _world;
		}
	}

	public CollectableItemData(int id, int type, string prefab, string spriteEnabled, string spriteDisabled, int world)
	{
		_id = id;
		_type = type;
		_prefab = prefab;
		_spriteEnabled = spriteEnabled;
		_spriteDisabled = spriteDisabled;
		_world = world;
	}
}
