using UnityEngine;

public class PopupDragonDownloading : ViewController
{
	public static PopupDragonDownloading Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloadingDragon") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupDragonDownloading component = gameObject.GetComponent<PopupDragonDownloading>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
	}
}
