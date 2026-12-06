using UnityEngine;

public class PopUpEffectCustomerSupport : ViewController
{
	public UILabel UserId;

	public UISprite HeaderCloseSprite;

	public UISprite HeaderNoCloseSprite;

	private bool _closePopup;

	public static PopUpEffectCustomerSupport Create()
	{
		GameObject original = Resources.Load("Popups/PopUpContactCustomer") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectCustomerSupport component = gameObject.GetComponent<PopUpEffectCustomerSupport>();
		component.Init();
		return component;
	}

	public override bool CanBeClosed()
	{
		return _closePopup;
	}

	public void SetInfo(string userId, bool closePopup)
	{
		_closePopup = closePopup;
		UserId.SetKey("tid_app_user_id", false, userId);
		HeaderCloseSprite.gameObject.SetActive(closePopup);
		HeaderNoCloseSprite.gameObject.SetActive(!closePopup);
	}

	public void OpenCustomerSupportLink()
	{
	}
}
