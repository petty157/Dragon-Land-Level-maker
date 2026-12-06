using SocialPoint.AppEvents;
using UnityEngine;

public class PopupCloseGame : ViewController
{
	public static PopupCloseGame Create()
	{
		GameObject original = Resources.Load("Popups/PopupCloseApp") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupCloseGame component = gameObject.GetComponent<PopupCloseGame>();
		component.Init();
		return component;
	}

	public void ButtonYesClicked()
	{
		ServiceLocator.Instance.AppEvents.QuitGame();
	}

	public void ButtonNoClicked()
	{
		OnClose();
	}
}
