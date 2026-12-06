using UnityEngine;

public class HighScoreTimeController : MonoBehaviour
{
	public UILabel timeLabel;

	private void Update()
	{
		if (UserState.Instance.GetTimeToResetMicroSerie() > 0)
		{
			timeLabel.SetKey("tid_time_left", false, PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.GetTimeToResetMicroSerie()));
		}
		else
		{
			timeLabel.Clear();
		}
	}
}
