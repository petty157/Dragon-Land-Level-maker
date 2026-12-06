using UnityEngine;

public class PopUpDownloading : ViewController
{
	public enum TypePopupDownload
	{
		Level = 0,
		Nodemap = 1
	}

	private TypePopupDownload popupType;

	public GameObject ProgressBar;

	private string assetToDownload;

	private string nameAsset;

	public static PopUpDownloading Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloading") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpDownloading component = gameObject.GetComponent<PopUpDownloading>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
	}

	public void SetAssetDownloaded(string asset)
	{
		popupType = TypePopupDownload.Nodemap;
		nameAsset = asset;
		assetToDownload = DownloadManager.Instance.AddBundleSuffix(asset);
	}

	private void Update()
	{
		if (popupType == TypePopupDownload.Level)
		{
			if (ProgressBar != null && ServiceLocator.Instance != null && ServiceLocator.Instance.LoadingManager != null)
			{
				UIProgressBar pb = ProgressBar.GetComponent<UIProgressBar>();
				if (pb != null)
				{
					pb.value = Mathf.Clamp01(ServiceLocator.Instance.LoadingManager.DownloadProgress());
				}
			}
			if (ServiceLocator.Instance != null && ServiceLocator.Instance.LoadingManager != null && ServiceLocator.Instance.LoadingManager.HasCurrentDownloadSucceed())
			{
				OnClose();
				if (ServiceLocator.Instance.LoadingManager.ShowPopupPlayAfterDownload && SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapPopUpController != null)
				{
					SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlay(UserState.Instance.CurrentLevel);
				}
			}
			if (ServiceLocator.Instance != null && ServiceLocator.Instance.LoadingManager != null && ServiceLocator.Instance.LoadingManager.HasCurrentDownloadFailed())
			{
				OnClose();
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED);
			}
		}
		else
		{
			if (ProgressBar != null)
			{
				ProgressBar.GetComponent<UIProgressBar>().value = Mathf.Clamp01(DownloadManager.Instance.ProgressOfBundles(new string[1] { assetToDownload }));
			}
			if (TextureReferenceController.Instance.GetCachedTexture(nameAsset) != null)
			{
				OnClose();
			}
			if (DownloadManager.Instance.GetError(assetToDownload) != null)
			{
				OnClose();
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED);
			}
		}
	}

	public override void OnClose()
	{
		if (popupType == TypePopupDownload.Nodemap)
		{
			TextureReferenceController.Instance.RemoveCallbacks();
		}
		base.OnClose();
	}
}
