using UnityEngine;

public class HighScoreNumController : MonoBehaviour
{
	public UILabel scoreLabel;

	public GameObject star1;

	public GameObject star2;

	public void Init(int score, bool highScore, bool modifiyColor = true)
	{
		if (highScore)
		{
			scoreLabel.SetKey("tid_high_score_your_newscore", false, PrototypeHelper.FormatValueWithPoints(score));
		}
		else
		{
			scoreLabel.SetKey("tid_high_score_your_score", false, PrototypeHelper.FormatValueWithPoints(score));
		}
		star1.SetActive(highScore);
		star2.SetActive(highScore);
	}
}
