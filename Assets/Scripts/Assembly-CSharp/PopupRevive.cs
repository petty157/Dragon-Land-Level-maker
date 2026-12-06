using System;
using UnityEngine;

public class PopupRevive : ViewController
{
	private float _maxTimeToRevive = 5f;

	private float _timeToRevive;

	private bool _end;

	private bool _paused;

	private Action _callbackEnd;

	private Action _callbackActionContinue;

	private int _gemsRevive = 5;

	private int heightWithShare = 318;

	public UILabel labelGemsUserState;

	public UILabel labelGems;

	public UITexture radialSprite;

	public UIWidget containerClose;

	public UIWidget backSprite;

	public GameObject shareElements;

	public static PopupRevive Create()
	{
		GameObject original = Resources.Load("Popups/PopUpRevive") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopupRevive component = gameObject.GetComponent<PopupRevive>();
		component.Init();
		return component;
	}

	public override bool CanBeClosed()
	{
		return false;
	}

	public override void Init()
	{
		base.Init();
		bool flag = GameData.Instance.GetViralityGlobalByKey("enable_share_reward_fasttrack", "false").AsBool && UserState.Instance.MicroSeriesReviveShareAvailable && GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES;
		shareElements.SetActive(flag);
		if (flag)
		{
			backSprite.height = heightWithShare;
		}
	}

	private void SetGemsInLevel(int gems)
	{
		if (IGameController.IGCInstance.IsMicroLevel())
		{
			SharedDataDragon.Instance.GemsUsedInReviveFastTrack = gems;
		}
		else
		{
			IGameController.IGCInstance.ReviveGems = gems;
		}
	}

	private int GetGemsInLevel()
	{
		if (IGameController.IGCInstance.IsMicroLevel())
		{
			return SharedDataDragon.Instance.GemsUsedInReviveFastTrack;
		}
		return IGameController.IGCInstance.ReviveGems;
	}

	private void OnEnable()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = false;
		IGameController.IGCInstance.JoystickControllerRef.DeactivateCurrentJoystick(true);
		if (GameData.Instance.GetGlobalSettingsByKeyBool("show_close_button_revive_popup", false))
		{
			containerClose.gameObject.SetActive(true);
		}
		UIController.Instance.RegisterBackButtonToUIController();
		UIController.Instance.ShowBlockScreen(false);
		int gemsRevive = (int)GameData.Instance.GetGlobalSettingsByKey("revive_in_gems", _gemsRevive);
		if (GetGemsInLevel() == 0)
		{
			_gemsRevive = gemsRevive;
			SetGemsInLevel(_gemsRevive);
		}
		else
		{
			_gemsRevive = GetGemsInLevel();
		}
		_maxTimeToRevive = GameData.Instance.GetGlobalSettingsByKey("max_time_revive", _maxTimeToRevive);
		labelGems.SetText(PrototypeHelper.FormatValueWithPoints(_gemsRevive));
		labelGemsUserState.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems));
		_timeToRevive = 0f;
	}

	private void Start()
	{
		if (!InAppPurchaseHelper.IAPLoaded() && _gemsRevive > UserState.Instance.Gems)
		{
			EndCounter();
		}
	}

	public void SetCallbacks(Action callbackActionTimer, Action callbackPressContinue)
	{
		_callbackEnd = callbackActionTimer;
		_callbackActionContinue = callbackPressContinue;
	}

	public void Pause(bool enable)
	{
		_paused = enable;
	}

	private void Update()
	{
		if (!_end && !_paused)
		{
			_timeToRevive += Time.deltaTime;
			radialSprite.fillAmount = 1f - _timeToRevive / _maxTimeToRevive;
			if (_timeToRevive >= _maxTimeToRevive)
			{
				_end = true;
				EndCounter();
			}
		}
	}

	public void ShareRevive()
	{
		_paused = true;
		int num = UserState.Instance.MicroSeriesMaxCoinsPerSession + UserState.Instance.GetCurrentMicroSerie().CoinsCollected + GameController.instance.GetCoins();
		int num2 = UserState.Instance.MicroSeriesMaxCoins;
		bool flag = num > num2;
		if (flag)
		{
			num2 = num;
		}
		GUIMicroChallenge.Instance.ShareScreenShot(OnShareReviveFinished, OnShareFailReviveFinished, num, num2, flag);
	}

	private void OnShareFailReviveFinished()
	{
		_paused = false;
	}

	private void OnShareReviveFinished()
	{
		_paused = false;
		_end = true;
		UserState.Instance.MicroSeriesReviveShareAvailable = false;
		UserState.Instance.SaveState(true);
		OnContinue(false);
	}

	private void EndCounter()
	{
		if (_callbackEnd != null)
		{
			_callbackEnd();
		}
		OnClose();
	}

	private void OnContinue(bool removeGems)
	{
		IGameController.IGCInstance.JoystickControllerRef.ActivateCurrentJoystick(true);
		int checkpoint = 0;
		FunnelController funnelController = UnityEngine.Object.FindObjectOfType<FunnelController>();
		if ((bool)funnelController)
		{
			checkpoint = funnelController.FunnelCheckpointRaw;
		}
		if (removeGems)
		{
			UserState.Instance.Revive(checkpoint, _gemsRevive);
			int num = (int)GameData.Instance.GetGlobalSettingsByKey("multiply_revive_gems", _gemsRevive);
			SetGemsInLevel(GetGemsInLevel() * num);
		}
		if (_callbackActionContinue != null)
		{
			_callbackActionContinue();
		}
		else if (_callbackEnd != null)
		{
			_callbackEnd();
		}
		if (GUIMain.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(GUIMain.Instance.Pause);
		}
		OnClose();
	}

	public void OnPressContinue()
	{
		if (_gemsRevive <= UserState.Instance.Gems)
		{
			_end = true;
			OnContinue(true);
		}
		else if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.REVIVE))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
			PopupFlashOffer.Instance.GemsMissing = _gemsRevive - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.REVIVE;
		}
		else if (InAppPurchaseHelper.IAPLoaded())
		{
			UIController.Instance.Push(POPUP_TYPE.INGAME_SHOP);
		}
	}

	public override void OnClose()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = true;
		if (!_end && _callbackEnd != null)
		{
			_callbackEnd();
		}
		base.OnClose();
	}
}
