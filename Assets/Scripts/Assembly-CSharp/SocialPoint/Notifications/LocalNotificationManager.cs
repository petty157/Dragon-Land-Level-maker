using System;
using SocialPoint.AppEvents;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Notifications
{
	[Obsolete("Use NotificationManager instead")]
	internal abstract class LocalNotificationManager : NotificationManager
	{
		public LocalNotificationManager(MonoBehaviour behaviour, IAppEvents appEvents, ICommandQueue commandQueue)
			: base(behaviour, appEvents, commandQueue)
		{
		}
	}
}
