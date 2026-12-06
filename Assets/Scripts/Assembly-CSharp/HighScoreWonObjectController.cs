using UnityEngine;

public class HighScoreWonObjectController : MonoBehaviour
{
	public GameObject WonObject;

	public GameObject SoCloseObject;

	public UILabel GemLabel;

	public UILabel CoinLabel;

	public UILabel DescLabel;

	public GameObject Confetti;

	public void Init(int value, bool won, bool withConfetti)
	{
		WonObject.SetActive(won);
		SoCloseObject.SetActive(!won);
		Confetti.SetActive(withConfetti);
		string text = PrototypeHelper.FormatValueWithPoints(value);
		GemLabel.SetText(text + "x");
		CoinLabel.SetText(text);
		DescLabel.SetKey((!won) ? "tid_high_score_so_close" : "tid_high_score_won");
	}
}
