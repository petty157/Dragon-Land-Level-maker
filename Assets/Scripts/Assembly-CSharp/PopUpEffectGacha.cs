using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PopUpEffectGacha : ScreenController
{
	public enum GachaSteps
	{
		None = 0,
		GiftEffectsStart = 1,
		GiftEffectsUpdate = 2,
		CrystalEffect = 3,
		GivingRewardStart = 4,
		GivingRewardWait = 5,
		FinishClaim = 6,
		Finish = 7
	}

	private const float kTimeToStartEndAnimation = 0.5f;

	private const float kTimeToWaitForFreeGacha = 1f;

	private const float kTimeToGiveRewards = 0.5f;

	public UIGrid Grid;

	public GameObject ViralObject;

	public UIPanel ParentPanel;

	public GameObject FreeWishButtonEnabled;

	public GameObject FreeWishButtonDisabled;

	public GameObject LabelNextIn;

	public UILabel LabelFreeCooldown;

	public ParticleSystem ParticleEnabledGacha;

	public ContainerGachaTouch PopupContinue;

	public GameObject ViralFacebookButtonEnabled;

	public GameObject ViralFreeWishButtonEnabled;

	public GameObject ViralFreeWishButtonDisabled;

	public GameObject ViralLabelNextIn;

	public UILabel ViralLabelFreeCooldown;

	public ParticleSystem ViralParticleEnabledGacha;

	private GachaSteps ActualAnimStep;

	private float _time;

	private int _rewardIndex;

	private List<GachaRewardData> _gachaList = new List<GachaRewardData>();

	private GameObject _rays;

	private bool _fadeGUI;

	private bool _canBeClosed = true;

	private string eventCategory = string.Empty;

	private string eventSubcategory = string.Empty;

	private string eventType = string.Empty;

	private void Start()
	{
		SetGachaUI();
	}

	public override bool CanBeClosed()
	{
		return _canBeClosed;
	}

	public override void ReloadData()
	{
		base.ReloadData();
		// Cached FullScreenGacha survives DestroyGachaScene; restore after incomplete wish.
		RestoreWishPresentationUi();
		SetGachaUI();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kGachaScreen);
	}

	public void ShowFreeGachaRewards()
	{
		if (!_fadeGUI)
		{
			PopUpGachaRewardList popUpGachaRewardList = (PopUpGachaRewardList)UIController.Instance.Push(POPUP_TYPE.GACHA_REWARD_LIST);
			popUpGachaRewardList.SetRewardType();
		}
	}

	public override void Show(bool show)
	{
		bool activeSelf = base.gameObject.activeSelf;
		base.Show(show);
		if (!activeSelf && base.gameObject.activeSelf)
		{
			RestoreWishPresentationUi();
			DL_GachaAuditLog.OnShow(ParentPanel, _fadeGUI, Time.timeScale);
			StartCoroutine(EnableGatchaMusic());
		}
		else if (activeSelf && !base.gameObject.activeSelf)
		{
			DisableGatchaMusic();
		}
	}

	private void RestoreWishPresentationUi()
	{
		_fadeGUI = false;
		if (ParentPanel != null)
		{
			ParentPanel.alpha = 1f;
		}
		SetWishPanelColliders(true);
	}

	private IEnumerator EnableGatchaMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("GatchaPlaylist");
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
	}

	private void DisableGatchaMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("NodeMapPlaylist");
	}

	private bool FreeGachaAvailable()
	{
		return UserState.Instance.FreeGachaIsUnlocked && UserState.Instance.FreeGachaAvailable;
	}

	private void SetGachaUI()
	{
		bool flag = FreeGachaAvailable();
		FreeWishButtonEnabled.SetActive(flag);
		FreeWishButtonDisabled.SetActive(!flag);
		LabelNextIn.SetActive(!flag);
		if (!flag)
		{
			LabelFreeCooldown.SetText(PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.FreeGachaAvailableTimeLeft));
		}
		if (flag && !ParticleEnabledGacha.gameObject.activeSelf)
		{
			ParticleEnabledGacha.gameObject.SetActive(true);
			ParticleEnabledGacha.Play();
		}
		bool viralGachaAvailable = UserState.Instance.ViralGachaAvailable;
		bool flag2 = UserState.Instance.ViralGachaAvailableTimeLeft <= 0f;
		ViralFacebookButtonEnabled.SetActive(flag2 && !viralGachaAvailable);
		ViralFreeWishButtonEnabled.SetActive(viralGachaAvailable);
		ViralFreeWishButtonDisabled.SetActive(!flag2 && !viralGachaAvailable);
		ViralLabelNextIn.SetActive(!flag2 && !viralGachaAvailable);
		if (!flag2 && !viralGachaAvailable)
		{
			ViralLabelFreeCooldown.SetText(PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.ViralGachaAvailableTimeLeft));
		}
		if (viralGachaAvailable && !ViralParticleEnabledGacha.gameObject.activeSelf)
		{
			ViralParticleEnabledGacha.gameObject.SetActive(true);
			ViralParticleEnabledGacha.Play();
		}
		bool isFacebookEnabled = ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled;
		ViralObject.SetActive(isFacebookEnabled && GameData.Instance.GetViralityGlobalByKey("enable_gift_for_invited_player", "false").AsBool);
		Grid.Reposition();
	}

	public void LogAndInviteFacebook()
	{
		if (!ServiceLocator.Instance.HttpManager.FacebookIsConnected())
		{
			NodemapScenesController.Instance.commonElementsObj.settings.connectToFacebook(OnSuccesInvite);
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("Gacha", SetGachaUI);
		}
	}

	private void OnSuccesInvite()
	{
		if (NodemapScenesController.Instance != null)
		{
			NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("Gacha", null);
		}
	}

	public void ViralFreeWish()
	{
		if (!_fadeGUI)
		{
			GachaGiveReward();
			SaveViralRewardToUserState();
		}
	}

	private void SaveViralRewardToUserState()
	{
		UserState.Instance.UseViralGachaTries();
		EventTrackerHelper.GenerateGachaSession();
		NormalGachaUserState("SocialInvite", "SGacha", "SGacha");
	}

	public void MakeOneFreeWish()
	{
		if (!_fadeGUI)
		{
			GachaGiveReward();
			SaveRewardsToUserState();
		}
	}

	private void SaveRewardsToUserState()
	{
		UserState.Instance.UseFreeSofGachaTries();
		EventTrackerHelper.GenerateGachaSession();
		NormalGachaUserState("Gacha", "FREE", "Gacha");
	}

	private void GachaGiveReward()
	{
		if (!ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		}
		_canBeClosed = false;
		NodemapScenesController.Instance.commonElementsObj.updateGui = false;
		ParticleEnabledGacha.Stop();
		ParticleEnabledGacha.gameObject.SetActive(false);
		ViralParticleEnabledGacha.Stop();
		ViralParticleEnabledGacha.gameObject.SetActive(false);
		_rewardIndex = 0;
		_gachaList.Clear();
		_gachaList = GameData.Instance.GetGachaReward() ?? new List<GachaRewardData>();
		DL_GachaAuditLog.OnWishStart(_gachaList, Time.timeScale);
		ActualAnimStep = GachaSteps.GiftEffectsStart;
	}

	public void DoubleGachaUserState()
	{
		SaveGachaUserState(eventCategory, eventSubcategory, eventType, true);
	}

	private void NormalGachaUserState(string category, string subcategory, string type)
	{
		eventCategory = category;
		eventSubcategory = subcategory;
		eventType = type;
		SaveGachaUserState(eventCategory, eventSubcategory, eventType, false);
	}

	private void SaveGachaUserState(string category, string subcategory, string type, bool doubled)
	{
		for (int i = 0; i < _gachaList.Count; i++)
		{
			if (_gachaList[i] == null || _gachaList[i].Reward == null)
			{
				continue;
			}
			UserState.Instance.AddResource(_gachaList[i].Reward, category, subcategory, false);
			EventTrackerHelper.Gacha(_gachaList[i].Reward, type, NodemapScenesController.Instance.OpenGachaFrom, doubled);
		}
		UserState.Instance.SaveState(true);
	}

	private void GiftEffectsStart()
	{
		_fadeGUI = true;
		NodemapScenesController.Instance.ShowTopBar(false);
		UIController.Instance.EnableBlockScreen(true, false);
		TweenAlpha tweenAlpha = TweenAlpha.Begin(ParentPanel.gameObject, 0.5f, 0f);
		tweenAlpha.ignoreTimeScale = true;
		_time = 0f;
		ActualAnimStep = GachaSteps.GiftEffectsUpdate;
	}

	private void GiftEffectsUpdate()
	{
		// Match TweenAlpha.ignoreTimeScale: presentation must advance if timeScale is 0.
		_time += Time.unscaledDeltaTime;
		if (_time > 0.5f)
		{
			StartResourcesAnim();
			_time = 0f;
			ActualAnimStep = GachaSteps.CrystalEffect;
		}
	}

	private void CrystalEffect()
	{
		_time += Time.unscaledDeltaTime;
		if (_time > 1f)
		{
			ActualAnimStep = GachaSteps.GivingRewardStart;
		}
	}

	private void GivingRewardStart()
	{
		if (_rewardIndex < _gachaList.Count)
		{
			_time = 0f;
			ActualAnimStep = GachaSteps.GivingRewardWait;
			SpawnNewResource();
		}
		else
		{
			ActualAnimStep = GachaSteps.FinishClaim;
		}
	}

	private void SpawnNewResource()
	{
		if (_rewardIndex < _gachaList.Count && _gachaList[_rewardIndex] != null)
		{
			PopupContinue.SpawnResources(_gachaList[_rewardIndex].Reward, _rewardIndex, 0.5f);
			_rewardIndex++;
			return;
		}
		// Null/missing reward entry must not stall GivingRewardWait (no Update tick).
		_rewardIndex++;
		ContinueShowingRewards();
	}

	public void ContinueShowingRewards()
	{
		DL_GachaAuditLog.OnStep("ContinueShowingRewards", _rewardIndex, _gachaList != null ? _gachaList.Count : 0);
		ActualAnimStep = GachaSteps.GivingRewardStart;
	}

	public void FinishGivingGifts()
	{
		ActualAnimStep = GachaSteps.Finish;
	}

	private void FinishClaim()
	{
		// APK order: enable Claim controls, then clear block screen.
		DL_GachaAuditLog.OnStep("FinishClaim", _rewardIndex, _gachaList != null ? _gachaList.Count : 0);
		PopupContinue.EnableButtons();
		_canBeClosed = true;
		UIController.Instance.EnableBlockScreen(false);
		ActualAnimStep = GachaSteps.None;
	}

	private void Finish()
	{
		OnBack();
	}

	public void Update()
	{
		GachaSteps step = ActualAnimStep;
		switch (step)
		{
		case GachaSteps.CrystalEffect:
			CrystalEffect();
			break;
		case GachaSteps.GiftEffectsStart:
			GiftEffectsStart();
			break;
		case GachaSteps.GiftEffectsUpdate:
			GiftEffectsUpdate();
			break;
		case GachaSteps.GivingRewardStart:
			GivingRewardStart();
			break;
		case GachaSteps.FinishClaim:
			FinishClaim();
			break;
		case GachaSteps.Finish:
			Finish();
			break;
		}
		if (step != ActualAnimStep)
		{
			DL_GachaAuditLog.OnStep(ActualAnimStep.ToString(), _rewardIndex, _gachaList != null ? _gachaList.Count : 0);
		}
		if (NodemapScenesController.Instance.commonElementsObj.updateGui)
		{
			SetGachaUI();
		}
	}

	private void StartResourcesAnim()
	{
		if (NodemapScenesController.Instance.Gachascene != null)
		{
			NodemapScenesController.Instance.Gachascene.StartWellEffects();
		}
		// Wish UI is only alpha-faded (depth 3); disable its colliders so depth-0 ContainerTouch receives hits.
		SetWishPanelColliders(false);
		PopupContinue.gameObject.SetActive(true);
		PopupContinue.StartGivingRewards();
	}

	private void SetWishPanelColliders(bool enable)
	{
		if (ParentPanel == null)
		{
			return;
		}
		Collider[] colliders = ParentPanel.GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < colliders.Length; i++)
		{
			if (colliders[i] != null)
			{
				colliders[i].enabled = enable;
			}
		}
	}

	private void ShowRadialRays(GachaRewardData gachaReward, Vector3 DestPos)
	{
		if (gachaReward.Premium)
		{
			_rays = Object.Instantiate(Resources.Load("PFX_Radialrays_v2"), DestPos + Vector3.forward * 2f, Quaternion.identity) as GameObject;
			_rays.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		}
	}

	public override void OnBack()
	{
		if (PopupContinue.gameObject.activeSelf)
		{
			PopupContinue.ClosePopup();
			PopupContinue.gameObject.SetActive(false);
		}
		NodemapScenesController.Instance.commonElementsObj.updateGui = true;
		NodemapScenesController.Instance.Gachascene.StopWellEffects();
		_fadeGUI = false;
		ParentPanel.alpha = 1f;
		SetWishPanelColliders(true);
		NodemapScenesController.Instance.ShowTopBar(true);
		ActualAnimStep = GachaSteps.None;
		NodemapScenesController.Instance.OnBack();
	}
}
