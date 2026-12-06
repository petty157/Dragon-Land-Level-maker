using System;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Notifications;
using SocialPoint.ServerSync;
using UnityEngine;

public class DLNotificationManager : NotificationManager
{
	private const string _notificationOneLifeKey = "notif_local_one_life_refill";

	private const string _notificationAllLifeKey = "notif_local_all_lifes_ready";

	private const string _notificationDailyGoalKey = "notif_local_new_daily_goal";

	private const string _notificationBonusReadyKey = "notif_local_bonus_level_ready";

	private const string _notificationGiftReadyKey = "notif_local_gift_ready";

	private const string _notificationFreeSoftGachaReadyKey = "notif_local_soft_gacha_free_ready";

	private const string _notification24hNotPlayKey = "notif_local_appointment_24h";

	private const string _notification48hNotPlayKey = "notif_local_appointment_48h";

	private const string _notification72hNotPlayKey = "notif_local_appointment_72h";

	private const string _notification96hNotPlayKey = "notif_local_appointment_96h";

	private const string _notification120hNotPlayKey = "notif_local_appointment_120h";

	private const string _notification144hNotPlayKey = "notif_local_appointment_144h";

	private const string _notification168hNotPlayKey = "notif_local_appointment_168h";

	private const string _notificationFactoryReadyKey = "notif_local_factory_";

	private const string _notificationSendLiveKey = "notif_local_social_lifes_in_mail";

	private const string _notificationAskLiveKey = "notif_local_ask_live";

	private const string _notificationFriendRequestKey = "notif_local_friend_request";

	private long _testNotificationsTime = 10L;

	public bool TestNotifications { get; set; }

	public DLNotificationManager(MonoBehaviour monoBehaviour, IAppEvents appEvent, CommandQueue commandQueue)
		: base(monoBehaviour, appEvent, commandQueue)
	{
		TestNotifications = false;
	}

	protected override void AddGameNotifications()
	{
		if (!GameData.IsValid || !UserState.IsValid)
		{
			return;
		}
		if (TestNotifications)
		{
			SchedulleAllFakeNotifications();
			return;
		}
		if (!GameData.Instance.IsInfiniteLivesEnabled())
		{
			ScheduleLifeNotifications(GameData.Instance.GetNotifications());
		}
		ScheduleNotPlayingNotifications(GameData.Instance.GetNotifications());
		ScheduleFreeSoftGachaNotifications(GameData.Instance.GetNotifications());
	}

	public void SchedulleAllFakeNotifications()
	{
		Dictionary<string, NotificationData> notifications = GameData.Instance.GetNotifications();
		foreach (KeyValuePair<string, NotificationData> item in notifications)
		{
			CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(item.Value.TitleTextId), ServiceLocator.Instance.LocalizationManager.GetWord(item.Value.TextId), _testNotificationsTime);
		}
	}

	private void ScheduleLifeNotifications(Dictionary<string, NotificationData> notifications)
	{
		int num = UserState.Instance.MaxLivesToRegenerate - UserState.Instance.Lives;
		if (num <= 0)
		{
			return;
		}
		NotificationData notificationData = notifications["notif_local_one_life_refill"];
		NotificationData notificationData2 = notifications["notif_local_all_lifes_ready"];
		float nextLifeTimeLeft = UserState.Instance.GetNextLifeTimeLeft();
		float num2 = (float)GameData.Instance.RefillTime();
		if (notificationData.Enabled)
		{
			int num3 = num - 1;
			for (int i = 0; i < num3; i++)
			{
				CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TitleTextId), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TextId), (long)(nextLifeTimeLeft + num2 * (float)i));
			}
		}
		if (notificationData2.Enabled)
		{
			CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData2.TitleTextId), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData2.TextId), (long)(nextLifeTimeLeft + num2 * (float)(num - 1)));
		}
	}

	private void CreateTimeNotPlayingNotifications(string key, Dictionary<string, NotificationData> notifications)
	{
		if (notifications == null) return;
		NotificationData notificationData;
		if (notifications.TryGetValue(key, out notificationData) && notificationData != null && notificationData.Enabled)
		{
			CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TitleTextId), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TextId), (long)notificationData.ExtraTime);
		}
	}

	private void ScheduleNotPlayingNotifications(Dictionary<string, NotificationData> notifications)
	{
		CreateTimeNotPlayingNotifications("notif_local_appointment_24h", notifications);
		CreateTimeNotPlayingNotifications("notif_local_appointment_48h", notifications);
		CreateTimeNotPlayingNotifications("notif_local_appointment_72h", notifications);
		CreateTimeNotPlayingNotifications("notif_local_appointment_96h", notifications);
		CreateTimeNotPlayingNotifications("notif_local_appointment_120h", notifications);
		CreateTimeNotPlayingNotifications("notif_local_appointment_144h", notifications);
		CreateTimeNotPlayingNotifications("notif_local_appointment_168h", notifications);
		CreateGameCenterNotification(notifications);
	}

	private void CreateGameCenterNotification(Dictionary<string, NotificationData> notifications)
	{
		if (GameData.Instance.GetMessageData().ExistAskLiveMessage())
		{
			CreateTimeNotPlayingNotifications("notif_local_ask_live", notifications);
		}
		if (GameData.Instance.GetMessageData().ExistSendLiveMessage())
		{
			CreateTimeNotPlayingNotifications("notif_local_social_lifes_in_mail", notifications);
		}
		if (GameData.Instance.GetMessageData().ExistPetitionFriendMultiplayerMessage())
		{
			CreateTimeNotPlayingNotifications("notif_local_friend_request", notifications);
		}
	}

	private void ScheduleFreeSoftGachaNotifications(Dictionary<string, NotificationData> notifications)
	{
		if (!UserState.Instance.FreeGachaAvailable)
		{
			NotificationData notificationData = notifications["notif_local_soft_gacha_free_ready"];
			if (notificationData.Enabled)
			{
				CreateNotification(ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TitleTextId), ServiceLocator.Instance.LocalizationManager.GetWord(notificationData.TextId), (long)UserState.Instance.FreeGachaAvailableTimeLeft);
			}
		}
	}

	private void CreateNotification(string action, string message, long time)
	{
		Notification notification = new Notification();
		notification.Title = action;
		notification.Message = message;
		notification.FireDelay = time;
		AddNotification(notification);
	}

	public void RegisterPushToken(Action<string> action)
	{
		base.Services.RegisterPushToken(action);
	}
}
