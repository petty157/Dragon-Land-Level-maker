public class IosAchievement : ISendAchievement
{
	public override void DoAchievement(Achievement type, string id)
	{
		double percent = 100.0;
		HttpConnectionManager.Instance.DoAchievement(id, percent);
	}
}
