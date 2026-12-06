using UnityEngine;

public class HighScoreInGameController : MonoBehaviour
{
	public UILabel CoinLabel;

	public UILabel CoinToGemLabel;

	public UISprite CoinToGemSprite;

	public UILabel CoinToGemLabelAt;

	public UILabel CoinToGemAllCleared;

	public FastTrackBeatController FTBeatController;

	private void Start()
	{
		SetCoins(UserState.Instance.MicroSeriesMaxCoinsPerSession);
		SetCoinRemaining();
	}

	public void SetCoins(int coins)
	{
		CoinLabel.SetKey("tid_high_score_score_card", false, PrototypeHelper.FormatValueWithPoints(coins));
		FTBeatController.UpdateScore(coins);
	}

	public void SetCoinRemaining()
	{
		bool flag = UserState.Instance.AllMicroLevelWaypointsAreCleared();
		CoinToGemSprite.spriteName = UserState.Instance.GetNextWayPointSprite();
		CoinToGemLabel.gameObject.SetActive(!flag);
		CoinToGemSprite.gameObject.SetActive(!flag);
		CoinToGemLabelAt.gameObject.SetActive(!flag);
		CoinToGemAllCleared.gameObject.SetActive(flag);
		if (!flag)
		{
			CoinToGemLabelAt.SetKey("tid_at_points", false, PrototypeHelper.FormatValueWithPoints(UserState.Instance.GetCoinsToNextWaypointInGame()));
		}
	}
}
