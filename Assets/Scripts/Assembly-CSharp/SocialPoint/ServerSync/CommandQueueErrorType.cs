namespace SocialPoint.ServerSync
{
	public enum CommandQueueErrorType
	{
		HttpResponse = 0,
		InvalidJson = 1,
		ResponseJson = 2,
		SessionLost = 3,
		OutOfSync = 4,
		Exception = 5,
		ClockChange = 6
	}
}
