using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class LoadIntroduction : DialogBossController
{
	public BossIntroduction Boss;

	public MovementEndIntro mEI;

	public int LettersDefaultValue = 10;

	public float DelayByLetter = 0.006f;

	public float DelayStartDialog3D = 1f;

	public float DelayStartDialog = 1f;

	public float DelayAppearBoss = 0.5f;

	public float DelayCleanFirstText = 2f;

	public float DelayCleanSecondText = 2f;

	public float DelayCleanThirdText = 2f;

	public float TimeBetweenDialog = 2f;

	public float TimeBeforeAppearSkip = 5f;

	public float DelayCleanTextBoss = 2f;

	public float TimeShake = 0.5f;

	public float DelayBeforeDisappearDragons = 2f;

	public float DelayBetweenExclamationAndDialog = 2f;

	public float DelayBetweenCagesAndDialog = 2f;

	public float DelayBetweenStartMovementAndDialog = 2f;

	public float DelayBetweenDisappearAndEnd = 0.5f;

	public GameObject EarthDragonDummy;

	private KinematicIntroduction _kI;

	private Action _callbackAfterAction;

	private DragonIntroduction[] _dI;

	private DialogBoxEffect _dBE;

	private DialogEffectText _dET;

	private int _frameRate;

	private bool _blocked;

	private void Awake()
	{
		GameData instance = GameData.Instance;
		PrototypeHelper.AddPerformanceInfo();
		_dialogRoot = GameObject.Find("GUIScene").transform.GetChild(0).GetComponent<GUIDialogBoss>();
		_kI = GameObject.Find("GUIScene").transform.GetChild(0).GetComponent<KinematicIntroduction>();
		_dialogRoot.CanPressScreen = false;
		_dialogRoot._character = GUIDialogBoss.CHARACTER_APPEARING.ONE_CHARACTER;
		_kI.Fade(true);
		_kI._callbackFade = OnStartIntro;
		_dI = UnityEngine.Object.FindObjectsOfType<DragonIntroduction>();
		DragonIntroduction[] dI = _dI;
		foreach (DragonIntroduction dragonIntroduction in dI)
		{
			SkinEffect componentInChildren = dragonIntroduction.GetComponentInChildren<SkinEffect>();
			if ((bool)componentInChildren)
			{
				componentInChildren.LoadDefaultShader = true;
			}
		}
	}

	private void InitBoss()
	{
		StartCoroutine(OnInitBoss());
	}

	private IEnumerator OnInitBoss()
	{
		yield return new WaitForSeconds(DelayAppearBoss);
		Boss.ActivateKinematic();
	}

	public void ExecuteCallback()
	{
		if (_callbackAfterAction != null)
		{
			_callbackAfterAction();
			_callbackAfterAction = null;
		}
	}

	private void StartDialog()
	{
		_frameRate = Application.targetFrameRate;
		RenderData.ApplySettings();
		StartCoroutine(OnStartDialog());
	}

	private void EndCallbackStartDialog()
	{
		StartCoroutine(OnEndCallbackStartDialog());
	}

	private IEnumerator OnEndCallbackStartDialog()
	{
		yield return new WaitForSeconds(1.5f);
		_dBE.StartEffect(true);
		yield return new WaitForSeconds(0.5f);
		_dialogRoot.gameObject.SetActive(true);
		DialogsLevelBossesData dLBSD = GameData.Instance.GetDialogIntro(UserState.Instance.CurrentLevel);
		if (dLBSD != null)
		{
			_kI.EnableKinematic(true);
			InitDialog(dLBSD);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroTalkWithBars);
			_delayOffsetTime = (float)Mathf.Max(0, ServiceLocator.Instance.LocalizationManager.GetWord(dLBSD.GetDialogBoss(0).TextDialog).Length - LettersDefaultValue) * DelayByLetter;
			PlayDefaultButton(0.5f);
		}
		AddStepCallback();
		_blocked = true;
		StartCoroutine(OnSkip());
		yield return new WaitForSeconds(DelayCleanFirstText);
		if (_dialogRoot != null)
		{
			_dialogRoot.CheckInit();
		}
		StartCoroutine(OnCleanText());
	}

	private IEnumerator OnStartDialog()
	{
		yield return new WaitForSeconds(DelayStartDialog3D);
		GameObject dialog = UnityEngine.Object.Instantiate(Resources.Load("Dialog3D"), EarthDragonDummy.transform.position, Quaternion.LookRotation(EarthDragonDummy.transform.forward)) as GameObject;
		PlayDefaultButton(0.125f);
		_dBE = dialog.GetComponentInChildren<DialogBoxEffect>();
		_dET = dialog.GetComponentInChildren<DialogEffectText>();
		_dET.InitEffectKeyText("tid_intro_rocky");
		_dET.EndCallback = EndCallbackStartDialog;
		_dET.EnableBottomPeack();
		_dBE.InitPosition();
		_dBE.StartEffect(false);
	}

	private void PlayDefaultButton(float delay)
	{
		Action action = delegate
		{
			MasterAudio.PlaySoundAndForget(ButtonSoundOnClick.ButtonSound.UIDefaultButton.ToString());
		};
		if (delay > 0f)
		{
			StartCoroutine(OnPlayDefault(delay, action));
		}
		else
		{
			action();
		}
	}

	private IEnumerator OnPlayDefault(float delay, Action c)
	{
		yield return new WaitForSeconds(delay);
		if (c != null)
		{
			c();
		}
	}

	private IEnumerator OnCleanText()
	{
		yield return new WaitForSeconds(_delayOffsetTime + DelayCleanSecondText);
		CleanText("tid_intro_p_1_b");
		yield return new WaitForSeconds(_delayOffsetTime + DelayCleanThirdText);
		CleanText("tid_intro_p_2");
		_blocked = false;
	}

	private void CleanText(string text)
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(text);
		_delayOffsetTime = (float)Mathf.Max(0, word.Length - LettersDefaultValue) * DelayByLetter;
		if (_dialogRoot != null)
		{
			PlayDefaultButton(0f);
			_dialogRoot.CleanAndNewText(word);
		}
	}

	private void AddStepCallback()
	{
		switch (_step)
		{
		case 0:
			EndDialogCallback = delegate
			{
				SecondStepCallback();
			};
			break;
		case 1:
			EndDialogCallback = delegate
			{
				ThirdStepCallback();
			};
			break;
		case 2:
			EndDialogCallback = EndDragons;
			break;
		case 3:
			EndDialogCallback = EndDialogIntroduction;
			break;
		}
	}

	private void FirstStepCallback()
	{
		_dialogRoot.AppearDragon();
		IncrementStep();
	}

	private void SecondStepCallback()
	{
		_kI.DisableKinematic(true);
		_blocked = true;
		InitBoss();
		_callbackAfterAction = FinishSecondStep;
	}

	private void EndDragons()
	{
		StartCoroutine(OnStartDisappearDragons());
	}

	private IEnumerator OnStartDisappearDragons()
	{
		_kI.DisableKinematic(true);
		_blocked = true;
		yield return new WaitForSeconds(DelayBeforeDisappearDragons);
		mEI.CanStart = true;
		MasterAudio.PlaySoundAndForget("GPBossStomp");
		_callbackAfterAction = delegate
		{
			EndDialogIntroduction();
		};
	}

	private void FinishSecondStep()
	{
		MasterAudio.PlaySoundAndForget("EFBossAppear");
		for (int i = 0; i < _dI.Length; i++)
		{
			_dI[i].InstantiateExclamation();
		}
		StartCoroutine(WaitAndAppearDialog(delegate
		{
			Boss.ChangeTransition();
			_dialogRoot.ChangeAnimator("ATTACK02");
			_kI.EnableKinematic(true);
			StartCoroutine(OnCleanTextBoss());
			_dialogRoot.AppearDragon();
			IncrementStep();
			PlayDefaultButton(0.5f);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroBossTalks);
		}, DelayBetweenExclamationAndDialog));
	}

	private IEnumerator WaitAndAppearDialog(Action callback, float time)
	{
		yield return new WaitForSeconds(time);
		callback();
	}

	private void ThirdStepCallback()
	{
		_kI.DisableKinematic(true);
		StartCoroutine(ThrowCages());
		Boss.ThrowCages();
		_blocked = true;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroDragonJailed);
		StartCoroutine(WaitAndAppearDialog(delegate
		{
			_kI.EnableKinematic(true);
			_blocked = false;
			_dialogRoot.AppearDragon();
			IncrementStep();
			PlayDefaultButton(0.5f);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroLastTalk);
		}, DelayBetweenCagesAndDialog));
	}

	private IEnumerator OnCleanTextBoss()
	{
		yield return new WaitForSeconds(DelayCleanTextBoss);
		CleanText("tid_intro_b_1_b");
		_blocked = false;
	}

	private IEnumerator ThrowCages()
	{
		yield return new WaitForSeconds(0.3f);
		iTween.ShakePosition(Camera.main.gameObject, Vector3.one * 0.2f, TimeShake);
		for (int i = 0; i < _dI.Length; i++)
		{
			_dI[i].ActivateKinematic();
		}
		_kI.Flash();
		MasterAudio.PlaySoundAndForget("GPPowerUpPicked");
	}

	private void EndDialogIntroduction()
	{
		_blocked = true;
		StartCoroutine(WaitAndAppearDialog(delegate
		{
			_kI.DisableKinematic();
			_kI.Fade(false);
			_kI._callbackFade = EndIntroduction;
		}, DelayBetweenDisappearAndEnd));
	}

	private IEnumerator OnSkip()
	{
		yield return new WaitForSeconds(TimeBeforeAppearSkip);
		_kI.skipLabel.alpha = 1f;
		_kI.CanSkip = true;
	}

	private void EndIntroduction()
	{
		Application.targetFrameRate = _frameRate;
		_dialogRoot.ForceEnd();
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void OnStartIntro()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroStart);
		StartDialog();
	}

	private void Start()
	{
		UnityEngine.Object.Instantiate(Resources.Load("DynamicSoundGroupLevel"));
		GameObject gameObject = GameObject.Find("GUIScene");
		if ((bool)gameObject && (bool)gameObject.transform.Find("GUIDialogBoss"))
		{
			Transform transform = gameObject.transform.Find("GUIDialogBoss");
			if ((bool)transform.Find("TouchDialog"))
			{
				UnityEngine.Object.Destroy(transform.Find("TouchDialog").gameObject);
			}
		}
		ProxyPadController.Instance.PadNavigation.DisableFocus();
		ProxyPadController.Instance.PadNavigation.LooseFocus();
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, _kI.Skip);
	}

	protected override void EndDialog()
	{
		if (EndDialogCallback != null)
		{
			EndDialogCallback();
		}
	}

	protected override void InitFirstStep()
	{
		_deltaTime = 0f;
	}

	protected override void UpdateStepDialog()
	{
		if (!_endDialog && _canStart)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime > TimeBetweenDialog + _delayOffsetTime)
			{
				UpdateStep();
			}
		}
	}

	protected override void UpdateStep()
	{
		_deltaTime = 0f;
		if (_step < _maxSteps)
		{
			_delayOffsetTime = (float)Mathf.Max(0, ServiceLocator.Instance.LocalizationManager.GetWord(_dLBSD.GetDialogBoss(_step).TextDialog).Length - LettersDefaultValue) * DelayByLetter;
			_dialogRoot.ModifyStep(_step, false);
			_dialogRoot.EndDialog(EndDialog);
		}
	}

	private void IncrementStep()
	{
		_step++;
		AddStepCallback();
		_dialogRoot.UpdateStep(_step);
		if (_step == _maxSteps)
		{
			_endDialog = true;
		}
	}

	private void OnDestroy()
	{
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, _kI.Skip);
		StopAllCoroutines();
	}

	private void Update()
	{
		if (!_blocked)
		{
			UpdateStepDialog();
		}
	}
}
