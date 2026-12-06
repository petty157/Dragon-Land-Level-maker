using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Podium : MonoBehaviour
{
	private const float kWaitTimeBeforeChangingScene = 0.4f;

	public GameObject[] CharactersLocator;

	public float[] AnimationTimes;

	private GameObject[] _characters;

	public GameObject frameName;

	public GameObject framePosition;

	public GameObject framePoints;

	public GameObject frameGold;

	public GameObject frameGems;

	public UILabel nameLabel;

	public UILabel positionLabel;

	public UISprite medalSprite;

	public UILabel pointsLabel;

	public UILabel goldLabel;

	public UILabel gemsLabel;

	public GameObject box;

	public UIButton ButtonNext;

	public UIButton ButtonPlayAgain;

	public UIButton CloseButton;

	public UIButton ButtonFriend1;

	public UIButton ButtonFriend2;

	public UIButton ButtonFriend3;

	public UIButton ButtonFriend4;

	public GameObject blocker;

	public PodiumAddFriend first;

	public PodiumAddFriend second;

	public PodiumAddFriend third;

	public PodiumAddFriend fourth;

	private UILabel _playerLabel;

	public string playerName;

	public GameObject particleToExplodeHeart;

	public GameObject heartsGameObject;

	private bool showed;

	public float _timeToStartHeartAnimation = 0.01f;

	public float _timeToFadeHeartPlusAnimation = 0.2f;

	public float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	public float _timeToMoveHeartAnimation = 0.5f;

	public float _timeToExplodeHeartAnimation = 0.3f;

	public Vector3 _scaleHeart = new Vector3(3f, 3f, 3f);

	private void Start()
	{
		PodiumCreator podiumCreator = Object.FindObjectOfType<PodiumCreator>();
		CharactersLocator = new GameObject[4];
		CharactersLocator[0] = podiumCreator.GoldMedalLocator;
		CharactersLocator[1] = podiumCreator.SilverMedalLocator;
		CharactersLocator[2] = podiumCreator.BronzeMedalLocator;
		CharactersLocator[3] = podiumCreator.WoodMedalLocator;
		box = podiumCreator.Box;
		if (NetworkGameInfo.Instance != null && !GameData.Instance.IsAnyTournamentActive() && ButtonPlayAgain != null)
		{
			ButtonPlayAgain.isEnabled = false;
		}
		SetupInfo();
		List<Pair<int, int>> ranking = NetworkGameInfo.Instance.Ranking;
		if (ranking != null && !ranking.Count.Equals(0))
		{
			ranking.Sort((Pair<int, int> p1, Pair<int, int> p2) => p1.Second.CompareTo(p2.Second));
			_characters = new GameObject[ranking.Count];
			for (int num = 0; num < _characters.Length; num++)
			{
				int dragonId = NetworkGameInfo.Instance.Dragons[ranking[num].First];
				int skinId = NetworkGameInfo.Instance.Skins[ranking[num].First];
				DragonPrefabReferenceHelper.SetupDragonAndSkin(ref dragonId, ref skinId);
				_characters[num] = Object.Instantiate(Resources.Load(GameData.Instance.GetDragonById(dragonId).PrefabGUIName)) as GameObject;
				_characters[num].GetComponent<SkinEffect>().LoadDefaultShader = true;
				_characters[num].GetComponent<SkinEffect>().ApplySkin(dragonId, skinId);
				_characters[num].transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("Default"));
			}
			_characters[0].tag = "Player";
			PlaceCharacters();
			AnimateCharacters();
			MasterAudio.StopAllPlaylists();
			MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
			MasterAudio.StartPlaylist("MultiplayerPodium");
			playerName = HttpConnectionManager.Instance.GetUserName();
			nameLabel.SetText(playerName);
		}
	}

	public void EnableButtons(bool enable)
	{
		if (ButtonFriend1 != null)
		{
			ButtonFriend1.isEnabled = enable;
		}
		if (ButtonFriend2 != null)
		{
			ButtonFriend2.isEnabled = enable;
		}
		if (ButtonFriend3 != null)
		{
			ButtonFriend3.isEnabled = enable;
		}
		if (ButtonFriend4 != null)
		{
			ButtonFriend4.isEnabled = enable;
		}
		if (ButtonPlayAgain != null)
		{
			ButtonPlayAgain.isEnabled = enable;
		}
		if (CloseButton != null)
		{
			CloseButton.isEnabled = enable;
		}
		if (ButtonNext != null)
		{
			ButtonNext.isEnabled = enable;
		}
	}

	private void SetupInfo()
	{
		int num = ((NetworkGameInfo.Instance.RankingPos == -1) ? 4 : NetworkGameInfo.Instance.RankingPos);
		positionLabel.SetKey(DLUtils.GetPositionString(num));
		SetMedalSprite(num);
		MultiplayerRewardData multiplayerRewardData = UserState.Instance.SetupTournamentRewardData(num);
		goldLabel.GetComponent<UILabel>().SetText("+" + PrototypeHelper.FormatValueWithPoints(multiplayerRewardData.RewardResource.Value));
		pointsLabel.SetText("+" + PrototypeHelper.FormatValueWithPoints(multiplayerRewardData.Points));
		bool winnerReceivedGem = NetworkGameInfo.Instance.WinnerReceivedGem;
		gemsLabel.SetText((!winnerReceivedGem) ? "0" : "1");
		StartCoroutine(StartGemAnimation(winnerReceivedGem, num));
		foreach (Pair<int, int> item in NetworkGameInfo.Instance.Ranking)
		{
			bool user = item.Second == num;
			if (item.Second == 1)
			{
				first.SetInfoAndColor(item.First, user);
				first.playerName = NetworkGameInfo.Instance.NameByID[item.First];
				first.playerID = NetworkGameInfo.Instance.BackendByID[item.First];
				first.levelPlayer = NetworkGameInfo.Instance.Levels[item.First];
			}
			if (item.Second == 2)
			{
				second.SetInfoAndColor(item.First, user);
				second.playerName = NetworkGameInfo.Instance.NameByID[item.First];
				second.playerID = NetworkGameInfo.Instance.BackendByID[item.First];
				second.levelPlayer = NetworkGameInfo.Instance.Levels[item.First];
			}
			if (item.Second == 3)
			{
				third.SetInfoAndColor(item.First, user);
				third.playerName = NetworkGameInfo.Instance.NameByID[item.First];
				third.playerID = NetworkGameInfo.Instance.BackendByID[item.First];
				third.levelPlayer = NetworkGameInfo.Instance.Levels[item.First];
			}
			if (item.Second == 4)
			{
				fourth.SetInfoAndColor(item.First, user);
				fourth.playerName = NetworkGameInfo.Instance.NameByID[item.First];
				fourth.playerID = NetworkGameInfo.Instance.BackendByID[item.First];
				fourth.levelPlayer = NetworkGameInfo.Instance.Levels[item.First];
			}
			else if (item.Second != 5)
			{
			}
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(GoToNodeMap);
		}
	}

	private void SetUIAnimation()
	{
		frameGems.GetComponent<UISprite>().alpha = 0f;
		MoveUIAnimation(frameName, 0.4f, 2.5f);
		MoveUIAnimation(framePosition, 0.4f, 2.6f);
		MoveUIAnimation(framePoints, 0.4f, 2.7f);
		MoveUIAnimation(frameGold, 0.4f, 2.8f);
	}

	private void SetGemsAnimation()
	{
		TweenAlpha tweenAlpha = TweenAlpha.Begin(frameGems, 0.05f, 1f);
		tweenAlpha.method = UITweener.Method.EaseOut;
		tweenAlpha.from = 0f;
		tweenAlpha.delay = 0.1f;
		MoveUIAnimation(frameGems, 0.4f, 0.1f);
	}

	private void MoveUIAnimation(GameObject frame, float time, float delay)
	{
		frame.transform.localPosition = new Vector3(frameName.GetComponent<UISprite>().width, frame.transform.localPosition.y);
		TweenPosition tweenPosition = TweenPosition.Begin(frame, time, new Vector3(0f, frame.transform.localPosition.y));
		tweenPosition.method = UITweener.Method.EaseOut;
		tweenPosition.from = new Vector3(frameName.GetComponent<UISprite>().width, frame.transform.localPosition.y);
		tweenPosition.delay = delay;
	}

	private void SetMedalSprite(int ranking)
	{
		switch (ranking)
		{
		case 1:
			medalSprite.spriteName = "ic-medal1-gold";
			break;
		case 2:
			medalSprite.spriteName = "ic-medal2-silver";
			break;
		case 3:
			medalSprite.spriteName = "ic-medal3-bronze";
			break;
		default:
			medalSprite.spriteName = "ic-medal4-wood";
			break;
		}
	}

	public void ShowAddFriends()
	{
		showed = !showed;
		if (!first.playerName.Equals(playerName))
		{
			first.gameObject.SetActive(showed);
			first.Init();
		}
		if (!second.playerName.Equals(playerName))
		{
			second.gameObject.SetActive(showed);
			second.Init();
		}
		if (!third.playerName.Equals(playerName))
		{
			third.gameObject.SetActive(showed);
			third.Init();
		}
		if (!fourth.playerName.Equals(playerName))
		{
			fourth.gameObject.SetActive(showed);
			fourth.Init();
		}
	}

	private void PlaceCharacters()
	{
		for (int i = 0; i < _characters.Length && i < CharactersLocator.Length; i++)
		{
			if (_characters[i] != null && CharactersLocator[i] != null)
			{
				_characters[i].transform.position = CharactersLocator[i].transform.position;
				_characters[i].transform.rotation = CharactersLocator[i].transform.rotation;
			}
		}
	}

	private void AnimateCharacters()
	{
		for (int i = 0; i < _characters.Length && i < AnimationTimes.Length; i++)
		{
			if (AnimationTimes[i] > 0f)
			{
				StartCoroutine(AnimateCharacter(_characters[i], AnimationTimes[i]));
			}
		}
	}

	private IEnumerator AnimateCharacter(GameObject character, float time)
	{
		if (!(character != null))
		{
			yield break;
		}
		Animator animator = character.GetComponentInChildren<Animator>();
		if (animator != null)
		{
			while (true)
			{
				yield return new WaitForSeconds(Random.Range(time, time * 2f));
				animator.SetTrigger("LevelUp");
			}
		}
	}

	private IEnumerator StartGemAnimation(bool hasGem, int rankingPos)
	{
		SetUIAnimation();
		yield return new WaitForSeconds(4f);
		DestroyBox(hasGem);
		if (hasGem && rankingPos == 1)
		{
			SetGemsAnimation();
		}
	}

	public void PlayAgain()
	{
		if (UserState.Instance.HasNoLives)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(GoToNodeMap);
			return;
		}
		EnableButtons(false);
		UIController.Instance.UnRegisterBackButton();
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		NetworkGameInfo.Instance.ClearGameObjects();
		StartCoroutine(onReplayClicked());
	}

	public void PlayNext()
	{
		UIController.Instance.UnRegisterBackButton();
		EnableButtons(false);
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		NetworkGameInfo.Instance.ClearGameObjects();
		SharedDataDragon.Instance.OpenPopupAfterEvent(true);
		SharedDataDragon.Instance.OpenMultiplayerLobby();
		ServiceLocator.Instance.LoadInitScreen();
	}

	public void GoToNodeMap()
	{
		UIController.Instance.LockBackButton();
		EnableButtons(false);
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		NetworkGameInfo.Instance.ClearGameObjects();
		SharedDataDragon.Instance.OpenPopupAfterEvent(true);
		ServiceLocator.Instance.LoadInitScreen();
	}

	private void DestroyBox(bool giveGem)
	{
		Object.Destroy(Object.Instantiate(Resources.Load("Particle box break"), box.transform.position, Quaternion.LookRotation(Vector3.up)), 3f);
		SpawnSmoke();
		if (giveGem)
		{
			SpawnGem();
		}
		Object.Destroy(box);
	}

	private void SpawnSmoke()
	{
		Object.Instantiate(Resources.Load("PFX_CartoonSpawn_small"), box.transform.position, Quaternion.identity);
	}

	private void SpawnGem()
	{
		GameObject gameObject = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("Collectable_Gem", ResourcesFolderPathHelper.COLLECTABLES))) as GameObject;
		gameObject.name = "FakeGem";
		gameObject.GetComponent<CollectableGem>().enabled = false;
		gameObject.transform.position = box.transform.position;
		gameObject.transform.localRotation = Quaternion.Euler(51.86f, -22f, 0f);
	}

	private IEnumerator onReplayClicked(bool showAnimation = true)
	{
		HeartLivesTime heartLivesTime = heartsGameObject.GetComponent<HeartLivesTime>();
		GameObject movingLife = heartLivesTime.GetHeartsForFade();
		yield return new WaitForSeconds(_timeToStartHeartAnimation);
		TweenAlpha.Begin(movingLife, _timeToFadeHeartPlusAnimation, 1f);
		yield return new WaitForSeconds(_timeToFadeHeartPlusAnimation);
		float _timeTowait = ((!(_timeToMoveHeartAnimationWhileScaling > 0f)) ? 0f : Mathf.Min(_timeToMoveHeartAnimationWhileScaling, _timeToMoveHeartAnimation));
		iTween.ScaleTo(movingLife, iTween.Hash("scale", _scaleHeart, "time", _timeToMoveHeartAnimation * 0.5f, "easetype", "linear", "looptype", "pingPong"));
		yield return new WaitForSeconds(_timeTowait);
		float _finalTimetoMove = _timeToMoveHeartAnimation - _timeTowait;
		Vector3 finalPosition = ButtonPlayAgain.transform.position;
		iTween.MoveTo(movingLife, iTween.Hash("position", finalPosition, "time", _finalTimetoMove, "islocal", false, "easetype", "linear"));
		yield return new WaitForSeconds(_finalTimetoMove);
		GameObject particle = Object.Instantiate(particleToExplodeHeart);
		particle.transform.parent = movingLife.transform;
		particle.transform.ChangeLayerAndChildrens(movingLife.layer);
		particle.transform.localPosition = new Vector3(0f, 0f, -50f);
		particle.transform.localScale = new Vector3(1f, 1f, 1f);
		particle.transform.localRotation = Quaternion.identity;
		TweenAlpha.Begin(movingLife, 0.2f, 0f);
		yield return new WaitForSeconds(_timeToExplodeHeartAnimation + 0.4f);
		heartLivesTime.ReleaseHeartsForFade();
		if (particle != null)
		{
			Object.Destroy(particle);
		}
		ServiceLocator.Instance.LoadingManager.LoadLevel("MultiplayerLobbyMatchmaking4Players");
	}
}
