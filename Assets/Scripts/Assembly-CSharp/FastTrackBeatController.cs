using System.Collections.Generic;
using UnityEngine;

public class FastTrackBeatController : MonoBehaviour
{
	public enum FTBC_STATE
	{
		IN = 0,
		SHOW = 1,
		OUT = 2
	}

	public UILabel pointsLabel;

	public FriendPortrait thumbnail;

	public GameObject inPos;

	public GameObject outPos;

	private List<RankingCellData> rankingList;

	private TweenPosition _twp;

	private FTBC_STATE state = FTBC_STATE.SHOW;

	private static int playerPoints;

	private void Start()
	{
#if UNITY_EDITOR
		// Private gameplay has no social ranking opponent; the authentic score HUD remains.
		if (DL_LocalGameplayData.Active) { gameObject.SetActive(false); return; }
#endif
		rankingList = new List<RankingCellData>(GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS));
		RemoveRecursivePlayer();
		SetNewInfo();
	}

	private void SetNewInfo()
	{
		if (rankingList.Count > 0)
		{
			thumbnail.SetFriend(rankingList[rankingList.Count - 1].provider, rankingList[rankingList.Count - 1].externalID.ToString());
			int num = UserState.Instance.MicroSeriesMaxCoinsPerSession;
			if (UserState.Instance.IsMicroSerieActive())
			{
				num += UserState.Instance.GetCurrentMicroSerie().CoinsCollected;
			}
			num += GameController.instance.GetCoins();
			UpdateScore(num);
		}
		else
		{
			pointsLabel.gameObject.SetActive(false);
			if (HttpConnectionManager.Instance.FacebookIsConnected())
			{
				thumbnail.SetFriend("fb", HttpConnectionManager.Instance.GetExternalIDGivenProvider("fb"));
			}
			else if (HttpConnectionManager.Instance.GameCenterIsConnected())
			{
				thumbnail.SetFriend("gc", HttpConnectionManager.Instance.GetExternalIDGivenProvider("gc"));
			}
			else if (HttpConnectionManager.Instance.GooglePlayIsConnected())
			{
				thumbnail.SetFriend("gp", HttpConnectionManager.Instance.GetExternalIDGivenProvider("gp"));
			}
			else
			{
				TextureDownloader textureDownloader = thumbnail.gameObject.AddComponent<TextureDownloader>();
				thumbnail.enabled = false;
				textureDownloader.LoadingSprite = thumbnail.LoadingObj;
				textureDownloader.TextureObject = thumbnail.PortraitTexture;
				textureDownloader.SetTexture("dragon_no_thumbnail");
			}
		}
		ChangeState(FTBC_STATE.IN);
	}

	public void UpdateScore(int score)
	{
		if (rankingList != null && rankingList.Count > 0 && state != FTBC_STATE.OUT)
		{
			int num = rankingList[rankingList.Count - 1].points - score;
			pointsLabel.SetText(num.ToString());
			if (num <= 0)
			{
				ChangeState(FTBC_STATE.OUT);
			}
		}
	}

	private void OnFinishIn()
	{
		ChangeState(FTBC_STATE.SHOW);
	}

	private static bool HasLessPointsThanPlayer(RankingCellData rcd)
	{
		return playerPoints >= rcd.points;
	}

	private void RemoveRecursivePlayer()
	{
		int num = UserState.Instance.MicroSeriesMaxCoinsPerSession;
		if (UserState.Instance.IsMicroSerieActive())
		{
			num += UserState.Instance.GetCurrentMicroSerie().CoinsCollected;
		}
		num += GameController.instance.GetCoins();
		playerPoints = num;
		rankingList.RemoveAll(HasLessPointsThanPlayer);
	}

	private void OnFinishOut()
	{
		RemoveRecursivePlayer();
		SetNewInfo();
		ChangeState(FTBC_STATE.IN);
	}

	private void ChangeState(FTBC_STATE aState)
	{
		state = aState;
		switch (state)
		{
		case FTBC_STATE.IN:
			if (_twp != null)
			{
				Object.DestroyImmediate(_twp);
				_twp = null;
			}
			_twp = TweenPosition.Begin(thumbnail.gameObject, 0.1f, inPos.transform.localPosition);
			_twp.from = outPos.transform.localPosition;
			_twp.AddOnFinished(OnFinishIn);
			break;
		case FTBC_STATE.OUT:
			if (_twp != null)
			{
				Object.DestroyImmediate(_twp);
				_twp = null;
			}
			_twp = TweenPosition.Begin(thumbnail.gameObject, 0.1f, outPos.transform.localPosition);
			_twp.from = inPos.transform.localPosition;
			_twp.AddOnFinished(OnFinishOut);
			break;
		case FTBC_STATE.SHOW:
			break;
		}
	}
}
