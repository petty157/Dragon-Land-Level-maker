using System;

namespace SocialPoint.Notifications
{
	public interface INotificationServices
	{
		void Schedule(Notification notif);

		void ClearReceived();

		void CancelPending();

		void RegisterForRemote();

		void RegisterPushToken(Action<string> action);
	}
}
