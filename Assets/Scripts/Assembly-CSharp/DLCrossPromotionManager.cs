using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.CrossPromotion;
using SocialPoint.Events;
using SocialPoint.Network;
using UnityEngine;

public class DLCrossPromotionManager : CrossPromotionManager
{
	private bool _firstTime = true;

	private int MinLevelRequired
	{
		get
		{
			return GameData.Instance.GetGlobalSettingsByKeyInt("minimum_node_cross_promo", 4);
		}
	}

	public DLCrossPromotionManager(MonoBehaviour mono, IAppEvents appEvent, IEventTracker eventTracker)
		: base(mono)
	{
		base.AppEvents = appEvent;
		TrackSystemEvent = eventTracker.TrackSystemEvent;
		TrackUrgentSystemEvent = eventTracker.TrackUrgentSystemEvent;
		CreateIcon = CreateButtonCrossPromo;
		CreatePopup = CreatePopupCrossPromo;
	}

	public void ParseCrossPromo(Attr data)
	{
		AttrDic asDic = data.AsDic;
		if (asDic.ContainsKey("xpromo"))
		{
			Init(asDic.Get("xpromo").AsDic);
		}
	}

	private bool CanOpenPopupCrossPromo()
	{
		if (IGameController.IGCInstance != null)
		{
			return false;
		}
		if (Object.FindObjectOfType<GUIStart>() != null)
		{
			return false;
		}
		if (NodemapScenesController.Instance != null && NodemapScenesController.Instance.DragonUpgradeIsValid && NodemapScenesController.Instance.DragonUpgradeScreenUI.isActiveAndEnabled)
		{
			return false;
		}
		if (NodemapScenesController.Instance != null && NodemapScenesController.Instance.ShopIsValid && NodemapScenesController.Instance.ShopFullScreenUI.isActiveAndEnabled)
		{
			return false;
		}
		if (NodemapScenesController.Instance != null && NodemapScenesController.Instance.GachaIsValid && NodemapScenesController.Instance.GachaFullScreenUI.isActiveAndEnabled)
		{
			return false;
		}
		return true;
	}

	public void StartCrossPromo()
	{
		if (_firstTime)
		{
			_firstTime = false;
			GlobalData globalByKey = GameData.Instance.GetGlobalByKey("minimum_node_cross_promo");
			if (globalByKey != null && UserState.Instance.LevelHasBeenCompleted(globalByKey.AsInt) && !TutorialManager.Instance.IsTutorialActive())
			{
				Start();
			}
		}
	}

	public void CreatePopupCrossPromo()
	{
		UIController.Instance.Push(POPUP_TYPE.CROSS_PROMO);
	}

	public bool ShowCrossPromo()
	{
		if (!GameData.IsValid || !UserState.IsValid)
		{
			return false;
		}
		return UserState.Instance.LevelHasBeenCompleted(MinLevelRequired) && CanShowIcon();
	}

	public override bool CanOpenPopup()
	{
		return base.CanOpenPopup() && UserState.Instance.LevelHasBeenCompleted(MinLevelRequired);
	}

	public void CreateButtonCrossPromo()
	{
		if (CanShowIcon())
		{
			InitScreenUIController initScreenUIController = Object.FindObjectOfType<InitScreenUIController>();
			if (initScreenUIController != null)
			{
				initScreenUIController.ReloadInitScreen();
			}
			NodeMapGUIController nodeMapGUIController = Object.FindObjectOfType<NodeMapGUIController>();
			if (nodeMapGUIController != null && nodeMapGUIController.CrossPromoButtonContainer.GetComponentInChildren<ICrossPromoButtonController>() == null)
			{
				ICrossPromoButtonController.Create(this, nodeMapGUIController.CrossPromoButtonContainer.transform, true);
				nodeMapGUIController.ShowVideoAdsButtonButton(true);
			}
			GUIMicroChallenge gUIMicroChallenge = Object.FindObjectOfType<GUIMicroChallenge>();
			if (gUIMicroChallenge != null && gUIMicroChallenge.CrossPromoButtonContainer.GetComponentInChildren<ICrossPromoButtonController>() == null)
			{
				ICrossPromoButtonController.Create(this, gUIMicroChallenge.CrossPromoButtonContainer.transform, true);
			}
		}
	}

	public void OnLoginHttpRequest(HttpRequest request)
	{
		if (!request.HasParam("apps_installed"))
		{
			string value = InstalledApps();
			request.AddParam("apps_installed", value);
		}
		if (!request.HasParam("apps_checked"))
		{
			string value2 = CheckedApps();
			request.AddParam("apps_checked", value2);
		}
	}
}
