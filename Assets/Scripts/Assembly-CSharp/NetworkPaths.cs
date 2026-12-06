using UnityEngine;

public class NetworkPaths : MonoBehaviour
{
	public static NetworkPaths Instance;

	public BothPath Bot1PathNormal;

	public BothPath Bot1PathBoosters;

	public BothPath Bot2PathNormal;

	public BothPath Bot2PathBoosters;

	public BothPath Bot3PathNormal;

	public BothPath Bot3PathBoosters;

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	public BothPath GetBotPath(int id, int path)
	{
		switch (id)
		{
		case 1:
			switch (path)
			{
			case 0:
				return Bot1PathNormal;
			case 1:
				return Bot1PathBoosters;
			}
			break;
		case 2:
			switch (path)
			{
			case 0:
				return Bot2PathNormal;
			case 1:
				return Bot2PathBoosters;
			}
			break;
		case 3:
			switch (path)
			{
			case 0:
				return Bot3PathNormal;
			case 1:
				return Bot3PathBoosters;
			}
			break;
		default:
			return null;
		}
		return null;
	}
}
