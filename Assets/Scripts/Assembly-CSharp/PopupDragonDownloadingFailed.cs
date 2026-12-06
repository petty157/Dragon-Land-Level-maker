using UnityEngine;

public class PopupDragonDownloadingFailed : ViewController
{
	public static PopupDragonDownloadingFailed Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloadingDragonFailed") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupDragonDownloadingFailed component = gameObject.GetComponent<PopupDragonDownloadingFailed>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
	}
}
