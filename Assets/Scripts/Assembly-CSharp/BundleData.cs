using System.Collections.Generic;

public class BundleData
{
	public string name = string.Empty;

	public List<string> includs = new List<string>();

	public List<string> dependAssets = new List<string>();

	public List<string> includeGUIDs = new List<string>();

	public List<string> dependGUIDs = new List<string>();

	public List<string> jsonDataAssetsGUIDS = new List<string>();

	public bool sceneBundle;

	public int priority;

	public string parent = string.Empty;

	public List<string> children = new List<string>();
}
