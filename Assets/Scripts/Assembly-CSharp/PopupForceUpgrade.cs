using SocialPoint.Attributes;
using UnityEngine;

public class PopupForceUpgrade : ViewController
{
	public GameObject closeButton;

	public UILabel title;

	public UILabel label;

	public UILabel labelGetReward;

	public GameObject dragonLeft;

	public GameObject dragonRigth;

	public GameObject getReward;

	public UILabel gemsLabel;

	public UITexture gemsSprite;

	public UILabel userIdLabel;

	private string _iosInferior;

	private string _iosSuperior;

	private bool _upgrade;

	public static PopupForceUpgrade Create()
	{
		GameObject original = Resources.Load("Popups/PopupForceUpgrade") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupForceUpgrade component = gameObject.GetComponent<PopupForceUpgrade>();
		component.Init();
		return component;
	}

	public override bool CanBeClosed()
	{
		return closeButton.activeSelf;
	}

	public override void Init()
	{
		base.Init();
		EventTrackerHelper.UpdateApp("PopupOpen", HttpConnectionManager.Instance.ForceUpgradeNeeded);
	}

	public void SetUpgrade(bool force, string userId, Attr data = null)
	{
		PayMethod payMethod = PayMethod.NONE;
		int value = 0;
		Texture mainTexture = null;
		if (data != null)
		{
			int num = data.AsDic.Get("user_data").AsDic.Get("reward").AsDic.Get("g").AsValue.ToInt();
			int num2 = data.AsDic.Get("user_data").AsDic.Get("reward").AsDic.Get("c").AsValue.ToInt();
			if (num2 > 0)
			{
				payMethod = PayMethod.GEMS;
				value = num2;
				mainTexture = (Texture)Resources.Load("ic_gem3d");
			}
			else if (num > 0)
			{
				payMethod = PayMethod.COINS;
				value = num;
				mainTexture = Resources.Load("ic-coins-daily") as Texture2D;
			}
		}
		title.SetKey("tid_force_upgrade_title");
		label.SetKey("tid_force_upgrade_desc");
		userIdLabel.SetKey("tid_app_user_id", false, userId);
		closeButton.SetActive(!force);
		Apk03SettingsRuntime.ApplyIntegrityUpgradeMessage(this);
		if (force && payMethod != PayMethod.NONE)
		{
			getReward.SetActive(true);
			gemsSprite.mainTexture = mainTexture;
			labelGetReward.SetKey("tid_force_upgrade_getFree");
			gemsLabel.SetText("x" + PrototypeHelper.FormatValueWithPoints(value));
		}
	}

	public void SetUpgradeLevel()
	{
		dragonLeft.SetActive(false);
		dragonRigth.SetActive(false);
		getReward.SetActive(true);
	}

	public void RateNow()
	{
		_upgrade = true;
		EventTrackerHelper.UpdateApp("OpenPlatformStore", HttpConnectionManager.Instance.ForceUpgradeNeeded);
		if (HttpConnectionManager.Instance.ForceUpgradeNeeded)
		{
			DLUtils.LaunchAppStore(GlobalAppData.VersionURL);
			return;
		}
		DLUtils.LaunchAppStore(GlobalAppData.VersionURL);
		OnClose();
	}

	public override void OnClose()
	{
		if (!_upgrade)
		{
			EventTrackerHelper.UpdateApp("PopupClose", HttpConnectionManager.Instance.ForceUpgradeNeeded);
		}
		UserState.Instance.UpgradeAppTime();
		SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		ServiceLocator.Instance.HttpManager.RecommendUpgradeNeeded = false;
		base.OnClose();
	}
}
