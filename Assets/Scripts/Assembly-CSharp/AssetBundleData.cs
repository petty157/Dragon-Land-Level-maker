public class AssetBundleData
{
	private string _name;

	private string _prefix;

	private string _parent;

	private int _version;

	private int _packageVersion;

	private long _size;

	public string Name
	{
		get
		{
			return _name;
		}
	}

	public string Prefix
	{
		get
		{
			return _prefix;
		}
	}

	public string Parent
	{
		get
		{
			return _parent;
		}
	}

	public int Version
	{
		get
		{
			return _version;
		}
	}

	public int PackageVersion
	{
		get
		{
			return _packageVersion;
		}
	}

	public long Size
	{
		get
		{
			return _size;
		}
	}

	public AssetBundleData(string name, string prefix, string parent, int version, int packageVersion, long size)
	{
		_name = name;
		_prefix = prefix;
		_parent = parent;
		_version = version;
		_packageVersion = packageVersion;
		_size = size;
	}
}
