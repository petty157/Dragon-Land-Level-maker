using System.Collections.Generic;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Notifications
{
	public class AndroidNotificationServices : BaseNotificationServices
	{
		private const string PlayerPrefsIdsKey = "AndroidNotificationScheduledList";

		private const string FullClassName = "es.socialpoint.unity.notification.NotificationBridge";

		private List<int> _notifications = new List<int>();

		private AndroidJavaClass _notifClass;

		public AndroidNotificationServices(MonoBehaviour behaviour, ICommandQueue commandqueue)
			: base(behaviour, commandqueue)
		{
			if (Application.platform != RuntimePlatform.Android)
			{
				_notifClass = null;
				return;
			}
			_notifClass = new AndroidJavaClass("es.socialpoint.unity.notification.NotificationBridge");
		}

		private int ColorToInt(Color c)
		{
			return ((int)(c.r * 255f) << 16) + ((int)(c.g * 255f) << 8) + (int)(c.b * 255f);
		}

		public override void Schedule(Notification notif)
		{
			if (_notifClass != null)
			{
				_notifClass.CallStatic("schedule", 0, notif.FireDelay, notif.Title, notif.Message);
			}
		}

		public override void ClearReceived()
		{
			_notifications.Clear();
			if (_notifClass != null)
			{
				_notifClass.CallStatic("clearReceived");
			}
		}

		public override void CancelPending()
		{
			if (_notifClass != null)
			{
				_notifClass.CallStatic("cancelPending");
			}
		}

		public override void RegisterForRemote()
		{
			if (_notifClass != null)
			{
				_notifClass.CallStatic("registerForRemote");
				WaitForRemoteToken(() => _notifClass.CallStatic<string>("getNotificationToken", new object[0]));
			}
		}
	}
}
