using SocialPoint.Base;
using UnityEngine;

public class PopupBackendInfo : ViewController
{
	public UILabel information;

	public GameObject closeButton;

	public static PopupBackendInfo Create()
	{
		GameObject original = Resources.Load("Popups/PopupBackendInfo") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupBackendInfo component = gameObject.GetComponent<PopupBackendInfo>();
		component.Init();
		return component;
	}

	public void SetInformation(Error err)
	{
		information.SetKey(err.ClientLocalize);
	}

	public override void Close()
	{
		ServiceLocator.Instance.RestartApp();
		base.Close();
	}
}
