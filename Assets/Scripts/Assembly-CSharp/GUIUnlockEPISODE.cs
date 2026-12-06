using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GUIUnlockEPISODE : MonoBehaviour
{
	private enum GiftsStep
	{
		Preparation = 0,
		TitleUp = 1,
		HeaderUp = 2,
		RewardIn = 3,
		RewardOut = 4,
		RewardExtraIn = 5,
		RewardExtraOut = 6,
		CardIn = 7,
		CardOut = 8,
		Card2In = 9,
		Card2Out = 10,
		DragonIn = 11,
		Done = 12
	}

	private const int firstEpisodeOrder = 0;

	public Transform RewardSpawn;

	public UITexture CardTexture;

	public UITexture CardTexture2;

	public Transform DragonSpawn;

	public Transform TitleDest;

	public Transform RewardDest;

	public Transform ExtraRewardDest;

	public Transform CardDest;

	public Transform CardDest2;

	public Transform DragonDest;

	public Transform ParticlesSpawn;

	public UILabel ChapterEndedLabel;

	public UILabel ExplanationLabel;

	public UILabel RewardRecievedLabel;

	public UILabel ExtraRewardRecievedLabel;

	public UILabel ChapterUnlockedLabel;

	public UILabel GameModeUnlockedLabel;

	public UIButton BuyDragonButton;

	public UIWidget RewardRecievedPivot;

	public UIWidget ChapterUnlockedPivot;

	public UIFlare WhiteFlare;

	private CampaignPhaseData _cpd;

	private GiftsStep _step;

	private bool _waitingEffect;

	private GameObject _reward;

	private GameObject _extraReward;

	private void Start()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(Exit, false);
		}
		_cpd = GameData.Instance.GetCampaign(UserState.Instance.CampaignComplete.CampaignId);
		UserState.Instance.CampaignComplete.Process();
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE && _cpd.Order == 0)
		{
			SendFunnel();
		}
		WhiteFlare.gameObject.SetActive(true);
		CardTexture.transform.localScale = Vector3.zero;
		CardTexture2.transform.localScale = Vector3.zero;
		ChapterEndedLabel.SetKey("tid_episode_chapter_completed", false, _cpd.Name);
		UnityEngine.Object.Instantiate(Resources.Load("PFX_GiftControllerConstantStars"), ParticlesSpawn.transform.position, Quaternion.identity);
		StartCoroutine(WaitAndDoAction(0.5f, delegate
		{
			ChapterEndedLabel.gameObject.SetActive(true);
			ChapterEndedLabel.transform.localScale = Vector3.one * 10f;
			TweenScale.Begin(ChapterEndedLabel.gameObject, 0.3f, Vector3.one * 1.7f).method = UITweener.Method.EaseInOut;
			DoAction();
		}));
		MasterAudio.PlaySoundAndForget("EpisodeComplete");
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		MasterAudio.StartPlaylist("UnlockEpisodePlaylist");
		ProxyPadController.Instance.PadNavigation.LooseFocus();
		ProxyPadController.Instance.PadNavigation.DisableFocus();
	}

	private void SendFunnel()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventUnlockEpisode);
	}

	public void DoAction()
	{
		if (_waitingEffect)
		{
			return;
		}
		if (_step == GiftsStep.Preparation)
		{
			StartCoroutine(WaitAndDoAction(1.5f, delegate
			{
				_step = GiftsStep.TitleUp;
				DoAction();
			}));
		}
		if (_step == GiftsStep.TitleUp)
		{
			iTween.MoveTo(ChapterEndedLabel.gameObject, iTween.Hash("position", TitleDest.transform.position, "time", 0.75f, "easetype", "easeOutCubic"));
			TweenScale.Begin(ChapterEndedLabel.gameObject, 0.75f, Vector3.one).method = UITweener.Method.EaseOut;
			StartCoroutine(WaitAndDoAction(0.5f, delegate
			{
				_step = GiftsStep.RewardIn;
				DoAction();
			}));
		}
		if (_step == GiftsStep.RewardIn)
		{
			_reward = UnityEngine.Object.Instantiate(Resources.Load(GameResourcesManager.GetGachaPrefab(_cpd.Reward.TypeResource)), RewardSpawn.position, RewardSpawn.rotation) as GameObject;
			_reward.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), RewardSpawn.position - Vector3.forward, Quaternion.identity);
			GiftAppearEffect giftAppearEffect = _reward.AddComponent<GiftAppearEffect>();
			WhiteFlare.Show(0.15f);
			giftAppearEffect.OnFinishAction = delegate
			{
				ExplanationLabel.gameObject.SetActive(true);
				ExplanationLabel.SetKey("tid_have_won");
				RewardRecievedLabel.gameObject.SetActive(true);
				RewardRecievedLabel.SetText(PrototypeHelper.FormatValueWithPoints(_cpd.Reward.Value));
				_waitingEffect = false;
				_step = GiftsStep.RewardOut;
				MasterAudio.PlaySoundAndForget("EpisodeReward");
				StartCoroutine(WaitAndDoAction(1f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.RewardOut)
		{
			ExplanationLabel.gameObject.SetActive(false);
			iTween.MoveTo(RewardRecievedLabel.gameObject, iTween.Hash("position", RewardRecievedPivot.transform, "time", 1f, "easetype", "easeOutCubic"));
			UnityEngine.Object.Destroy(_reward.GetComponent<GiftAppearEffect>());
			PlaceEpisodeRewardEffect placeEpisodeRewardEffect = _reward.AddComponent<PlaceEpisodeRewardEffect>();
			placeEpisodeRewardEffect.Init(RewardDest, 1f, 10);
			placeEpisodeRewardEffect.OnFinishAction = delegate
			{
				_waitingEffect = false;
				iTween.MoveBy(_reward, iTween.Hash("amount", Vector3.up * 0.05f, "time", 2f, "easetype", "easeInOutQuad", "looptype", "pingpong"));
				_step = GiftsStep.CardIn;
				StartCoroutine(WaitAndDoAction(0.5f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.RewardExtraIn)
		{
			_extraReward = UnityEngine.Object.Instantiate(Resources.Load(GameResourcesManager.GetGachaPrefab(_cpd.ExtraReward.TypeResource)), RewardSpawn.position - Vector3.up * 0.1f, RewardSpawn.rotation) as GameObject;
			_extraReward.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), RewardSpawn.position - Vector3.forward, Quaternion.identity);
			GiftAppearEffect giftAppearEffect2 = _extraReward.AddComponent<GiftAppearEffect>();
			giftAppearEffect2.DefaultScale *= 0.75f;
			WhiteFlare.Show(0.15f);
			giftAppearEffect2.OnFinishAction = delegate
			{
				ExplanationLabel.gameObject.SetActive(true);
				ExplanationLabel.SetKey("tid_have_won");
				ExtraRewardRecievedLabel.gameObject.SetActive(true);
				ExtraRewardRecievedLabel.SetText(PrototypeHelper.FormatValueWithPoints(_cpd.ExtraReward.Value));
				_waitingEffect = false;
				_step = GiftsStep.RewardExtraOut;
				MasterAudio.PlaySoundAndForget("EpisodeReward");
				StartCoroutine(WaitAndDoAction(1f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.RewardExtraOut)
		{
			if (_cpd.DragonUnlocked == -1)
			{
				iTween.MoveBy(_extraReward, iTween.Hash("amount", Vector3.up * 0.05f, "time", 2f, "easetype", "easeInOutQuad", "looptype", "pingpong"));
				UnityEngine.Object.Destroy(_extraReward.GetComponent<GiftAppearEffect>());
				_waitingEffect = false;
				_step = GiftsStep.Done;
				ShowFinalButtons(1.5f);
				DoAction();
				return;
			}
			RewardRecievedLabel.gameObject.SetActive(false);
			iTween.MoveTo(_reward.gameObject, iTween.Hash("position", ExtraRewardDest.transform, "time", 1f, "easetype", "easeOutCubic"));
			ExplanationLabel.gameObject.SetActive(false);
			iTween.MoveTo(ExtraRewardRecievedLabel.gameObject, iTween.Hash("position", RewardRecievedPivot.transform, "time", 1f, "easetype", "easeOutCubic"));
			UnityEngine.Object.Destroy(_extraReward.GetComponent<GiftAppearEffect>());
			PlaceEpisodeRewardEffect placeEpisodeRewardEffect2 = _extraReward.AddComponent<PlaceEpisodeRewardEffect>();
			placeEpisodeRewardEffect2.Init(RewardDest, 1f, 10);
			placeEpisodeRewardEffect2.OnFinishAction = delegate
			{
				_waitingEffect = false;
				iTween.MoveBy(_extraReward, iTween.Hash("amount", Vector3.up * 0.05f, "time", 2f, "easetype", "easeInOutQuad", "looptype", "pingpong"));
				_step = GiftsStep.DragonIn;
				StartCoroutine(WaitAndDoAction(0.5f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.CardIn)
		{
			CampaignPhaseData campaignNext = GameData.Instance.GetCampaign(_cpd.CampaingNext);
			string cardName = campaignNext.CardName;
			bool flag = false;
			if (NodeMapHelper.IsPremiumEpisodeLock(_cpd.CampaingNext, UserState.Instance.GetCampaign(GAMEMODE.EPISODE, _cpd.CampaingNext)))
			{
				cardName = NodeMapHelper.SetupPremiumEpisodeCardName(cardName);
				flag = true;
			}
			UILabel[] componentsInChildren = CardTexture.gameObject.GetComponentsInChildren<UILabel>();
			UILabel uILabel = null;
			bool flag2 = false;
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				componentsInChildren[num].gameObject.SetActive(false);
			}
			for (int num2 = 0; num2 < componentsInChildren.Length; num2++)
			{
				if (componentsInChildren[num2].name.Contains("Premium") && flag && !flag2)
				{
					uILabel = componentsInChildren[num2];
					flag2 = true;
				}
				else if (!flag2)
				{
					uILabel = componentsInChildren[num2];
					flag2 = true;
				}
			}
			uILabel.gameObject.SetActive(campaignNext.IsAvailable);
			uILabel.SetKey(GameData.Instance.GetCampaign(_cpd.CampaingNext).Name, true);
			CardTexture.GetComponent<CardAssetReferenceComponent>().SetupCardTexture(cardName, "card_little_coming_soon");
			ExplanationLabel.gameObject.SetActive(false);
			WhiteFlare.Show(0.15f);
			UnlockChapterCardEffect unlockChapterCardEffect = CardTexture.gameObject.AddComponent<UnlockChapterCardEffect>();
			unlockChapterCardEffect.InitCardIn(1f, 5);
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), RewardSpawn.position - Vector3.forward, Quaternion.identity);
			unlockChapterCardEffect.OnCardInFinished = delegate
			{
				ExplanationLabel.gameObject.SetActive(true);
				ExplanationLabel.SetKey("tid_have_unlocked_episode");
				ChapterUnlockedLabel.gameObject.SetActive(campaignNext.IsAvailable);
				ChapterUnlockedLabel.SetKey(GameData.Instance.GetCampaign(_cpd.CampaingNext).Name);
				_waitingEffect = false;
				_step = GiftsStep.CardOut;
				MasterAudio.PlaySoundAndForget("EpisodeReward");
				StartCoroutine(WaitAndDoAction(1f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.CardOut)
		{
			ExplanationLabel.gameObject.SetActive(false);
			iTween.MoveTo(ChapterUnlockedLabel.gameObject, iTween.Hash("position", ChapterUnlockedPivot.transform, "time", 0.5f, "easetype", "easeOutQuad"));
			UnlockChapterCardEffect component = CardTexture.gameObject.GetComponent<UnlockChapterCardEffect>();
			component.InitCardOut(0.5f, CardDest);
			component.OnCardOutFinished = delegate
			{
				_waitingEffect = false;
				if (_cpd.GameModesToUnlock.Count == 0)
				{
					if (_cpd.ExtraReward != null)
					{
						_step = GiftsStep.RewardExtraIn;
					}
					else if (_cpd.DragonUnlocked != -1)
					{
						_step = GiftsStep.DragonIn;
					}
					else
					{
						_step = GiftsStep.Done;
						ShowFinalButtons(1.5f);
					}
				}
				else
				{
					_step = GiftsStep.Card2In;
				}
				iTween.MoveBy(CardTexture.gameObject, iTween.Hash("amount", Vector3.up * 0.05f, "time", 2f, "easetype", "easeInOutQuad", "looptype", "pingpong"));
				StartCoroutine(WaitAndDoAction(0.5f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.Card2In)
		{
			UnlockChapterCardEffect unlockChapterCardEffect2 = CardTexture.gameObject.AddComponent<UnlockChapterCardEffect>();
			unlockChapterCardEffect2.InitCardOut(1f, CardDest2);
			CardTexture2.GetComponent<CardAssetReferenceComponent>().SetupCardTexture(GameData.Instance.GetGameMode((GAMEMODE)(int)Enum.Parse(typeof(GAMEMODE), _cpd.GameModesToUnlock[0])).Card, "card_coming_soon");
			CardTexture2.gameObject.GetComponentInChildren<UILabel>().SetKey("tid_initScreen_title_" + _cpd.GameModesToUnlock[0], true);
			ExplanationLabel.gameObject.SetActive(false);
			WhiteFlare.Show(0.15f);
			UnlockChapterCardEffect unlockChapterCardEffect3 = CardTexture2.gameObject.AddComponent<UnlockChapterCardEffect>();
			unlockChapterCardEffect3.InitCardIn(1f, 5);
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), RewardSpawn.position - Vector3.forward, Quaternion.identity);
			unlockChapterCardEffect3.OnCardInFinished = delegate
			{
				ExplanationLabel.gameObject.SetActive(true);
				ExplanationLabel.SetKey("tid_have_unlocked_episode");
				GameModeUnlockedLabel.gameObject.SetActive(true);
				GameModeUnlockedLabel.SetKey("tid_initScreen_title_" + _cpd.GameModesToUnlock[0], true);
				_waitingEffect = false;
				_step = GiftsStep.Card2Out;
				MasterAudio.PlaySoundAndForget("EpisodeReward");
				StartCoroutine(WaitAndDoAction(1f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.Card2Out)
		{
			ExplanationLabel.gameObject.SetActive(false);
			ChapterUnlockedLabel.gameObject.SetActive(false);
			iTween.MoveTo(GameModeUnlockedLabel.gameObject, iTween.Hash("position", ChapterUnlockedPivot.transform, "time", 0.5f, "easetype", "easeOutQuad"));
			UnlockChapterCardEffect component2 = CardTexture2.gameObject.GetComponent<UnlockChapterCardEffect>();
			component2.InitCardOut(0.5f, CardDest);
			component2.OnCardOutFinished = delegate
			{
				_waitingEffect = false;
				if (_cpd.ExtraReward != null)
				{
					_step = GiftsStep.RewardExtraIn;
				}
				else if (_cpd.DragonUnlocked != -1)
				{
					_step = GiftsStep.DragonIn;
				}
				else
				{
					_step = GiftsStep.Done;
					ShowFinalButtons(1.5f);
				}
				iTween.MoveBy(CardTexture2.gameObject, iTween.Hash("amount", Vector3.up * 0.05f, "time", 2f, "easetype", "easeInOutQuad", "looptype", "pingpong"));
				StartCoroutine(WaitAndDoAction(0.5f, delegate
				{
					DoAction();
				}));
			};
			_waitingEffect = true;
		}
		else if (_step == GiftsStep.DragonIn)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn_small"), DragonSpawn.transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject;
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			gameObject.transform.position -= Vector3.up * 0.5f;
			gameObject.transform.position -= Vector3.forward * 0.2f;
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), RewardSpawn.position - Vector3.forward, Quaternion.identity);
			DragonData dragonById = GameData.Instance.GetDragonById(_cpd.DragonUnlocked);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(dragonById.PrefabGUIName), DragonSpawn.transform.position, DragonSpawn.transform.rotation) as GameObject;
			gameObject2.transform.localScale = Vector3.zero;
			gameObject2.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			iTween.ScaleTo(gameObject2, iTween.Hash("scale", DragonDest.localScale, "time", 2f));
			AnimatorTriggerEvent animatorTriggerEvent = gameObject2.AddComponent<AnimatorTriggerEvent>();
			animatorTriggerEvent.TriggerName = "LevelUp";
			_step = GiftsStep.Done;
			StartCoroutine(WaitAndDoAction(2f, delegate
			{
				MasterAudio.PlaySoundAndForget("EpisodeReward");
				ExplanationLabel.gameObject.SetActive(true);
				ExplanationLabel.SetKey("tid_have_unlocked_dragon");
			}));
			ShowFinalButtons(3f);
		}
	}

	private void ShowFinalButtons(float time)
	{
		StartCoroutine(WaitAndDoAction(time, delegate
		{
			TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.DRAGON_BUY);
			BuyDragonButton.gameObject.SetActive(true);
			if (TutorialManager.Instance != null && !TutorialManager.Instance.IsTutorialActive())
			{
				UIController.Instance.UnLockBackButton();
			}
			ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kRewardEndScreen);
		}));
	}

	public CampaignPhaseData GetCurrentCampaign()
	{
		return _cpd;
	}

	public void Exit()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		bool asBool = GameData.Instance.GetGlobalByKey("tutorial_fast_track_direct_lobby").AsBool;
		if (TutorialManager.Instance != null && (!TutorialManager.Instance.IsTutorialActive() || asBool))
		{
			if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.DRAGON_BUY) && asBool)
			{
				GameData.Instance.GameMode = GAMEMODE.NONE;
				TutorialManager.Instance.ThrowEvent();
			}
			GameData.Instance.CurrentEpisodeId = string.Empty;
		}
		StartCoroutine(WaitAndDoAction(0.2f, delegate
		{
			ServiceLocator.Instance.LoadInitScreen();
		}));
	}

	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
	}
}
