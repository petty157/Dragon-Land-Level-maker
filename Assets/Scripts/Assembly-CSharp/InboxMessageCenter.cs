using SocialPoint.Login;
using UnityEngine;

public class InboxMessageCenter : MonoBehaviour
{
	private static readonly float kTimeNotification = 4f;

	private static InboxMessageCenter instance;

	public PopUpEffectInboxMessageCenter PopUpEffectInboxMessageCenter;

	public bool UseEmergentNotifications = true;

	public bool IsInGame;

	private bool _canShowNotifications;

	private float _actualTimeMessage = 999999f;

	private float _actualTimeNotifMessage;

	private InboxMessageSystemNews _newsMessage;

	private float _timeToGetMessages;

	private float _timeToGetNotificationMessages;

	public InboxMessageSystemNews NewsMessage
	{
		get
		{
			return _newsMessage;
		}
		set
		{
			_newsMessage = value;
		}
	}

	public bool CanShowNotifications
	{
		get
		{
			return _canShowNotifications;
		}
		set
		{
			_canShowNotifications = value;
		}
	}

	public static InboxMessageCenter Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindObjectOfType<InboxMessageCenter>();
			}
			return instance;
		}
	}

	private void Awake()
	{
#if UNITY_EDITOR
		// Local gameplay does not initialize server inbox polling.
		if (DL_LocalGameplayData.Active) { enabled = false; return; }
#endif
		if (HttpConnectionManager.Instance != null && HttpConnectionManager.Instance.LinkFacebook != null)
		{
			HttpConnectionManager.Instance.LinkFacebook.AddStateChangeDelegate(OnFacebookChanged);
		}
	}

	private void OnDisable()
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.ForceRemoveVisualGO();
		}
		if (UIController.Instance != null && UIController.Instance.notificationObject != null)
		{
			UIController.Instance.notificationObject.SetActive(false);
		}
	}

	public void ForceGetMessagesFromServer()
	{
		_actualTimeMessage = _timeToGetMessages;
	}

	public void ForceShowNewEmergentNotifications()
	{
		_actualTimeNotifMessage = _timeToGetNotificationMessages;
	}

	private void OnFacebookChanged(LinkState state)
	{
		ForceGetMessagesFromServer();
	}

	private void Start()
	{
		_timeToGetNotificationMessages = 0f;
	}

	public void SetMessagesTime()
	{
#if UNITY_EDITOR
		// Local gameplay does not initialize server inbox polling.
		if (DL_LocalGameplayData.Active) { enabled = false; return; }
#endif
		if (!UserState.IsValid || !GameData.IsValid) return;
		string key = ((!UserState.Instance.MultiplayerIsUnlocked()) ? "message_center" : "message_center_mp");
		GlobalData gd = GameData.Instance.GetGlobalBackendByKey(key);
		_timeToGetMessages = (gd != null) ? Mathf.Max(gd.AsFloat, 60f) : 60f;
		ForceGetMessagesFromServer();
	}

	private void OnEnable()
	{
#if UNITY_EDITOR
		// Local gameplay does not initialize server inbox polling.
		if (DL_LocalGameplayData.Active) { enabled = false; return; }
#endif
		_newsMessage = null;
		SetMessagesTime();
		if (UIController.Instance != null && UIController.Instance.notificationObject != null)
		{
			UIController.Instance.notificationObject.SetActive(true);
		}
	}

	public void RemoveMessagesAfterUpdate()
	{
		if (PopUpEffectInboxMessageCenter != null)
		{
			for (int i = 0; i < GameData.Instance.GetMessageData().Messages.Count; i++)
			{
				if (GameData.Instance.GetMessageData().Messages[i] != null && !GameData.Instance.GetMessageData().Messages[i].isBeingRemoved && GameData.Instance.GetMessageData().Messages[i].canBeRemoved)
				{
					RemoveMessageFromMessageCenterPopup(GameData.Instance.GetMessageData().Messages[i], null);
				}
			}
			return;
		}
		for (int j = 0; j < GameData.Instance.GetMessageData().Messages.Count; j++)
		{
			if (GameData.Instance.GetMessageData().Messages[j] != null && GameData.Instance.GetMessageData().Messages[j].canBeRemoved && !GameData.Instance.GetMessageData().Messages[j].isBeingRemoved)
			{
				GameData.Instance.GetMessageData().RemoveMessage(GameData.Instance.GetMessageData().Messages[j]);
			}
		}
	}

	public void ShowActiveMessages()
	{
		if (!(PopUpEffectInboxMessageCenter != null))
		{
			return;
		}
		for (int i = 0; i < GameData.Instance.GetMessageData().Messages.Count; i++)
		{
			if (HttpConnectionManager.Instance.FacebookIsConnected() && GameData.Instance.GetMessageData().Messages[i].HasCorrectFriends)
			{
				ShowMessage(i);
			}
			else if (!GameData.Instance.GetMessageData().Messages[i].IsFacebookDependant)
			{
				ShowMessage(i);
			}
		}
	}

	private void ShowMessage(int index)
	{
		if (GameData.Instance.GetMessageData().Messages[index].isNewMessage)
		{
			GameObject prefab = GetPrefab(GameData.Instance.GetMessageData().Messages[index].messageType);
			AddMessageToMessageCenterPopup(GameData.Instance.GetMessageData().Messages[index], prefab);
			GameData.Instance.GetMessageData().Messages[index].isNewMessage = false;
		}
	}

	private bool MustShowEmergentNotification()
	{
		if (!UseEmergentNotifications || GameData.Instance == null) return false;
		InboxMessageData msgData = GameData.Instance.GetMessageData();
		if (msgData == null || msgData.Notifications == null || msgData.Notifications.Count == 0) return false;
		if (msgData.GetNotShownNotification() == null) return false;
		if (msgData.Notifications[0] == null || msgData.Notifications[0].notificationType != MessageElement.EmergentNotifType.BACKEND) return false;
		if (NodemapScenesController.Instance == null || NodemapScenesController.currentScreen != TYPE_UI_SCREEN.LOBBY) return false;
		if (UIController.Instance != null && UIController.Instance.IsTopViewController(POPUP_TYPE.DAILY_BONUS)) return false;
		return true;
	}

	public void ShowEmergentNotification()
	{
		if (_canShowNotifications && !IsInGame && !TutorialManager.Instance.IsTutorialActive() && MustShowEmergentNotification())
		{
			MessageElement notShownNotification = GameData.Instance.GetMessageData().GetNotShownNotification();
			if (notShownNotification != null)
			{
				_timeToGetNotificationMessages = kTimeNotification;
				_actualTimeNotifMessage = 0f;
				GameObject gameObject = null;
				gameObject = ((notShownNotification.notificationType != MessageElement.EmergentNotifType.BACKEND) ? notShownNotification.visualGO : GetNotificationPrefab(notShownNotification.messageType));
				AddEmergentNotification(notShownNotification, gameObject);
				notShownNotification.isNewMessage = false;
			}
		}
	}

	private GameObject GetPrefab(InboxMessageType messageType)
	{
		GameObject result = null;
		switch (messageType)
		{
		case InboxMessageType.news:
			result = Resources.Load("InboxMessageSystemNews") as GameObject;
			break;
		case InboxMessageType.online_friend_request:
			result = Resources.Load("InboxMessageOnlineFriendRequest") as GameObject;
			break;
		case InboxMessageType.ask_for_life:
			result = Resources.Load("InboxMessageLifeHelpRequest") as GameObject;
			break;
		case InboxMessageType.ENERGY_RECEIVED:
			result = Resources.Load("InboxMessageLifeReceived") as GameObject;
			break;
		case InboxMessageType.send_life:
			result = Resources.Load("InboxMessageLifeReceived") as GameObject;
			break;
		case InboxMessageType.multiplayer:
			result = Resources.Load("InboxMessageJoinMultiplayerRequest") as GameObject;
			break;
		case InboxMessageType.upgrade_reward:
		case InboxMessageType.add_resource:
			result = Resources.Load("InboxMessageSystemNewsReward") as GameObject;
			break;
		case InboxMessageType.tournament_finished:
			result = Resources.Load("InboxMessageTournamentEnd") as GameObject;
			break;
		case InboxMessageType.tournament_finished_reward:
			result = Resources.Load("InboxMessageTournamentEndReward") as GameObject;
			break;
		case InboxMessageType.tournament_promotion:
			result = Resources.Load("InboxMessageTournamentPromotion") as GameObject;
			break;
		case InboxMessageType.tournament_demotion:
			result = Resources.Load("InboxMessageTournamentDemotion") as GameObject;
			break;
		case InboxMessageType.tournament_goal_completed:
			result = Resources.Load("InboxMessageTournamentReward") as GameObject;
			break;
		case InboxMessageType.offer_wall:
			result = Resources.Load("InboxMessageOfferWallReward") as GameObject;
			break;
		case InboxMessageType.invite_friend_reward:
			result = Resources.Load("InboxMessageProgressiveInviteClaim") as GameObject;
			break;
		}
		return result;
	}

	private GameObject GetNotificationPrefab(InboxMessageType messageType)
	{
		GameObject result = null;
		switch (messageType)
		{
		case InboxMessageType.multiplayer:
			result = Resources.Load("NotificationJoinMultiplayer") as GameObject;
			break;
		case InboxMessageType.offer_wall:
			result = Resources.Load("NotificationOfferWall") as GameObject;
			break;
		}
		return result;
	}

	public void RemoveNewsMessage()
	{
		_newsMessage.SetAcceptCommand();
		RemoveMessageFromMessageCenterPopup(_newsMessage.element, null);
		_newsMessage = null;
	}

	public void UpdateMessagesNumber(bool isAdding)
	{
		UpdateMessagesInPopUp(isAdding);
		UpdateMessagesInScreen(isAdding);
	}

	private void GetMessagesFromServer()
	{
		_actualTimeMessage = 0f;
		if (HttpConnectionManager.Instance == null || !HttpConnectionManager.Instance.IsLoggedIn)
		{
			return;
		}
		ActivateSpinner(true);
		HttpConnectionManager.Instance.SendInboxMessagesQuery(delegate(string text)
		{
			if (this != null)
			{
				GameData.Instance.GetMessageData().LoadInboxMessageData(text);
				RemoveMessagesAfterUpdate();
				ShowActiveMessages();
				UpdateMessagesNumber(GameData.Instance.GetMessageData().hasChangedMessages);
				ActivateSpinner(false);
			}
		});
	}

	public void RemoveAllMessages(bool removeOnlyGO)
	{
		GameData.Instance.GetMessageData().ClearAllMessages(removeOnlyGO);
	}

	public void JoinMultiplayer(MessageElement element)
	{
		if (NodemapScenesController.Instance != null)
		{
			GameData.Instance.GetMessageData().RemoveMessage(element);
			GameData.Instance.GetMessageData().RemoveNotificationMessage(element);
			EmergentNotificationsController.Instance.RemoveActualNotification();
			UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		}
	}

	private void LateUpdate()
	{
		if (!IsInGame)
		{
			_actualTimeMessage += Time.deltaTime;
			if (_actualTimeMessage > _timeToGetMessages && (bool)NodemapScenesController.Instance)
			{
				GetMessagesFromServer();
			}
		}
		_actualTimeNotifMessage += Time.deltaTime;
		if (_actualTimeNotifMessage > _timeToGetNotificationMessages)
		{
			ShowEmergentNotification();
		}
	}

	public void ResetTimerNotification()
	{
		_actualTimeMessage = 0f;
		_timeToGetNotificationMessages = 0f;
	}

	private void ActivateSpinner(bool activate)
	{
		if (PopUpEffectInboxMessageCenter != null)
		{
			PopUpEffectInboxMessageCenter.ActivateSpinner(activate);
		}
	}

	private void AddEmergentNotification(MessageElement element, GameObject prefab)
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.ShowEmergentNotification(element, prefab, UseEmergentNotifications);
		}
	}

	public void RemoveEmergentNotification(MessageElement element, bool useAlpha)
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.RemoveEmergentNotification(element, useAlpha);
		}
	}

	public void RemoveActualEmergentNotification()
	{
		if (EmergentNotificationsController.IsValid)
		{
			EmergentNotificationsController.Instance.RemoveActualNotification();
		}
	}

	public void UpdateMessagesInScreen(bool isAdding)
	{
		if (NodemapScenesController.Instance.commonElementsObj != null && NodemapScenesController.Instance.commonElementsObj.gameObject.activeSelf)
		{
			int number = GameData.Instance.GetMessageData().TotalMessages();
			NodemapScenesController.Instance.commonElementsObj.UpdateMessageNumberInSidePanel(number);
		}
	}

	public void UpdateMessagesInScreen(int number, bool isAdding)
	{
		if (NodemapScenesController.Instance.commonElementsObj != null && NodemapScenesController.Instance.commonElementsObj.gameObject.activeSelf)
		{
			NodemapScenesController.Instance.commonElementsObj.UpdateMessageNumberInSidePanel(number);
		}
	}

	public void UpdateMessagesInPopUp(bool isAdding)
	{
		if (PopUpEffectInboxMessageCenter != null)
		{
			PopUpEffectInboxMessageCenter.UpdateMessagesNumber(GameData.Instance.GetMessageData().TotalMessages(), isAdding);
		}
	}

	private void AddMessageToMessageCenterPopup(MessageElement element, GameObject prefab)
	{
		if (PopUpEffectInboxMessageCenter != null)
		{
			PopUpEffectInboxMessageCenter.AddMessage(element, prefab);
		}
	}

	public void RemoveMessageFromMessageCenterPopup(MessageElement element, PopUpEffectInboxMessageCenter.CloseWithResult closeWithResult)
	{
		if (PopUpEffectInboxMessageCenter != null)
		{
			element.isBeingRemoved = true;
			PopUpEffectInboxMessageCenter.RemoveMessage(element, closeWithResult);
		}
	}

	public void ShowAcceptElementEffect(InboxMessage message)
	{
		if (PopUpEffectInboxMessageCenter != null)
		{
			PopUpEffectInboxMessageCenter.ShowAcceptElementEffect(message);
		}
	}
}
