using System;
using System.Collections;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.ServerSync;
using UnityEngine;

namespace SocialPoint.Notifications
{
	public abstract class BaseNotificationServices : INotificationServices
	{
		protected delegate string PollPushNotificationToken();

		private const string kPushTokenKey = "notifications_push_token";

		private Action<string> _onDeviceTokenSend;

		private MonoBehaviour _behaviour;

		private ICommandQueue _commandQueue;

		private string _pushToken;

		public BaseNotificationServices(MonoBehaviour behaviour, ICommandQueue commandqueue = null)
		{
			if (behaviour == null)
			{
				throw new ArgumentNullException("behaviour", "behaviour cannot be null or empty!");
			}
			_behaviour = behaviour;
			_commandQueue = commandqueue;
		}

		protected void WaitForRemoteToken(PollPushNotificationToken pollDelegate)
		{
			_behaviour.StartCoroutine(CheckPushNotificationToken(pollDelegate));
		}

		private IEnumerator CheckPushNotificationToken(PollPushNotificationToken pollDelegate)
		{
			while (_pushToken == null)
			{
				_pushToken = pollDelegate();
				yield return null;
			}
			SendPushToken(_pushToken);
			SendDeviceToken(_pushToken);
		}

		private void SendPushToken(string pushToken)
		{
			string text = PlayerPrefs.GetString("notifications_push_token");
			if (_commandQueue == null || string.IsNullOrEmpty(pushToken) || !(pushToken != text))
			{
				return;
			}
			_commandQueue.Add(new PushEnabledCommand(pushToken), delegate(Command cmd, Error err, Attr attr)
			{
				if (Error.IsNullOrEmpty(err))
				{
					PlayerPrefs.SetString("notifications_push_token", pushToken);
				}
			});
		}

		public void RegisterPushToken(Action<string> action)
		{
			_onDeviceTokenSend = (Action<string>)Delegate.Combine(_onDeviceTokenSend, action);
		}

		public void SendDeviceToken(string token)
		{
			if (_onDeviceTokenSend != null)
			{
				_onDeviceTokenSend(token);
			}
		}

		public abstract void Schedule(Notification notif);

		public abstract void ClearReceived();

		public abstract void CancelPending();

		public abstract void RegisterForRemote();
	}
}
