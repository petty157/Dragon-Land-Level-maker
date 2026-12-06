using UnityEngine;

public class PopupDownloadingFailed : ViewController
{
	public static PopupDownloadingFailed Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloadingFailed") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupDownloadingFailed component = gameObject.GetComponent<PopupDownloadingFailed>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
	}
}
