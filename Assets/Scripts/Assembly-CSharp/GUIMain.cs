using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GUIMain : MonoBehaviour
{
	private const float kAnimationTime = 0.7f;

	private const float kRemoveStatsTime = 3f;

	public static GUIMain Instance;

	public Camera MyCamera;

	public UILabel CoinCounterLabel;

	public UIButton ItemsButton;

	public UIButton ItemsPause;

	public UIWidget PassivePowerupContainer;

	public ItemsPickedVisual ItemsVisualContainer;

	public ItemsGenericPickedVisual ItemsGenericVisualContainer;

	public GameObject ContainerBaseUI;

	public GameObject ContainerCoins;

	public GameObject ContainerRace;

	public GameObject ContainerMultiplayer;

	public UILabel RaceFirstPosition;

	public UILabel RaceSecondPosition;

	public UILabel RaceMetersDistance;

	public UILabel[] InfoBooster;

	public bool NormalHeartLifeGame;

	public GUILifeDragon LifeDragon;

	public GUIEnergyDragon EnergyDragon;

	public GUILifeBoss LifeBoss;

	public UILabel CountDownHiddenRoom;

	public UILabel InfoHiddenRoom;

	public UIPanel SpriteFadePanel;

	public UISprite SpriteFade;

	public UISprite Flash;

	public UISprite blackTop;

	public UISprite blackDown;

	public DragonBookBottomSelector dragonBookSelector;

	public ContainerDragonBookSkin dragonBookController;

	public GameObject BoosterInAP;

	public GameObject BoosterOutAP;

	public UISprite PowerUpFrame;

	public UITexture PowerUpImage;

	public UILabel PowerUpLabel;

	public UILabel MultiplayerCurrentPosition;

	public UILabel MultiplayerCurrentTime;

	public UILabel CannotChangeDragonLabel;

	public UIWidget CannotChangeDragonWidget;

	public ButtonSoundOnClick ChangeDragonButtonSoundOnClick;

	public HighScoreInGameController HighsScoreWidget;

	public GameObject CoinsSpriteGO;

	public UIWidget DragonFrame;

	public UILabel LevelTimer;

	public UIWidget ContainerTimerInitial;

	public UIWidget ContainerTimerFinal;

	public BoosterInventoryController bic;

	private bool _paused;

	private IGameMode.GameModeType _gameType;

	private bool _canShowNextMessage = true;

	private bool _activatedHurryUp;

	private BoxCollider _dragonFrameCollider;

	private int _coins;

	private bool _bossActivated;

	public bool BossActivated
	{
		get
		{
			return _bossActivated;
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, PressMenu);
		Instance = null;
	}

	private void Start()
	{
		Reset();
	}

	public void Reset()
	{
		NormalHeartLifeGame = false;
		_paused = false;
		_gameType = IGameMode.GameModeType.NORMAL;
		_canShowNextMessage = true;
		_coins = 0;
		_bossActivated = false;
		ResetTimeCounter();
		if (_dragonFrameCollider == null && DragonFrame != null)
		{
			_dragonFrameCollider = DragonFrame.GetComponent<BoxCollider>();
		}
		if (CoinCounterLabel == null)
		{
			Transform t = transform.Find("ContainerCoins/CoinsCounter");
			if (t == null) t = transform.Find("Anchor-BottomLeft/ContainerCoins/CoinsCounter");
			if (t != null) CoinCounterLabel = t.GetComponent<UILabel>();
		}
		if (CoinCounterLabel != null)
		{
			CoinCounterLabel.SetText("0");
		}
		for (int i = 0; i < InfoBooster.Length; i++)
		{
			if (InfoBooster[i] != null)
			{
				InfoBooster[i].gameObject.SetActive(false);
				InfoBooster[i].alpha = 0f;
			}
		}
		ItemsButton.gameObject.SetActive(true);
		LifeDragon.gameObject.SetActive(true);
		EnergyDragon.gameObject.SetActive(true);
		ContainerCoins.SetActive(true);
		bic.gameObject.SetActive(true);
		bic.Reset();
		ContainerBaseUI.SetActive(true);
		ContainerMultiplayer.SetActive(false);
		ContainerRace.SetActive(false);
		HighsScoreWidget.gameObject.SetActive(false);
		PassivePowerupContainer.gameObject.SetActive(false);
		CannotChangeDragonWidget.gameObject.SetActive(false);
		EnableInfoHiddenRoom(false);
		EnableInfoCountDownHiddenRoom(false);
		if (_dragonFrameCollider != null)
		{
			_dragonFrameCollider.enabled = true;
		}
		ItemsVisualContainer.Reset();
		ItemsGenericVisualContainer.Reset();
		if (!GameController.instance)
		{
			return;
		}
		TutorialController tutorialController = Object.FindObjectOfType<TutorialController>();
		if ((bool)tutorialController && UserState.Instance.CurrentLevel == 1)
		{
			ItemsButton.gameObject.SetActive(false);
		}
		if (GameController.instance.GameMode != null)
		{
			_gameType = GameController.instance.GameMode.GetGameMode();
			NormalHeartLifeGame = true;
		}
		switch (_gameType)
		{
		case IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE:
			ContainerBaseUI.SetActive(false);
			ContainerMultiplayer.SetActive(true);
			break;
		case IGameMode.GameModeType.RACE:
			ContainerRace.SetActive(true);
			RaceFirstPosition.SetKey("FirstPosition");
			RaceSecondPosition.SetKey("SecondPosition");
			RaceMetersDistance.SetKey("tid_race_meters_distance", false, "0");
			break;
		case IGameMode.GameModeType.MICROLEVEL:
			if (HighsScoreWidget != null)
			{
				HighsScoreWidget.gameObject.SetActive(true);
			}
			if (_dragonFrameCollider != null)
			{
				_dragonFrameCollider.enabled = false;
			}
			LifeDragon.gameObject.SetActive(false);
			EnergyDragon.gameObject.SetActive(false);
			ContainerCoins.SetActive(false);
			bic.gameObject.SetActive(false);
			break;
		}
		_coins = 0;
		UpdateDragon(UserState.Instance.CurrentDragonID);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null && levelById.DragonRequirements != null && levelById.DragonRequirements.IsDragonRequirement())
		{
			ChangeDragonButtonSoundOnClick.Sound = ButtonSoundOnClick.ButtonSound.UICloseButton;
		}
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, PressMenu);
	}

	public void ResetTimeCounter()
	{
		ShowLevelTimer(false);
		_activatedHurryUp = false;
		LevelTimer.Clear();
		LevelTimer.color = Color.white;
		LevelTimer.transform.localScale = Vector3.one;
	}

	public void ResetFadePanel()
	{
		SpriteFadePanel.alpha = 0f;
		SpriteFade.enabled = false;
		TweenAlpha component = SpriteFadePanel.GetComponent<TweenAlpha>();
		if (component != null)
		{
			component.onFinished.Clear();
		}
	}

	public void UpdateDragon(int id)
	{
		int idDragon = 0;
		int skinId = 0;
		if (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon))
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(id);
			idDragon = dragonOwnedById.Id;
			skinId = dragonOwnedById.SelectedSkin;
		}
		dragonBookController.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(idDragon, skinId));
	}

	public void UpdateDragonSkin(SkinsDragon sd)
	{
		dragonBookController.SetSkinDragon(sd);
	}

	public void PressMenu()
	{
		if (!_paused)
		{
			Pause();
			ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, PressMenu);
			ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpPause);
		}
	}

	private void StopMovingElementsToGUI(bool stop)
	{
		GameController.instance.GameMode.HideElementsToGUI(stop);
	}

	private void PauseTweens(bool pause)
	{
		if (pause)
		{
			iTween.Pause(base.gameObject, true);
		}
		else
		{
			iTween.Resume(base.gameObject, true);
		}
	}

	public void HighScoreCoinsUpdate(int total)
	{
		HighsScoreWidget.SetCoins(total);
		HighsScoreWidget.SetCoinRemaining();
	}

	public void SetTimeLeft(float time)
	{
		MultiplayerCurrentTime.SetText(PrototypeHelper.FormatTimeMinSec(time));
	}

	public void Pause()
	{
		if (IGameController.IGCInstance != null && SharedDataDragon.Instance != null && SharedDataDragon.Instance.CanOpenPopUpPause && !_paused && !TutorialManager.Instance.IsTutorialActive() && !CanBlockedByDead(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon()))
		{
			PauseGameWithPopup(true, true, POPUP_TYPE.PAUSE);
		}
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			Pause();
		}
	}

	public void DoFlash()
	{
		Flash.gameObject.SetActive(true);
		TweenAlpha tweenAlpha = Flash.gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 0f;
		tweenAlpha.to = 1f;
		tweenAlpha.SetOnFinished(OnFadeOut);
		tweenAlpha.duration = 0.1f;
	}

	private void OnFadeOut()
	{
		Object.DestroyImmediate(Flash.GetComponent<TweenAlpha>());
		TweenAlpha tweenAlpha = Flash.gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.SetOnFinished(OnDisableFlash);
		tweenAlpha.duration = 0.1f;
	}

	private void OnDisableFlash()
	{
		Flash.gameObject.SetActive(false);
		Object.Destroy(Flash.GetComponent<TweenAlpha>());
	}

	public void EnableKinematic(bool changeParent = false)
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.LockBackButton();
		}
		GameController.instance.ApplyTimeCounter = false;
		Vector3 vector = Vector3.up * blackTop.height;
		ItemsButton.gameObject.SetActive(false);
		LevelTimer.gameObject.SetActive(false);
		blackTop.gameObject.SetActive(true);
		blackDown.gameObject.SetActive(true);
		iTween.MoveTo(blackTop.gameObject, iTween.Hash("position", -vector, "islocal", true, "time", 0.5f));
		iTween.MoveTo(blackDown.gameObject, iTween.Hash("position", vector, "islocal", true, "time", 0.5f));
		if (changeParent)
		{
			GameObject gameObject = new GameObject("DialogPanel");
			gameObject.AddComponent<UIPanel>();
			gameObject.transform.SetParent(blackTop.transform.parent.parent);
			blackTop.transform.parent.SetParent(gameObject.transform);
			blackDown.transform.parent.SetParent(gameObject.transform);
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel9"));
		}
	}

	public void DisableKinematic(bool changeParent = false)
	{
		ItemsButton.gameObject.SetActive(true);
		LevelTimer.gameObject.SetActive(!_bossActivated);
		iTween.MoveTo(blackTop.gameObject, iTween.Hash("position", Vector3.zero, "islocal", true, "time", 0.5f));
		iTween.MoveTo(blackDown.gameObject, iTween.Hash("position", Vector3.zero, "islocal", true, "time", 0.5f, "oncomplete", "DisableKinematicBars", "oncompletetarget", base.gameObject));
		if (changeParent)
		{
			Transform parent = blackTop.transform.parent.parent;
			if (parent.name.Contains("Dialog"))
			{
				blackTop.transform.parent.SetParent(parent.transform.parent);
				blackDown.transform.parent.SetParent(parent.transform.parent);
				Object.Destroy(parent.gameObject);
			}
		}
		GameController.instance.ApplyTimeCounter = !_bossActivated;
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	private void DisableKinematicBars()
	{
		blackTop.gameObject.SetActive(false);
		blackDown.gameObject.SetActive(false);
	}

	public void PauseGameWithPopup(bool pause, bool disableInputDragon, POPUP_TYPE popup = POPUP_TYPE.BASE)
	{
		_paused = pause;
		if (disableInputDragon)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInputInAction = _paused;
		}
		if (_paused)
		{
			GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick();
			StopMovingElementsToGUI(true);
			PauseTweens(true);
			if (popup != POPUP_TYPE.BASE)
			{
				UIController.Instance.Push(popup);
			}
			if (!TutorialManager.Instance.IsTutorialActive())
			{
				Time.timeScale = 0f;
				if (UIController.Instance != null)
				{
					UIController.Instance.RegisterBackButtonToUIController();
				}
			}
		}
		else
		{
			GameController.instance.JoystickControllerRef.ActivateCurrentJoystick();
			StopMovingElementsToGUI(false);
			PauseTweens(false);
			Time.timeScale = 1f;
			if (UIController.Instance != null)
			{
				UIController.Instance.RegisterBackButtonToSpecialUse(Pause);
			}
		}
		EnableGUIMain(!_paused);
	}

	private void AnimateCountDown()
	{
	}

	public void SetPassivePowerupUIEnabled(bool isEnabled)
	{
		PassivePowerupContainer.enabled = isEnabled;
		PassivePowerupContainer.gameObject.SetActive(isEnabled);
	}

	public void SetRacePosition(bool first)
	{
		if (first)
		{
			iTween.ScaleTo(RaceFirstPosition.gameObject, iTween.Hash("scale", Vector3.one, "isLocal", true, "time", 0.3f, "easetype", "easeOutCubic"));
			iTween.ScaleTo(RaceSecondPosition.gameObject, iTween.Hash("scale", Vector3.zero, "isLocal", true, "time", 0.3f, "easetype", "easeInCubic"));
		}
		else
		{
			iTween.ScaleTo(RaceSecondPosition.gameObject, iTween.Hash("scale", Vector3.one, "isLocal", true, "time", 0.3f, "easetype", "easeOutCubic"));
			iTween.ScaleTo(RaceFirstPosition.gameObject, iTween.Hash("scale", Vector3.zero, "isLocal", true, "time", 0.3f, "easetype", "easeInCubic"));
		}
	}

	public void SetRaceMetersDistance(float meters)
	{
		if (meters < 0f)
		{
			RaceMetersDistance.color = Color.red;
			RaceMetersDistance.SetKey("tid_race_meters_distance", false, "-" + PrototypeHelper.FormatValueWithPoints(Mathf.Abs(meters)));
		}
		else
		{
			RaceMetersDistance.color = Color.green;
			RaceMetersDistance.SetKey("tid_race_meters_distance", false, "+" + PrototypeHelper.FormatValueWithPoints(Mathf.Abs(meters)));
		}
	}

	public void SetTime(int time, string format, int hurryUpTime)
	{
		ActivateHurryUp(time, hurryUpTime);
		ShowCountDownSound(time);
		LevelTimer.SetKey(format, false, time.ToString());
	}

	private void ActivateHurryUp(int time, int hurryUpTime)
	{
		if (!_activatedHurryUp && time <= hurryUpTime)
		{
			_activatedHurryUp = true;
			MasterAudio.PlaySoundAndForget("LVLHurryUpJingle");
			string text = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_ingame_hurry_up"));
			ShowBoosterMessage(text);
			GameController.instance.GameMode.PlayLevelMusic();
			LevelTimer.color = ColorHelper.kDLColorYellow;
		}
	}

	public void ShowLevelTimer(bool show)
	{
		if (GameController.instance != null && GameController.instance.GameMode != null && GameController.instance.GameMode.IsTimedGame())
		{
			LevelTimer.gameObject.SetActive(show);
		}
		else
		{
			LevelTimer.gameObject.SetActive(false);
		}
	}

	private void ShowBoosterMessage(string text)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("PanelBooster")) as GameObject;
		gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UILabel component = gameObject.GetComponent<UILabel>();
		if (component != null)
		{
			component.SetText(text);
		}
	}

	private void ShowCountDownSound(int time)
	{
		int globalSettingsByKeyInt = GameData.Instance.GetGlobalSettingsByKeyInt("campaign_timed_nodes_last_seconds_timer", 10);
		if (time <= globalSettingsByKeyInt)
		{
			StartCoroutine(DLTweenHelper.ChangeScaleFromTo(LevelTimer, 0.1f, Vector3.one, Vector3.one * 1.6f));
			MasterAudio.PlaySoundAndForget("LVLCountDownTime");
		}
	}

	public void EnableGUIMain(bool enable)
	{
		ItemsButton.enabled = enable;
		ItemsPause.enabled = enable;
	}

	private void OnEnable()
	{
		ItemsButton.state = UIButtonColor.State.Normal;
		ItemsPause.state = UIButtonColor.State.Normal;
		ItemsPause.enabled = true;
		ItemsButton.enabled = true;
		ItemsButton.GetComponent<Collider>().enabled = true;
		ItemsPause.GetComponent<Collider>().enabled = true;
		ItemsPause.gameObject.SetActive(!UserState.Instance.FirstSession);
	}

	public void SetCoins(int coins)
	{
		if (CoinCounterLabel == null)
		{
			Transform t = transform.Find("ContainerCoins/CoinsCounter");
			if (t == null) t = transform.Find("Anchor-BottomLeft/ContainerCoins/CoinsCounter");
			if (t != null) CoinCounterLabel = t.GetComponent<UILabel>();
		}
		if (CoinCounterLabel != null && _coins != coins)
		{
			CoinCounterLabel.SetText(PrototypeHelper.FormatValueWithPoints(coins));
			_coins = coins;
		}
	}

	public void SetMultiplayerCurrentPowerUpEmpty()
	{
		TweenPosition.Begin(PowerUpFrame.gameObject, 0.3f, BoosterOutAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	public void SetMultiplayerCurrentPowerUp(NetworkPowerUp npu)
	{
		PowerUpLabel.SetKey(npu.GetNameLocalized());
		PowerUpImage.mainTexture = Resources.Load(npu.GetIconName()) as Texture;
		TweenPosition.Begin(PowerUpFrame.gameObject, 0.3f, BoosterInAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	public void SetMultiplayerCurrentPosition(int position)
	{
		MultiplayerCurrentPosition.SetKey(DLUtils.GetPositionString(position));
		SetPositionLabelColor(position);
	}

	private void SetPositionLabelColor(int pos)
	{
		switch (pos)
		{
		case 1:
			MultiplayerCurrentPosition.gradientTop = new Color(1f, 1f, 0f, 1f);
			MultiplayerCurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		case 2:
			MultiplayerCurrentPosition.gradientTop = new Color(1f, 1f, 1f, 1f);
			MultiplayerCurrentPosition.gradientBottom = new Color(0.5f, 0.5f, 0.5f, 1f);
			break;
		case 3:
			MultiplayerCurrentPosition.gradientTop = new Color(1f, 0.75f, 0.5f, 1f);
			MultiplayerCurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		default:
			MultiplayerCurrentPosition.gradientTop = new Color(1f, 0.5f, 0.5f, 1f);
			MultiplayerCurrentPosition.gradientBottom = new Color(1f, 0f, 0f, 1f);
			break;
		}
	}

	public void PowerUpButtonPressed()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.Attack();
	}

	public void UpdateLabelInfoHiddenRoom(string text)
	{
		InfoHiddenRoom.SetText(text);
	}

	public void UpdateCountDownHiddenRoom(string text)
	{
		CountDownHiddenRoom.SetText(text);
	}

	public void EnableInfoHiddenRoom(bool enabled)
	{
		InfoHiddenRoom.gameObject.SetActive(enabled);
	}

	public void EnableInfoCountDownHiddenRoom(bool enabled)
	{
		CountDownHiddenRoom.gameObject.SetActive(enabled);
	}

	public void UpdateAlphaLabelHiddenRoom(float alpha)
	{
		InfoHiddenRoom.alpha = alpha;
	}

	public void ActivateBoss(IEnemy boss, string bossPortraitName)
	{
		if (!_bossActivated)
		{
			_bossActivated = true;
			ContainerCoins.gameObject.SetActive(false);
			LevelTimer.gameObject.SetActive(false);
			LifeBoss.BossPortraitName = ResourcesFolderPathHelper.GetFullPath(bossPortraitName, ResourcesFolderPathHelper.ENEMY_ICONS_BOSSES);
			LifeBoss.gameObject.SetActive(true);
			LifeBoss.SetBossEnemy(boss);
			StartCoroutine(SetBossMusic());
		}
		LifeBoss.Reload();
	}

	public void RecommendBooster(ItemData iData)
	{
		bic.SetRecommendedBooster(iData);
	}

	public void RemoveRecommendBooster(ItemData iData)
	{
		bic.HideRecommendedBooster(iData);
	}

	public void SetMicroChallengeScore(int score)
	{
		if (CoinCounterLabel == null)
		{
			Transform t = transform.Find("ContainerCoins/CoinsCounter");
			if (t == null) t = transform.Find("Anchor-BottomLeft/ContainerCoins/CoinsCounter");
			if (t != null) CoinCounterLabel = t.GetComponent<UILabel>();
		}
		if (CoinCounterLabel != null)
		{
			CoinCounterLabel.text = score.ToString();
		}
	}

	private IEnumerator SetBossMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("BossPlaylist");
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		GameController.instance.IsBossMusic = true;
	}

	private void ShowGUIMessage()
	{
		CannotChangeDragonWidget.alpha = 1f;
		CannotChangeDragonWidget.gameObject.SetActive(true);
		TweenAlpha tweenAlpha = TweenAlpha.Begin(CannotChangeDragonWidget.gameObject, 0.2f, 0f);
		tweenAlpha.delay = 1.5f;
		tweenAlpha.SetOnFinished(CanShowMessage);
	}

	private void CanShowMessage()
	{
		_canShowNextMessage = true;
		CannotChangeDragonWidget.gameObject.SetActive(false);
	}

	private void ShowGenericMessage(GUIMessageTypes type, string message)
	{
		if (_canShowNextMessage)
		{
			_canShowNextMessage = false;
			switch (type)
			{
			case GUIMessageTypes.NORMAL:
				CannotChangeDragonLabel.gradientTop = ColorHelper.kDLColorYellow;
				CannotChangeDragonLabel.gradientBottom = ColorHelper.kDLColorDarkYellow;
				break;
			case GUIMessageTypes.WARNING:
				CannotChangeDragonLabel.gradientTop = ColorHelper.kDLColorLightRed;
				CannotChangeDragonLabel.gradientBottom = Color.red;
				break;
			}
			CannotChangeDragonLabel.SetText(message);
			ShowGUIMessage();
		}
	}

	private bool CanBlockedByDead(DragonCharacterController dcc)
	{
		SafePositionDragon dragonSafePositionController = dcc.DragonSafePositionController;
		return dragonSafePositionController != null && dragonSafePositionController.IsInWater;
	}

	private void ShowMessageDragon(int dragonId)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		string message = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_level_dragon_mandatory_change_dragon"), ServiceLocator.Instance.LocalizationManager.GetWord(dragonById.Name));
		ShowGenericMessage(GUIMessageTypes.NORMAL, message);
	}

	public void OnDragonsButtonClicked()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (CanBlockedByDead(dragon))
		{
			return;
		}
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.FreeLevelActive && dragon.GetLifePlayer().GetHP()>0)
        {
            PauseGameWithPopup(true,true);dragonBookSelector.Open();
            dragonBookSelector.deactivateCallback=delegate {PauseGameWithPopup(false,true);};return;
        }
#endif

		if (UserState.Instance.CurrentLevel != -1)
		{
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			int idDragon = 0;
			if (OverrideDragonHelper.NeedOverrideDragon(levelById.Id, ref idDragon))
			{
				ShowMessageDragon(idDragon);
				return;
			}
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(levelById.DragonRequirements.IdDragon);
			bool flag = dragonOwnedById != null;
			if (levelById.DragonRequirements.IsDragonRequirement() && flag)
			{
				ShowMessageDragon(levelById.DragonRequirements.IdDragon);
			}
			else if (dragon.GetLifePlayer().GetHP() > 0)
			{
				PauseGameWithPopup(true, true);
				dragonBookSelector.Open();
				dragonBookSelector.deactivateCallback = delegate
				{
					PauseGameWithPopup(false, true);
				};
			}
		}
		else if (dragon.GetLifePlayer().GetHP() > 0)
		{
			PauseGameWithPopup(true, true);
			dragonBookSelector.Open();
			dragonBookSelector.deactivateCallback = delegate
			{
				PauseGameWithPopup(false, true);
			};
		}
	}
}
