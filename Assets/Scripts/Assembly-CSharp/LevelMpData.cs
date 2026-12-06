public class LevelMpData
{
	private int _id;

	private string _sceneName;

	private string _thumbnail;

	public int Id
	{
		get
		{
			return _id;
		}
	}

	public string SceneName
	{
		get
		{
			return _sceneName;
		}
	}

	public string Thumbnail
	{
		get
		{
			return _thumbnail;
		}
	}

	public int MinLevelRequirement { get; private set; }

	public int MaxLevelRequirement { get; private set; }

	public int DownloadPriority { get; private set; }

	public bool Available { get; private set; }

	public bool AlwaysDownload { get; private set; }

	public MPCategory[] Categories { get; private set; }

	public LevelMpData(int id, string sceneName, string thumbnail, int minLevelReq, int maxLevelReq, int downloadPriority, bool available, bool alwaysDownload, MPCategory[] categories)
	{
		_id = id;
		_sceneName = sceneName;
		_thumbnail = thumbnail;
		MinLevelRequirement = minLevelReq;
		MaxLevelRequirement = maxLevelReq;
		DownloadPriority = downloadPriority;
		Available = available;
		Categories = categories;
		AlwaysDownload = alwaysDownload;
	}
}
