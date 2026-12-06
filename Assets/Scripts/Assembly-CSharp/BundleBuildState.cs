public class BundleBuildState
{
	public string bundleName = string.Empty;

	public int version = -1;

	public uint crc;

	public long size = -1L;

	public long changeTime = -1L;

	public string[] lastBuildDependencies;

	public int platform = -1;

	public int androidSubTarget = -1;

	public bool PackageContainsLocalFile
	{
		get
		{
			return version.Equals(-1);
		}
	}
}
