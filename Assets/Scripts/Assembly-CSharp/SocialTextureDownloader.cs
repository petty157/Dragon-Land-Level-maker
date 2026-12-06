using UnityEngine;

public class SocialTextureDownloader : MonoBehaviour
{
	public UITexture thumbnail;

	public GameObject loadingObject;

	public void DownloadThumbnail(ulong id, string provider)
	{
		loadingObject.SetActive(true);
	}

	private void OnFinishDownload()
	{
		loadingObject.SetActive(false);
	}
}
