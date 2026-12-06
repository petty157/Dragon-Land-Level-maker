using UnityEngine;

public class PopupCoppaController : ViewController
{
	private const string kCoppaAgeText = "tid_coppa_age_popup_age";

	[SerializeField]
	private UILabel yearsOldLabel;

	[SerializeField]
	private UIButton closeButton;

	[SerializeField]
	private UIButton acceptButton;

	[SerializeField]
	private UISlider slider;

	private int _age;

	public static PopupCoppaController Create()
	{
		GameObject original = Resources.Load("Popups/PopupCoppa") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupCoppaController component = gameObject.GetComponent<PopupCoppaController>();
		component.Init();
		return component;
	}

	private void Awake()
	{
		EventDelegate.Add(slider.onChange, OnSliderValueChanged);
	}

	public void setSkippable(bool isPopupSkippable)
	{
		closeButton.SetState((!isPopupSkippable) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal, true);
		closeButton.GetComponent<Collider>().enabled = isPopupSkippable;
		UIController.Instance.LockBackButton();
	}

	public void OnSliderValueChanged()
	{
		_age = (int)(slider.value * 100f);
		yearsOldLabel.SetKey("tid_coppa_age_popup_age", false, (_age != 100) ? _age.ToString() : "100+");
		acceptButton.SetState((_age == 0) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal, true);
		acceptButton.GetComponent<Collider>().enabled = _age != 0;
	}

	public void OnPrivacyPolicy()
	{
		string asString = GameData.Instance.GetGlobalByKey("privacy_policy_url", "https://www.take2games.com/privacy/").AsString;
		Application.OpenURL(asString);
	}

	public void OnTermsOfService()
	{
		string asString = GameData.Instance.GetGlobalByKey("terms_of_service_url", "https://www.take2games.com/legal/").AsString;
		Application.OpenURL(asString);
	}

	public void OnUserAgreement()
	{
		string asString = GameData.Instance.GetGlobalByKey("user_agreement_url", "https://www.take2games.com/eula/").AsString;
		Application.OpenURL(asString);
	}

	public void OnAccept()
	{
		ServiceLocator.Instance.UserAgreementService.AcceptUserAgreement(_age, delegate
		{
			OnClose();
			UIController.Instance.UnLockBackButton();
			ServiceLocator.Instance.RestartApp();
		});
	}
}
