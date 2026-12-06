using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GUILevelFailController : MonoBehaviour
{
	private const string TID_POPUP_UPGRADE_YOUR_DRAGON_STAT = "tid_popup_upgrade_your_dragon_stat";

	public GameObject TopBar;

	public GameObject Hearts;

	public UILabel TotalCoinsLabel;

	public UILabel TotalGemsLabel;

	public GameObject retryButton;

	public UIButton exitButton;

	public UILabel retryLabel;

	public UISprite retrySprite;

	public UILabel continueButton;

	public GameObject continueButtonGO;

	public UILabel continueForLabel;

	public GameObject labelRefill;

	public UILabel labelFailedMain;

	public UISprite background;

	[HideInInspector]
	public UIButton buttonUpgrade;

	public UILabel labelDragonHealth;

	public UILabel labelYourStat;

	public UILabel labelDescStat;

	public UILabel labelRecommendeHealth;

	public UISprite statSprite;

	public UILabel labelTip;

	public UIWidget WhataPittyWidget;

	public UITexture WhataPittyTexture;

	public UIWidget RecommendedLoseWidget;

	public UISprite SpriteClock;

	private GameObject _heartsGameObject;

	private RewardsData _rewardsData;

	private float _waitTimeBeforeChangingScene = 0.4f;

	public float _timeToStartHeartAnimation = 0.01f;

	public float _timeToFadeHeartPlusAnimation = 0.2f;

	public float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	public float _timeToMoveHeartAnimation = 0.5f;

	public float _timeToExplodeHeartAnimation = 0.3f;

	public Vector3 _scaleHeart = new Vector3(3f, 3f, 3f);

	public Object particleToExplodeHeart;

	private void Start()
	{
		_heartsGameObject = Hearts;
		_heartsGameObject.SetActive(!GameData.Instance.IsInfiniteLivesEnabled());
		GameObject.Find("GUITutorial").Destroy();
		GetRewardData();
		TotalCoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Coins));
		TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems));
		MasterAudio.StopAllPlaylists();
		ShowElementsLooseScreen();
	}

	private void OnDestroy()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
	}

	private void GetRewardData()
	{
		if (UserState.Instance != null && EndLevelInfo.Instance != null)
		{
			_rewardsData = new RewardsData
			{
				LevelCompletionTime = GameController.instance.GetTime(),
				PlayerCoins = UserState.Instance.Coins,
				CoinsCollectedInLevel = GameController.instance.GetCoins()
			};
		}
		else
		{
			_rewardsData = new RewardsData();
		}
	}

	public IEnumerator onRetryClicked()
	{
		HeartLivesTime heartLivesTime = _heartsGameObject.GetComponent<HeartLivesTime>();
		GameObject movingLife = heartLivesTime.GetHeartsForFade();
		yield return new WaitForSeconds(_timeToStartHeartAnimation);
		TweenAlpha.Begin(movingLife, _timeToFadeHeartPlusAnimation, 1f);
		yield return new WaitForSeconds(_timeToFadeHeartPlusAnimation);
		float _timeTowait = ((!(_timeToMoveHeartAnimationWhileScaling > 0f)) ? 0f : Mathf.Min(_timeToMoveHeartAnimationWhileScaling, _timeToMoveHeartAnimation));
		iTween.ScaleTo(movingLife, iTween.Hash("scale", _scaleHeart, "time", _timeToMoveHeartAnimation * 0.5f, "easetype", "linear", "looptype", "pingPong"));
		yield return new WaitForSeconds(_timeTowait);
		float _finalTimetoMove = _timeToMoveHeartAnimation - _timeTowait;
		iTween.MoveTo(movingLife, iTween.Hash("position", retryButton.transform.position, "time", _finalTimetoMove, "islocal", false, "easetype", "linear"));
		yield return new WaitForSeconds(_finalTimetoMove);
		TweenAlpha.Begin(movingLife, 0.2f, 0f);
		if (particleToExplodeHeart != null)
		{
			GameObject particle = Object.Instantiate(particleToExplodeHeart) as GameObject;
			particle.transform.parent = movingLife.transform;
			particle.transform.ChangeLayerAndChildrens(movingLife.layer);
			particle.transform.localPosition = new Vector3(0f, 0f, -50f);
			particle.transform.localScale = Vector3.one;
			particle.transform.localRotation = Quaternion.identity;
			yield return new WaitForSeconds(0.25f);
		}
		UserState.Instance.LifeLost("Campaign");
		yield return new WaitForSeconds(_timeToExplodeHeartAnimation + _waitTimeBeforeChangingScene);
		heartLivesTime.ReleaseHeartsForFade();
		TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name);
	}

	public void RetryLose()
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.CampaignActive) { DL_LevelMakerCampaignSession.Replay(); return; }
#endif
		SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = false;
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(Exit);
			return;
		}
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		retryButton.GetComponent<Collider>().enabled = false;
		if (!GameData.Instance.IsInfiniteLivesEnabled())
		{
			if (GameData.Instance.HeartSpentOnFail)
			{
				UserState.Instance.LifeLost("Campaign");
				TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name);
			}
			else
			{
				MasterAudio.PlaySoundAndForget("UILifeUsed");
				StartCoroutine(onRetryClicked());
			}
		}
		else
		{
			TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name);
		}
	}

	public void Exit()
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.CampaignActive) { DL_LevelMakerNativeSession.ReturnToEditing(); return; }
#endif
		Time.timeScale = 1f;
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		TransitionScreenController.GoToInitScreen();
	}

	public void UpgradeDragon()
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.CampaignActive) { DL_LevelMakerNativeSession.ReturnToEditing(); return; }
#endif
		Time.timeScale = 1f;
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = true;
		SharedDataDragon.Instance.dragonToUpgrade = UserState.Instance.CurrentDragonID;
		TransitionScreenController.GoToInitScreen();
	}

	private void ShowElementsLooseScreen()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(Exit, false);
		}
		GameController.instance.DisableGUI();
		GameController.instance.GameMode.PlayLoseMusic();
		retryButton.SetActive(true);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		DragonRequirements dragonRequirements = levelById.DragonRequirements;
		buttonUpgrade.gameObject.SetActive(true);
		continueButtonGO.SetActive(false);
		retrySprite.spriteName = "bt-transparent_50";
		retryLabel.color = new Color(0.23529412f, 0.23529412f, 0.23529412f);
		retryLabel.effectColor = Color.white;
		float num = 0f;
		float num2 = 0f;
		int dragonId = dragonOwnedById.Id;
		int idDragon = 0;
		bool flag = OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon);
		if (flag)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(idDragon);
			num = dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
			num2 = dragonById.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById.StartLevel);
			dragonId = idDragon;
		}
		else
		{
			num = dragonOwnedById.MaxHealth();
			num2 = dragonOwnedById.AttackDamage();
		}
		if (PrototypeHelper.DoesDragonComplishRequirement(num, num2, dragonRequirements))
		{
			WhataPittyWidget.gameObject.SetActive(true);
			RecommendedLoseWidget.gameObject.SetActive(false);
			WhataPittyTexture.mainTexture = Resources.Load("dl_oops_dragon") as Texture;
			labelTip.SetKey(GameController.instance.GameMode.GetTextLoseGUI());
			SpriteClock.gameObject.SetActive(GameController.instance.GameMode.DeadByTime());
		}
		else
		{
			WhataPittyWidget.gameObject.SetActive(false);
			RecommendedLoseWidget.gameObject.SetActive(true);
			labelDescStat.SetKey(PrototypeHelper.GetPopupDescriptionGivenRequirement(dragonRequirements));
			labelYourStat.SetKey(PrototypeHelper.GetYourLabelGivenRequirement(dragonRequirements));
			labelDragonHealth.SetKey("tid_popup_upgrade_your_dragon_stat", true, PrototypeHelper.FormatValueWithPoints((int)PrototypeHelper.GetCurrentValueRequirement(dragonId, dragonRequirements)));
			labelRecommendeHealth.SetKey("tid_popup_upgrade_your_dragon_stat", true, dragonRequirements.Value.ToString());
			statSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(num, num2, dragonRequirements, flag);
			statSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
			statSprite.width = statSprite.atlas.GetSprite(statSprite.spriteName).width * statSprite.height / statSprite.atlas.GetSprite(statSprite.spriteName).height;
		}
		DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
		UserState.Instance.LevelComplete(_rewardsData.TotalCoinsEarned, false, false, false, false, (int)_rewardsData.LevelCompletionTime, GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, EndLevelInfo.Instance.MultiplayerRacePosition, GameController.instance.GameMode.DeadByTime());
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	private void Update()
	{
		TotalCoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Coins));
		TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems));
	}

	public void ContinueButton()
	{
		if (this != null)
		{
			StartCoroutine(ContinueToRestartPoint());
		}
	}

	private IEnumerator ContinueToRestartPoint()
	{
		yield return new WaitForSeconds(0.5f);
		GameController.instance.GameMode.Continue();
		ProxyPlayer playerProxy = IGameController.IGCInstance.PlayerControllerProxyRef;
		DragonCharacterController dragon = playerProxy.GetDragon();
		dragon.GetLifePlayer().Restart();
		GameController.instance.ShowGUIScene();
		IGameController.IGCInstance.JoystickControllerRef.ForceActivateCurrentJoystick();
		if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.HasPowerUpAttack())
		{
			GameController.instance.ForceAttackButton();
		}
		TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems));
		GameController.instance.ContinuePlaying(playerProxy);
	}
}
