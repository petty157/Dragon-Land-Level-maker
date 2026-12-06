public class NotificationData
{
	public string Id { get; private set; }

	public string TextId { get; private set; }

	public double ExtraTime { get; private set; }

	public string TitleTextId { get; private set; }

	public bool Enabled { get; private set; }

	public NotificationData(string id, string textId, string titleTextId, double extraTime, bool enabled)
	{
		Id = id;
		TextId = textId;
		ExtraTime = extraTime;
		TitleTextId = titleTextId;
		Enabled = enabled;
	}
}
