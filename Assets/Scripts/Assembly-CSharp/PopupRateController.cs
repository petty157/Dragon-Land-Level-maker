using UnityEngine;

public class PopupRateController : ViewController
{
	public enum Mode
	{
		Null = 0,
		Normal = 1,
		HavingFun = 2
	}

	public enum State
	{
		Rate = 0,
		Support = 1,
		Question = 2
	}

	private Mode _mode;

	private State _state;

	public UITexture happyDragonBodyUITexture;

	public UITexture happyDragonHandUITexture;

	public UITexture supportDragonUITexture;

	public UILabel supportLabel;

	public UILabel havingFunLabel;

	public UILabel rateHeaderLabel;

	public UILabel supportHeaderLabel;

	public GameObject yesButton;

	public GameObject noButton;

	public GameObject rateButton;

	public GameObject supportButton;

	private string _trackCloseAction = "PopupClose";

	private string _trackHavingFunAction = "Unknown";

	public static PopupRateController Create()
	{
		GameObject original = Resources.Load("Popups/PopupRate") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupRateController component = gameObject.GetComponent<PopupRateController>();
		component.Init();
		return component;
	}

	public void SetMode(Mode mode)
	{
		switch (mode)
		{
		case Mode.Normal:
			setState(State.Rate);
			UserState.Instance.RateApp("PopupOpen", false, false);
			break;
		case Mode.HavingFun:
			setState(State.Question);
			break;
		}
		_mode = mode;
	}

	public void setState(State state)
	{
		bool flag = state == State.Support;
		bool active = state == State.Rate;
		bool active2 = state == State.Question;
		rateButton.SetRecursiveActive(active);
		supportButton.SetRecursiveActive(flag);
		yesButton.SetRecursiveActive(active2);
		noButton.SetRecursiveActive(active2);
		tryLoadMainTexture(!flag, ref happyDragonBodyUITexture, "ds_fire_dragon_upgrade_popup");
		tryLoadMainTexture(!flag, ref happyDragonHandUITexture, "gr-hand");
		tryLoadMainTexture(flag, ref supportDragonUITexture, "dl_oops_dragon");
		happyDragonBodyUITexture.gameObject.SetRecursiveActive(!flag);
		havingFunLabel.gameObject.SetRecursiveActive(!flag);
		rateHeaderLabel.gameObject.SetRecursiveActive(!flag);
		supportDragonUITexture.gameObject.SetRecursiveActive(flag);
		supportLabel.gameObject.SetRecursiveActive(flag);
		supportHeaderLabel.gameObject.SetRecursiveActive(flag);
		_state = state;
	}

	public void OnRate()
	{
		DLUtils.LaunchAppStore(GlobalAppData.VersionURL);
		switch (_mode)
		{
		case Mode.Normal:
			UserState.Instance.RateApp("OpenPlatformStore", true, true);
			break;
		case Mode.HavingFun:
			_trackCloseAction = "Rate";
			UserState.Instance.OnPlayerHavingFunAndRated();
			break;
		}
		OnClose();
	}

	public void RateLater()
	{
		if (_mode == Mode.Normal)
		{
			UserState.Instance.RateApp("PopupClose", true, false);
		}
		OnClose();
	}

	public void OnSupport()
	{
		_trackCloseAction = "Support";
		OnClose();
	}

	public override void OnClose()
	{
		SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		if (NodemapScenesController.Instance != null && !NodemapScenesController.Instance.commonElementsObj.settings.isActive)
		{
			tryUnloadMainTexture(ref happyDragonBodyUITexture);
			tryUnloadMainTexture(ref happyDragonHandUITexture);
			tryUnloadMainTexture(ref supportDragonUITexture);
		}
		if (_mode == Mode.HavingFun)
		{
			if (_state == State.Support)
			{
				UserState.Instance.OnPlayerNotHavingFun();
			}
			EventTrackerHelper.HavingFun(_trackHavingFunAction, _trackCloseAction);
		}
		UserState.Instance.OnRatePopupShown();
		base.OnClose();
	}

	public void OnYes()
	{
		setState(State.Rate);
		_trackHavingFunAction = "Yes";
	}

	public void OnNo()
	{
		setState(State.Support);
		_trackHavingFunAction = "No";
	}

	private void tryLoadMainTexture(bool load, ref UITexture uiTexture, string texturePath)
	{
		if (load && !(uiTexture.mainTexture != null))
		{
			uiTexture.mainTexture = Resources.Load(texturePath) as Texture;
		}
	}

	private void tryUnloadMainTexture(ref UITexture uiTexture)
	{
		if (uiTexture != null)
		{
			Resources.UnloadAsset(uiTexture.mainTexture);
			uiTexture.mainTexture = null;
		}
	}
}
