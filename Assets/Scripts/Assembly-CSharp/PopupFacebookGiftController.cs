using UnityEngine;

public class PopupFacebookGiftController : ViewController
{
	public enum Mode
	{
		Recommendation = 0,
		Thanks = 1
	}

	public UI3DDragonLoader Dragon3D;

	public FacebookGiftController fgc1;

	public FacebookGiftController fgc2;

	public UILabel titleLabel;

	public UILabel topDecriptionLabel;

	public UILabel rewardLabel;

	public GameObject facebookButton;

	public GameObject claimButton;

	private Vector2 posFor2 = new Vector2(81.7f, -81.7f);

	private Vector3 posFor3 = new Vector3(124f, 0f, -124f);

	private FacebookGift _gift;

	public static PopupFacebookGiftController Create()
	{
		GameObject original = Resources.Load("Popups/PopupFacebookGift") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupFacebookGiftController component = gameObject.GetComponent<PopupFacebookGiftController>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
	}

	public void SetRewards(FacebookGift gift)
	{
		if ((gift.r1 == null && gift.r2 != null) || (gift.r2 == null && gift.r1 != null))
		{
			fgc1.transform.localPosition = new Vector3(posFor2.x, 0f, 0f);
			Dragon3D.transform.parent.localPosition = new Vector3(posFor2.y, 0f, 0f);
		}
		else
		{
			fgc1.transform.localPosition = new Vector3(posFor3.x, 0f, 0f);
			Dragon3D.transform.parent.localPosition = new Vector3(posFor3.y, 0f, 0f);
			fgc2.transform.localPosition = new Vector3(posFor3.z, 0f, 0f);
		}
		Dragon3D.ReloadDragon(gift.dragonId, gift.skinId, "GUILevel5", 90f, 134f, false);
		fgc1.Init(gift.r1);
		fgc2.Init(gift.r2);
		_gift = gift;
	}

	public void SetMode(Mode mode)
	{
		if (_gift == null || !_gift.isValid())
		{
			return;
		}
		if (!ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled)
		{
			OnClose();
		}
		facebookButton.SetRecursiveActive(mode == Mode.Recommendation);
		claimButton.SetRecursiveActive(mode == Mode.Thanks);
		switch (mode)
		{
		case Mode.Recommendation:
			titleLabel.SetKey("tid_facebook_connect_popup_title");
			topDecriptionLabel.SetKey("tid_facebook_login_and_get");
			if (_gift.r1Name != null && _gift.r2Name != null)
			{
				rewardLabel.SetKey("tid_facebook_card_bottom_2", false, _gift.skinName, _gift.r1Name, _gift.r2Name);
			}
			else
			{
				rewardLabel.SetKey("tid_facebook_card_bottom", false, _gift.skinName, _gift.r1Name);
			}
			break;
		case Mode.Thanks:
			titleLabel.SetKey("tid_fb_login_reward");
			topDecriptionLabel.SetKey("tid_fb_login_thanks");
			rewardLabel.SetKey("tid_fb_login_this_is");
			break;
		}
	}

	public void OnConnect()
	{
		int asInt = GameData.Instance.GetGlobalByKey("facebook_block_timeout", "5").AsInt;
		if (UIController.Instance.ShowSpin("tid_fb_facebook_login", asInt, delegate
		{
			UIController.Instance.HideSpin();
		}))
		{
			EventTrackerHelper.LinkExternalPlatform("fb_connect_popup", "facebook");
			HttpConnectionManager.Instance.FacebookLogin(null, true, OnFacebookLoginResponse_Ok, OnFacebookLoginResponse_Fail);
		}
	}

	private void OnFacebookLoginResponse_Fail()
	{
		UIController.Instance.HideSpin();
		if (!(this == null))
		{
			CreateParticleInfo("tid_login_fb_canceled");
		}
	}

	private void OnFacebookLoginResponse_Ok()
	{
		UIController.Instance.HideSpin();
		if (!(this == null))
		{
			CreateParticleInfo("tid_login_fb_success");
			OnClose();
		}
	}

	private void CreateParticleInfo(string text)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("PanelParticleText"), base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.GetChild(0).GetComponentInChildren<UILabel>().SetKey(text);
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
