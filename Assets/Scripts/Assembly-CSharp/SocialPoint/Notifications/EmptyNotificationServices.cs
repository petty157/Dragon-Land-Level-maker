using System;

namespace SocialPoint.Notifications
{
	public class EmptyNotificationServices : INotificationServices
	{
		public void Schedule(Notification notif)
		{
		}

		public void ClearReceived()
		{
		}

		public void CancelPending()
		{
		}

		public void RegisterForRemote()
		{
		}

		public void RegisterPushToken(Action<string> action)
		{
		}
	}
}
