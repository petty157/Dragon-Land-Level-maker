public class AndroidAchievement : ISendAchievement
{
	public override void DoAchievement(Achievement type, string id)
	{
		Apk03SettingsRuntime.NotifyStockAchievement((int)type, id);
		double percent = 100.0;
		HttpConnectionManager.Instance.DoAchievementGooglePlay(id, percent);
	}
}
