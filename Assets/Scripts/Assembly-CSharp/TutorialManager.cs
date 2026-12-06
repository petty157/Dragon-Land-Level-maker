using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
	public enum TypeTutorial
	{
		NODEMAP = 0,
		INGAME = 1
	}

	public enum Tutorials
	{
		NO_TUTORIAL = -1,
		DRAGON_UPGRADE = 0,
		DRAGON_BUY = 1,
		BOOSTER_CHEST = 2,
		BOOSTER_STORAGE = 3,
		BOOSTER_ATTACK = 4,
		FIRST_SESSION = 5,
		POTION_EXPERIENCE = 6,
		CHANGE_EPISODE = 7,
		GATCHA = 8,
		CHANGE_DRAGON_IN_GAME_EARTH = 9,
		CHANGE_DRAGON_IN_GAME_FIRE = 10,
		PLAY_NODE_MAP = 11,
		CHANGE_DRAGON_IN_GAME_EARTH_SECOND = 12,
		CHANGE_DRAGON_IN_GAME_FIRE_SECOND = 13,
		UNLOCK_GRINDING_NODE = 14,
		RECOMMENDED_LIFE = 15,
		FAST_TRACK = 16,
		FAST_TRACK_INGAME = 17,
		EVOLVE = 18,
		UNLOCK_PREMIUM_EPISODE = 19
	}

	public delegate void CallBackEndTutorial();

	private const float kDelayAppearGameCenter = 2f;

	public static bool SkipAllTutorials;

	private Dictionary<string, Type> _aStateTypes;

	private Dictionary<int, TutorialStep> _aSteps;

	private List<int> _removeTutorialById;

	private TutorialStep _currentStep;

	private bool _startTutorial;

	private static TutorialManager _instance;

	private GameObject _blockedScreen;

	private CallBackEndTutorial _callbackFirstGameCenter;

	[HideInInspector]
	public bool skipTutorialChangeDragon;

	[HideInInspector]
	public int TapsArrow;

	[HideInInspector]
	public int NodeOpened;

	private CampaignPhaseData _episodePremiumToUnlock;

	public static TutorialManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameObject("TutorialManager").AddComponent<TutorialManager>();
				UnityEngine.Object.DontDestroyOnLoad(_instance.gameObject);
			}
			return _instance;
		}
	}

	public TutorialManager()
	{
		_aSteps = new Dictionary<int, TutorialStep>();
		_aStateTypes = new Dictionary<string, Type>();
		_removeTutorialById = new List<int>();
		_aStateTypes["TutorialStepTapButton"] = typeof(TutorialStepTapButton);
		_aStateTypes["TutorialStepRemoveComplementary"] = typeof(TutorialStepRemoveComplementary);
		_aStateTypes["TutorialStepTapButtonScrollView"] = typeof(TutorialStepTapButtonScrollView);
		_aStateTypes["TutorialStepTapUpgradeDragon"] = typeof(TutorialStepTapUpgradeDragon);
		_aStateTypes["TutorialStepTapToUpgrade"] = typeof(TutorialStepTapToUpgrade);
		_aStateTypes["TutorialStepTapSkip"] = typeof(TutorialStepTapSkip);
		_aStateTypes["TutorialStepEndTutorial"] = typeof(TutorialStepEndTutorial);
		_aStateTypes["TutorialStepTapBoosterStorage"] = typeof(TutorialStepTapBoosterStorage);
		_aStateTypes["TutorialStepUseBoosterStorage"] = typeof(TutorialStepUseBoosterStorage);
		_aStateTypes["TutorialStepAttackBooster"] = typeof(TutorialStepAttackBooster);
		_aStateTypes["TutorialStepTapShop"] = typeof(TutorialStepTapShop);
		_aStateTypes["TutorialStepBuyDragon"] = typeof(TutorialStepBuyDragon);
		_aStateTypes["TutorialStepRebuildFactory"] = typeof(TutorialStepRebuildFactory);
		_aStateTypes["TutorialStepTapSidePanel"] = typeof(TutorialStepTapSidePanel);
		_aStateTypes["TutorialStepTapDailyGoal"] = typeof(TutorialStepTapDailyGoal);
		_aStateTypes["TutorialStepTapEpisodeCard"] = typeof(TutorialStepTapEpisodeCard);
		_aStateTypes["TutorialStepTapAnyEpisodeCard"] = typeof(TutorialStepTapAnyEpisodeCard);
		_aStateTypes["TutorialStepPrepareUnlockPremium"] = typeof(TutorialStepPrepareUnlockPremium);
		_aStateTypes["TutorialStepTapSkipParticleUnlockPremium"] = typeof(TutorialStepTapSkipParticleUnlockPremium);
		_aStateTypes["TutorialStepTapCampainCard"] = typeof(TutorialStepTapCampainCard);
		_aStateTypes["TutorialStepLevelComplete"] = typeof(TutorialStepLevelComplete);
		_aStateTypes["TutorialStepTapDragon"] = typeof(TutorialStepTapDragon);
		_aStateTypes["TutorialStepOpenDragon"] = typeof(TutorialStepOpenDragon);
		_aStateTypes["TutorialStepTapToUpgrade"] = typeof(TutorialStepTapToUpgrade);
		_aStateTypes["TutorialStepTapUpgradeLife"] = typeof(TutorialStepTapUpgradeLife);
		_aStateTypes["TutorialStepCloseButton"] = typeof(TutorialStepCloseButton);
		_aStateTypes["TutorialStepBackButton"] = typeof(TutorialStepBackButton);
		_aStateTypes["TutorialStepTapGetReward"] = typeof(TutorialStepTapGetReward);
		_aStateTypes["TutorialStepTapReward"] = typeof(TutorialStepTapReward);
		_aStateTypes["TutorialStepTapChangeDragon"] = typeof(TutorialStepTapChangeDragon);
		_aStateTypes["TutorialStepTapDragonInGame"] = typeof(TutorialStepTapDragonInGame);
		_aStateTypes["TutorialStepTapClimbButton"] = typeof(TutorialStepTapClimbButton);
		_aStateTypes["TutorialStepWaitEvent"] = typeof(TutorialStepWaitEvent);
		_aStateTypes["TutorialStepTapBuyShopDragon"] = typeof(TutorialStepTapBuyShopDragon);
		_aStateTypes["TutorialStepTapPlay"] = typeof(TutorialStepTapPlay);
		_aStateTypes["TutorialStepGetRecommendedBooster"] = typeof(TutorialStepGetRecommendedBooster);
		_aStateTypes["TutorialStepTapRecommendedBooster"] = typeof(TutorialStepTapRecommendedBooster);
		_aStateTypes["TutorialStepFastTrack"] = typeof(TutorialStepFastTrack);
		_aStateTypes["TutorialStepTapSkipParticleEvolve"] = typeof(TutorialStepTapSkipParticleEvolve);
	}

	public void Reload(UserState userState)
	{
		skipTutorialChangeDragon = false;
		TapsArrow = 0;
		ClearStep();
		_startTutorial = false;
		if (_blockedScreen != null)
		{
			UnityEngine.Object.Destroy(_blockedScreen);
		}
		UIController.Instance.HideTopBlockScreen();
		_removeTutorialById.Clear();
		_aSteps.Clear();
		InitTutorials(userState);
	}

	public void CancelTutorial()
	{
		_startTutorial = false;
		ClearStep();
		UIController.Instance.HideTopBlockScreen();
		DestroyTutorialScreen();
		UnityEngine.Object.Destroy(_blockedScreen);
	}

	private void ClearStep()
	{
		_currentStep = null;
	}

	private void InitTutorials(UserState userState)
	{
		for (int i = 0; i < userState.NumTutorials(); i++)
		{
			int idTutorial = userState.GetIdTutorial(i);
			if (idTutorial != -1)
			{
				TutorialStepData stepData = GameData.Instance.GetStepData(idTutorial);
				if (stepData != null && stepData.EnabledTutorial && stepData.TutorialId == stepData.RootTutorial && _aStateTypes.ContainsKey(stepData.NameClass))
				{
					_aSteps[stepData.TutorialId] = Activator.CreateInstance(_aStateTypes[stepData.NameClass], stepData) as TutorialStep;
				}
			}
		}
	}

	public bool InitTutorial(int stepID, CallBackEndTutorial callback)
	{
		if (ServiceLocator.Instance.CommandErrorFlag)
		{
			return false;
		}
		bool result = false;
		if (_currentStep != null)
		{
			ClearStep();
		}
		TutorialStepData stepData = GameData.Instance.GetStepData(stepID);
		if (stepData != null)
		{
			if (UserState.Instance.ExistTutorial(stepData.RootTutorial) || stepData.RootTutorial != stepID)
			{
				_startTutorial = true;
				ProxyPadController.Instance.PadNavigation.LockPress();
				ProxyPadController.Instance.PadNavigation.LockMovement();
				result = _startTutorial;
				CreateScreenBlocked();
				StartCoroutine(OnStartTutorial(stepData, callback));
			}
			else
			{
				SkipTutorial(stepID);
			}
		}
		return result;
	}

	public void SetSpecialCallbackAfterTutorial(CallBackEndTutorial callback)
	{
		_callbackFirstGameCenter = delegate
		{
			ThrowCallbackWithDelay(callback, 2f);
		};
	}

	public bool ExistTutorial(Tutorials idTutorial)
	{
		TutorialConfigData tutorialConfigData = GameData.Instance.GetTutorialConfigData(idTutorial);
		if (tutorialConfigData == null)
		{
			return false;
		}
		int idRootTutorial = tutorialConfigData.IdRootTutorial;
		return UserState.Instance.ExistTutorial(idRootTutorial);
	}

	public void SkipTutorial(int stepID)
	{
		TutorialStepData stepData = GameData.Instance.GetStepData(stepID);
		_removeTutorialById.Add(stepData.TutorialId);
		UserState.Instance.EndTutorial(stepData.RootTutorial);
	}

	public void CheckSkipTutorial(Tutorials tutorial)
	{
		TutorialConfigData tutorialConfigData = GameData.Instance.GetTutorialConfigData(tutorial);
		if (tutorialConfigData != null)
		{
			TutorialStepData stepData = GameData.Instance.GetStepData(tutorialConfigData.IdRootTutorial);
			if (_aSteps.ContainsKey(stepData.TutorialId))
			{
				SkipTutorial(stepData.TutorialId);
			}
			RemoveTutorials();
		}
	}

	private IEnumerator OnStartTutorial(TutorialStepData stepData, CallBackEndTutorial callback)
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.1f));
		if (stepData.WaitingTimeBeforeAppear > 0f)
		{
			yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(stepData.WaitingTimeBeforeAppear));
		}
		if (ServiceLocator.Instance.CommandErrorFlag)
		{
			CancelTutorial();
			yield break;
		}
		if ((bool)GameController.instance)
		{
			GameController.instance.ApplyTimeCounter = false;
		}
		DestroyScreenBlocked();
		ProxyPadController.Instance.PadNavigation.UnlockPress();
		ProxyPadController.Instance.PadNavigation.UnlockMovement();
		if (!_aSteps.ContainsKey(stepData.TutorialId))
		{
			_aSteps[stepData.TutorialId] = Activator.CreateInstance(_aStateTypes[stepData.NameClass], stepData) as TutorialStep;
		}
		_currentStep = _aSteps[stepData.TutorialId];
		_currentStep.SetCallback(callback);
		_removeTutorialById.Add(stepData.TutorialId);
		if (_currentStep != null)
		{
			_currentStep.OnBegin();
		}
	}

	public void ThrowEvent(TutorialStep.TypeButton typeButton = TutorialStep.TypeButton.DEFAULT)
	{
		if (_currentStep != null && _currentStep.GetTypeButton() == typeButton)
		{
			_currentStep.OnThrowEvent();
		}
	}

	public void LevelComplete()
	{
		if (_currentStep != null)
		{
			_currentStep.OnLevelCompleteEvent();
		}
	}

	private void Update()
	{
		if (_currentStep != null)
		{
			_currentStep.OnUpdate();
			if (_currentStep.isFinished())
			{
				ClearStep();
			}
		}
	}

	public void FinishTutorial()
	{
		if ((bool)GameController.instance)
		{
			GameController.instance.ApplyTimeCounter = true;
		}
		DestroyScreenBlocked();
		RemoveTutorials();
		ClearEpisodePremiumToUnlock();
		_startTutorial = false;
	}

	public bool CheckIsLoadTutorials(bool enableNodeMapGUI, Tutorials typeTutorial, CallBackEndTutorial callback = null)
	{
		if (SkipAllTutorials)
		{
			return false;
		}
		bool result = false;
		if (_aSteps != null)
		{
			foreach (KeyValuePair<int, TutorialStep> aStep in _aSteps)
			{
				if (aStep.Value != null)
				{
					if (aStep.Value.CanSkipTutorial())
					{
						SkipTutorial(aStep.Key);
					}
					else if (aStep.Value.CanBeTrigged(typeTutorial))
					{
						result = InitTutorial(aStep.Key, callback);
					}
				}
			}
			RemoveTutorials();
		}
		return result;
	}

	private void RemoveTutorials()
	{
		for (int i = 0; i < _removeTutorialById.Count; i++)
		{
			if (_aSteps.ContainsKey(_removeTutorialById[i]))
			{
				_aSteps.Remove(_removeTutorialById[i]);
			}
		}
		_removeTutorialById.Clear();
		if (CanRemoveCurrentStep())
		{
			ClearStep();
		}
	}

	private bool CanRemoveCurrentStep()
	{
		return _currentStep != null && _currentStep.GetTypeTutorial() != Tutorials.BOOSTER_STORAGE && _currentStep.GetTypeTutorial() != Tutorials.DRAGON_BUY;
	}

	public bool IsTutorialActive(Tutorials tuto = Tutorials.NO_TUTORIAL)
	{
		return (_startTutorial && tuto == Tutorials.NO_TUTORIAL) || (_startTutorial && _currentStep != null && _currentStep.GetTypeTutorial() == tuto);
	}

	public void DestroyTutorial()
	{
		ClearStep();
		_startTutorial = false;
		DestroyTutorialScreen();
		UIController.Instance.HideTopBlockScreen();
		_callbackFirstGameCenter = null;
	}

	public void DestroyTutorialScreen(bool destroyScreenBlocked = true)
	{
		UIController.Instance.UnLockBackButton();
		if (destroyScreenBlocked)
		{
			DestroyScreenBlocked();
		}
		GameObject gameObject = GameObject.Find("GUITutorialMentor");
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	public void HideMentor()
	{
		GameObject gameObject = GameObject.Find("GUITutorialMentor");
		if (gameObject != null)
		{
			gameObject.GetComponent<TutorialScreen>().HideScreenMentor();
			UIController.Instance.ShowTopBlockScreen();
		}
	}

	public Tutorials GetTypeTutorial()
	{
		if (_currentStep == null)
		{
			return Tutorials.NO_TUTORIAL;
		}
		return _currentStep.GetTypeTutorial();
	}

	public void EnableDragon(bool instantEnable)
	{
		if (instantEnable)
		{
			Enable();
		}
		else
		{
			StartCoroutine(OnEnableDragonAfterTutorial());
		}
	}

	private IEnumerator OnEnableDragonAfterTutorial()
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
		Enable();
	}

	private void Enable()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = false;
	}

	public void CreateScreenBlocked()
	{
		UIController.Instance.LockCamera(true);
		if (!_blockedScreen)
		{
			_blockedScreen = UnityEngine.Object.Instantiate(Resources.Load("BlockedScreen"), Vector3.zero, Quaternion.identity) as GameObject;
		}
		UIController.Instance.ShowTopBlockScreen();
		UIController.Instance.LockBackButton();
	}

	private void OnLevelWasLoaded(int level)
	{
		if (_callbackFirstGameCenter != null && (_currentStep == null || _currentStep.CanThrowCallback()))
		{
			_callbackFirstGameCenter();
			_callbackFirstGameCenter = null;
		}
	}

	public void ThrowCallbackWithDelay(CallBackEndTutorial callback, float time)
	{
		StartCoroutine(OnThrowCallbackWithDelay(callback, time));
	}

	private IEnumerator OnThrowCallbackWithDelay(CallBackEndTutorial callback, float time)
	{
		yield return new WaitForSeconds(time);
		if (callback != null)
		{
			callback();
		}
	}

	public Vector3 FocusCameraInTutorialFactory(string name)
	{
		GameObject gameObject = GameObject.Find(name);
		if ((bool)gameObject)
		{
			Vector3 vector = gameObject.transform.position - Camera.main.transform.position;
			float num = vector.magnitude * 0.5f;
			vector = vector.normalized;
			return vector * num + Camera.main.transform.position;
		}
		return Vector3.zero;
	}

	public void DestroyScreenBlocked()
	{
		if ((bool)_blockedScreen)
		{
			UnityEngine.Object.Destroy(_blockedScreen);
			_blockedScreen = null;
		}
	}

	public bool CanPressButton()
	{
		return !IsTutorialActive() || (_currentStep != null && _currentStep.CanPressButton());
	}

	public void WaitAndExecute(Action callback)
	{
		StartCoroutine(OnWaitAndExecute(callback));
	}

	private IEnumerator OnWaitAndExecute(Action callback)
	{
		yield return new WaitForSeconds(0.1f);
		callback();
	}

	public float GetOffsetFromUI()
	{
		return 1000f;
	}

	public TutorialScreen GetTutorialScreen()
	{
		GameObject gameObject = GameObject.Find("GUITutorialMentor");
		if (gameObject == null)
		{
			GameObject original = (GameObject)Resources.Load("Tutorial/GUITutorialMentor", typeof(GameObject));
			gameObject = UnityEngine.Object.Instantiate(original);
			gameObject.name = "GUITutorialMentor";
		}
		return gameObject.GetComponent<TutorialScreen>();
	}

	public bool IsTutorialRunningOnTopOfExternalPlatform()
	{
		int num = 1;
		if (num == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value))
		{
			return true;
		}
		return IsTutorialActive();
	}

	public CampaignPhaseData GetEpisodePremiumToUnlock()
	{
		if (_episodePremiumToUnlock == null)
		{
			_episodePremiumToUnlock = UserState.Instance.GetFirstEpisodeReadyToBuy();
		}
		return _episodePremiumToUnlock;
	}

	private void ClearEpisodePremiumToUnlock()
	{
		_episodePremiumToUnlock = null;
	}
}
