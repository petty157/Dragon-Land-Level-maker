using UnityEngine;

public class SharedDataDragon
{
	private int _idDragonUnlocked;

	private int _idGateUnlocked;

	private int _idRecommendedItem = -1;

	private bool _hasMoveOn;

	private bool _isNotEnoughCoinsAfterTutorial;

	private bool _enabledTutorialBoosters;

	private bool _enabledTutorialChest;

	private bool _usedTutorialBoosters;

	private bool _usedTutorialChest;

	private int _upgradeTaps = 2;

	private int _idLevelBonusUnlocked = -1;

	private SHOP_KIND _shopType = SHOP_KIND.ITEMS;

	private bool _openPopupPlayOnBack;

	private NodeMapController _nMC;

	private NodeMapGUIController _nMG;

	private NodeMapPopUpController _nMPC;

	private AdminController _ad;

	private MainPaneltvOS _mAD;

	public int dragonToUpgrade;

	[HideInInspector]
	public ChestOpenStorage Chest;

	[HideInInspector]
	private bool openMultiplayerLobby;

	[HideInInspector]
	private bool _opePopupAfterEvent = true;

	[HideInInspector]
	private bool _openedPriorityPopup;

	[HideInInspector]
	public bool ShowItemsInSpecificLevel = true;

	[HideInInspector]
	public bool ShouldOpenDragonUpgradeFromInGame;

	[HideInInspector]
	public bool GoToCampaignData = true;

	[HideInInspector]
	public bool CanOpenPopUpPause = true;

	private static SharedDataDragon _sharedData;

	public bool ShouldOpenShop;

	public bool ShouldCenterDragon;

	public int CenterDragonId = -1;

	public GameResourcesManager.ResourceType CenterCrystalType = GameResourcesManager.ResourceType.NONE;

	public int GemsUsedInReviveFastTrack { get; set; }

	public static SharedDataDragon Instance
	{
		get
		{
			if (_sharedData == null)
			{
				_sharedData = new SharedDataDragon();
			}
			return _sharedData;
		}
	}

	public int IdLevelBonusUnlocked
	{
		get
		{
			return _idLevelBonusUnlocked;
		}
		set
		{
			_idLevelBonusUnlocked = value;
		}
	}

	public int NumTapsUpgrade
	{
		get
		{
			return _upgradeTaps;
		}
		set
		{
			_upgradeTaps = value;
		}
	}

	public int IdRecommendedItem
	{
		get
		{
			return _idRecommendedItem;
		}
		set
		{
			_idRecommendedItem = value;
		}
	}

	public bool IsNotEnoughCoinsAfterTutorial
	{
		get
		{
			return _isNotEnoughCoinsAfterTutorial;
		}
		set
		{
			_isNotEnoughCoinsAfterTutorial = value;
		}
	}

	public bool EnableTutorialBooster
	{
		get
		{
			return _enabledTutorialBoosters;
		}
		set
		{
			_enabledTutorialBoosters = value;
		}
	}

	public bool EnableTutorialChest
	{
		get
		{
			return _enabledTutorialChest;
		}
		set
		{
			_enabledTutorialChest = value;
		}
	}

	public bool UsedTutorialBooster
	{
		get
		{
			return _usedTutorialBoosters;
		}
		set
		{
			_usedTutorialBoosters = value;
		}
	}

	public bool UsedTutorialChest
	{
		get
		{
			return _usedTutorialChest;
		}
		set
		{
			_usedTutorialChest = value;
		}
	}

	public NodeMapGUIController nodeMapGUI
	{
		get
		{
			return _nMG;
		}
		set
		{
			_nMG = value;
		}
	}

	public NodeMapController nodeMapController
	{
		get
		{
			return _nMC;
		}
		set
		{
			_nMC = value;
		}
	}

	public AdminController adminController
	{
		get
		{
			return _ad;
		}
		set
		{
			_ad = value;
		}
	}

	public MainPaneltvOS adminControllertvOS
	{
		get
		{
			return _mAD;
		}
		set
		{
			_mAD = value;
		}
	}

	public int IdGateUnlocked
	{
		get
		{
			return _idGateUnlocked;
		}
		set
		{
			_idGateUnlocked = value;
		}
	}

	public NodeMapPopUpController nodeMapPopUpController
	{
		get
		{
			return _nMPC;
		}
		set
		{
			_nMPC = value;
		}
	}

	public int DragonUnlocked
	{
		get
		{
			return _idDragonUnlocked;
		}
		set
		{
			_idDragonUnlocked = value;
		}
	}

	public bool HasMoveOn
	{
		get
		{
			return _hasMoveOn;
		}
		set
		{
			_hasMoveOn = value;
		}
	}

	public SHOP_KIND ShopType
	{
		get
		{
			return _shopType;
		}
		set
		{
			_shopType = value;
		}
	}

	public bool OpenPopupPlayOnBack
	{
		get
		{
			return _openPopupPlayOnBack;
		}
		set
		{
			_openPopupPlayOnBack = value;
		}
	}

	public void Reset()
	{
		_hasMoveOn = false;
		_idDragonUnlocked = 0;
	}

	public void OpenMultiplayerLobby()
	{
		openMultiplayerLobby = true;
	}

	public bool IsMultiplayerLobbyOpen()
	{
		bool result = openMultiplayerLobby;
		openMultiplayerLobby = false;
		return result;
	}

	public bool CanOpenPopupAfterEvent()
	{
		return _opePopupAfterEvent;
	}

	public void OpenPopupAfterEvent(bool open)
	{
		_opePopupAfterEvent = open;
		if (!open)
		{
			OpenPriorityPopup(false);
		}
		else if (nodeMapPopUpController != null)
		{
			nodeMapPopUpController.FirstTimeEnter = false;
		}
	}

	public bool IsOpenedPriorityPopup()
	{
		return _openedPriorityPopup;
	}

	public void OpenPriorityPopup(bool open)
	{
		_openedPriorityPopup = open;
	}

	public bool CanRateApp()
	{
		UserState instance = UserState.Instance;
		GameData instance2 = GameData.Instance;
		string shortVersion = GlobalAppData.DeviceInfo.AppInfo.ShortVersion;
		double asDouble = instance2.GetGlobalByKey("show_rate_pop_up_cooldown").AsDouble;
		int timeStamp = TimeEx.GetTimeStamp();
		int asInt = instance2.GetGlobalByKey("unlock_rate_pop_up_level").AsInt;
		int asInt2 = instance2.GetGlobalByKey("plays_to_show_rate").AsInt;
		bool flag = shortVersion != instance.LastRatedVersion;
		bool flag2 = shortVersion != instance.LastUnhappyVersion;
		bool flag3 = instance.LastRateTime + asDouble < (double)timeStamp;
		bool flag4 = instance.MaxLevelReached >= asInt;
		bool flag5 = instance.SessionPlaysWon >= asInt2;
		bool flag6 = instance2.GetGlobalSettingsByKeyBool("show_rate_if_evolve_pending", false) || !instance.SomeDragonToEvolve();
		bool flag7 = instance2.GetGlobalSettingsByKeyBool("show_rate_if_buy_episode_pending", false) || !instance.SomeCampaignNeedsUnlock();
		return flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7;
	}

	public bool CanRecommendFacebookConnect()
	{
		ServiceLocator instance = ServiceLocator.Instance;
		UserState instance2 = UserState.Instance;
		GameData instance3 = GameData.Instance;
		int timeStamp = TimeEx.GetTimeStamp();
		bool asBool = instance3.GetGlobalByKey("show_facebook_connect_popup", "true").AsBool;
		int asInt = instance3.GetGlobalByKey("show_facebook_connect_popup_cooldown", "7200").AsInt;
		bool flag = !instance.HttpManager.FacebookIsConnected() && !instance2.GivenFacebookGift;
		bool flag2 = instance2.LastTimeRecommendedFacebookConnect + asInt < timeStamp;
		return asBool && flag2 && flag;
	}

	public bool CanUpgradeVersion()
	{
		return double.Parse(GlobalAppData.Version) < GameData.Instance.GetGlobalByKey("latest_client_version").AsDouble && UserState.Instance.LastUpgradeTime + GameData.Instance.GetGlobalByKey("show_upgrade_pop_up_cooldown").AsDouble < (double)TimeEx.GetTimeStamp();
	}

	public bool CanShowInboxMessageCenter()
	{
		return GameData.Instance.GetMessageData().TotalMessages() > 0;
	}

	public void CenterShopOnDragon(int dragonId)
	{
		ShopType = SHOP_KIND.DRAGONS;
		ShouldOpenShop = true;
		ShouldCenterDragon = true;
		CenterDragonId = dragonId;
	}

	public void ProcessCenterShopOnDragon()
	{
		ShouldOpenShop = false;
		ShouldCenterDragon = false;
		CenterDragonId = -1;
	}

	public void CenterShopOnCrystal(GameResourcesManager.ResourceType crystalResource)
	{
		ShopType = SHOP_KIND.CRYSTALS;
		ShouldOpenShop = true;
		CenterCrystalType = crystalResource;
	}

	public void ProcessCenterShopOnCrystal()
	{
		ShouldOpenShop = false;
	}
}
