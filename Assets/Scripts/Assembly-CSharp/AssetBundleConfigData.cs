public class AssetBundleConfigData
{
	private string _staticsIntUrl;

	private string _staticsProdIosUrl;

	private string _staticsProdAndroidUrl;

	private int _expirationDelay;

	public string StaticsIntUrl
	{
		get
		{
			return _staticsIntUrl;
		}
	}

	public string StaticsProdIosUrl
	{
		get
		{
			return _staticsProdIosUrl;
		}
	}

	public string StaticsProdAndroidUrl
	{
		get
		{
			return _staticsProdAndroidUrl;
		}
	}

	public int ExpirationDelay
	{
		get
		{
			return _expirationDelay;
		}
	}

	public AssetBundleConfigData(string staticsIntUrl, string staticsProdIosUrl, string staticsProdAndroidUrl, int expirationDelay)
	{
		_staticsIntUrl = staticsIntUrl;
		_staticsProdIosUrl = staticsProdIosUrl;
		_staticsProdAndroidUrl = staticsProdAndroidUrl;
		_expirationDelay = expirationDelay;
	}
}
