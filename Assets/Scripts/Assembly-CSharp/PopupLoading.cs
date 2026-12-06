using UnityEngine;

public class PopupLoading : ViewController
{
	public static PopupLoading Create()
	{
		GameObject original = Resources.Load("Popups/PopupLoading") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupLoading component = gameObject.GetComponent<PopupLoading>();
		component.Init();
		return component;
	}

	public override bool CanBeClosed()
	{
		return false;
	}
}
