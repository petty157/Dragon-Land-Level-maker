using System;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Notifications
{
	public abstract class NotificationManager : IDisposable
	{
		private IAppEvents _appEvents;

		private List<Notification> _notifications = new List<Notification>();

		public INotificationServices Services { get; private set; }

		public NotificationManager(MonoBehaviour behaviour, IAppEvents appEvents, ICommandQueue commandQueue)
		{
			if (behaviour == null)
			{
				throw new ArgumentNullException("behaviour", "behaviour cannot be null or empty!");
			}
			if (appEvents == null)
			{
				throw new ArgumentNullException("appEvents", "appEvents cannot be null or empty!");
			}
			_appEvents = appEvents;
			// PC / Editor: never touch Android JNI (build target may still define UNITY_ANDROID).
			if (Application.platform == RuntimePlatform.Android)
			{
				Services = new AndroidNotificationServices(behaviour, commandQueue);
			}
			else
			{
				Services = new EmptyNotificationServices();
			}
			Init();
		}

		public NotificationManager(INotificationServices services, IAppEvents appEvents)
		{
			_appEvents = appEvents;
			Services = services;
			Init();
		}

		private void Init()
		{
			if (Services == null)
			{
				throw new ArgumentNullException("services", "services cannot be null or empty!");
			}
			if (_appEvents == null)
			{
				throw new ArgumentNullException("appEvents", "appEvents cannot be null or empty!");
			}
			_appEvents.RegisterWillGoBackground(-50, OnGoToBackground);
			_appEvents.WasOnBackground += OnComeFromBackground;
			_appEvents.WasCovered += OnComeFromBackground;
			_appEvents.ApplicationQuit += OnGoToBackground;
			Reset();
		}

		public virtual void Dispose()
		{
			_appEvents.UnregisterWillGoBackground(OnGoToBackground);
			_appEvents.WasOnBackground -= OnComeFromBackground;
			_appEvents.WasCovered -= OnComeFromBackground;
			_appEvents.ApplicationQuit -= OnGoToBackground;
		}

		protected virtual void AddGameNotifications()
		{
		}

		[Obsolete("Use AddNotification(Notification notification)")]
		protected void AddNotification(string action, string message, DateTime dateTime, int numBadge = 0)
		{
			Notification notification = new Notification();
			notification.Title = action;
			notification.Message = message;
			notification.FireDate = dateTime;
			AddNotification(notification);
		}

		[Obsolete("Use AddNotification(Notification notification)")]
		protected void AddNotification(string action, string message, long timeStamp, int numBadge = 0)
		{
			AddNotification(action, message, timeStamp.ToDateTime(), numBadge);
		}

		protected void AddNotification(Notification notification)
		{
			_notifications.Add(notification);
		}

		private void Reset()
		{
			Services.CancelPending();
			Services.ClearReceived();
		}

		public void RegisterForRemote()
		{
			Services.RegisterForRemote();
		}

		private void OnGoToBackground()
		{
			AddGameNotifications();
			foreach (Notification notification in _notifications)
			{
				Services.Schedule(notification);
			}
			_notifications.Clear();
		}

		private void OnComeFromBackground()
		{
			Reset();
		}
	}
}
