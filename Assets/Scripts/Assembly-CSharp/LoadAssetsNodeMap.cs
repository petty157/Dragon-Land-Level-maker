using UnityEngine;

public class LoadAssetsNodeMap : MonoBehaviour
{
	public UISprite pathToUnload;

	public UITexture nodeMapToUnload;

	public string EpisodeName;

	private void Awake()
	{
		if (EpisodeName != string.Empty)
		{
			nodeMapToUnload.mainTexture = Resources.Load(EpisodeName) as Texture;
		}
	}

	private void OnDestroy()
	{
		if (nodeMapToUnload != null && EpisodeName == string.Empty)
		{
			Resources.UnloadAsset(nodeMapToUnload.mainTexture);
		}
	}

	private void OnDisable()
	{
		Resources.UnloadAsset(pathToUnload.atlas.texture);
	}
}
