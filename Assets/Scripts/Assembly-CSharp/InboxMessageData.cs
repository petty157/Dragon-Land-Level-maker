using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

public class InboxMessageData
{
	public bool hasChangedMessages;

	private List<MessageElement> _messages = new List<MessageElement>();

	private List<MessageElement> _notifications = new List<MessageElement>();

	private int messageNumber;

	public List<MessageElement> Messages
	{
		get
		{
			return _messages;
		}
	}

	public List<MessageElement> Notifications
	{
		get
		{
			return _notifications;
		}
	}

	public void SetVisualGO(int index, GameObject GO)
	{
		_messages[index].visualGO = GO;
	}

	public void RemoveMessage(MessageElement element)
	{
		if (element != null)
		{
			MessageElement messageElement = _messages.Find((MessageElement x) => x.messageId == element.messageId);
			if (messageElement != null)
			{
				_messages.Remove(messageElement);
			}
		}
	}

	public void RemoveNotificationMessage(MessageElement element)
	{
		if (element == null)
		{
			return;
		}
		MessageElement messageElement = _notifications.Find((MessageElement x) => x.messageId == element.messageId);
		if (messageElement == null)
		{
			return;
		}
		if (messageElement.notificationType == MessageElement.EmergentNotifType.BACKEND)
		{
			messageElement.isNewMessage = false;
			return;
		}
		_notifications.Remove(messageElement);
		if (_notifications.Count == 0 && (bool)InboxMessageCenter.Instance)
		{
			InboxMessageCenter.Instance.ResetTimerNotification();
		}
	}

	public void ClearAllMessages(bool removeOnlyGO)
	{
		EnableAllMessages();
		for (int i = 0; i < _messages.Count; i++)
		{
			if (_messages[i].visualGO != null)
			{
				NGUITools.Destroy(_messages[i].visualGO);
			}
		}
		if (!removeOnlyGO)
		{
			_messages.Clear();
		}
	}

	public void AdminPanelClearAllMessages(bool removeOnlyGO)
	{
		EnableAllMessages();
		for (int i = 0; i < _messages.Count; i++)
		{
			if (!(_messages[i].visualGO != null))
			{
				continue;
			}
			NGUITools.Destroy(_messages[i].visualGO);
			if (!removeOnlyGO)
			{
				InboxMessage component = _messages[i].visualGO.GetComponent<InboxMessage>();
				if (component != null)
				{
					component.SetCancelCommand();
				}
			}
		}
		if (!removeOnlyGO)
		{
			_messages.Clear();
			_notifications.Clear();
			if (InboxMessageCenter.Instance != null)
			{
				InboxMessageCenter.Instance.UpdateMessagesNumber(false);
			}
		}
	}

	private void EnableAllMessages()
	{
		for (int i = 0; i < _messages.Count; i++)
		{
			if ((_messages[i].messageType == InboxMessageType.multiplayer || _messages[i].messageType == InboxMessageType.online_friend_request) && !UserState.Instance.MultiplayerIsUnlocked())
			{
				_messages[i].isNewMessage = false;
			}
			else
			{
				_messages[i].isNewMessage = true;
			}
		}
	}

	public int TotalMessages()
	{
		return (!HttpConnectionManager.Instance.FacebookIsConnected()) ? TotalMessagesNotFacebook() : TotalMessagesFacebook();
	}

	public bool ExistAskLiveMessage()
	{
		return ExistMessage(InboxMessageType.ask_for_life);
	}

	public bool ExistSendLiveMessage()
	{
		return ExistMessage(InboxMessageType.send_life);
	}

	public bool ExistPetitionFriendMultiplayerMessage()
	{
		return ExistMessage(InboxMessageType.online_friend_request);
	}

	private bool ExistMessage(InboxMessageType inboxMessageType)
	{
		for (int i = 0; i < _messages.Count; i++)
		{
			if (_messages[i].messageType == inboxMessageType && UserState.Instance.getFriendSocialId(_messages[i].senderId.ToString()) != null)
			{
				return true;
			}
		}
		return false;
	}

	public int TotalMessagesFacebook()
	{
		List<MessageElement> list = _messages.FindAll((MessageElement x) => x.HasCorrectFriends || x.IsFacebookDependant);
		return list.Count;
	}

	public int TotalMessagesNotFacebook()
	{
		List<MessageElement> list = _messages.FindAll((MessageElement x) => !x.IsFacebookDependant);
		return list.Count;
	}

	public MessageElement GetNotShownNotification()
	{
		return _notifications.Find((MessageElement x) => x.isNewMessage);
	}

	private void MarkAllMessagesToRemove()
	{
		for (int i = 0; i < _messages.Count; i++)
		{
			_messages[i].canBeRemoved = true;
		}
	}

	private List<MessageElement> ParseListValues(AttrList attList)
	{
		Dictionary<string, MessageElement> dictionary = new Dictionary<string, MessageElement>();
		IEnumerator<Attr> enumerator = attList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrDic asDic = enumerator.Current.AsDic;
			MessageElement messageElement = parseElementData(asDic);
			if (messageElement != null)
			{
				dictionary.Add(messageElement.messageId, messageElement);
			}
		}
		List<string> list = CommandHelper.CheckIfMessagePreparedToSend(new List<string>(dictionary.Keys));
		for (int i = 0; i < list.Count; i++)
		{
			dictionary.Remove(list[i]);
		}
		List<MessageElement> list2 = new List<MessageElement>(dictionary.Values);
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2[j].IsEmergentNotification && !ContainsNotification(list2[j]) && !IsRepeatedType(InboxMessageType.offer_wall))
			{
				AddNotification(new MessageElement(list2[j]));
			}
		}
		return list2;
	}

	private bool ContainsNotification(MessageElement element)
	{
		MessageElement messageElement = _notifications.Find((MessageElement x) => x.messageId == element.messageId);
		return messageElement != null;
	}

	private bool IsRepeatedType(InboxMessageType type)
	{
		MessageElement messageElement = _notifications.Find((MessageElement x) => x.messageType == type);
		return messageElement != null;
	}

	public void AddNotification(MessageElement message)
	{
		_notifications.Add(message);
		_notifications.Sort((MessageElement x, MessageElement y) => (x.notificationType == MessageElement.EmergentNotifType.BACKEND) ? (((bool)InboxMessageCenter.Instance && !InboxMessageCenter.Instance.IsInGame) ? 1 : (-1)) : (-1));
	}

	public void AddNotificationTournamentGoal(string prefabName, string id)
	{
		MessageElement messageElement = new MessageElement();
		messageElement.visualGO = Resources.Load(prefabName) as GameObject;
		messageElement.notificationType = MessageElement.EmergentNotifType.TOURNAMENT_GOAL;
		messageElement.messageId = id;
		GameData.Instance.GetMessageData().AddNotification(messageElement);
	}

	private MessageElement parseElementData(AttrDic dic)
	{
		string messageId = dic.Get("id").AsValue.ToString();
		MessageElement messageElement = _messages.Find((MessageElement x) => x.messageId == messageId);
		if (messageElement != null)
		{
			messageElement.canBeRemoved = false;
			return null;
		}
		MessageElement messageElement2 = new MessageElement();
		messageElement2.messageId = messageId;
		try
		{
			messageElement2.messageType = (InboxMessageType)(int)System.Enum.Parse(typeof(InboxMessageType), dic.Get("type").AsValue.ToString(), true);
		}
		catch
		{
			messageElement2.messageType = InboxMessageType.news;
		}
		messageElement2.senderId = (ulong)dic.Get("sender").AsDic.Get("id").AsValue.ToLong();
		messageElement2.senderName = dic.Get("sender").AsDic.Get("name").AsValue.ToString();
		messageElement2.receiverId = (ulong)dic.Get("receiver").AsDic.Get("id").AsValue.ToLong();
		messageElement2.receiverName = dic.Get("receiver").AsDic.Get("name").AsValue.ToString();
		if (messageElement2.IsNewsMessage)
		{
			AttrList asList = dic.Get("parameters").AsList;
			if (asList.Count > 0)
			{
				AttrDic asDic = asList[0].AsDic;
				messageElement2.newsSubject = asDic.Get("subject").AsValue.ToString();
				messageElement2.newsBody = asDic.Get("body").AsValue.ToString();
				messageElement2.newsSubjectExt = asDic.Get("subject_ext").AsValue.ToString();
				messageElement2.newsBodyExt = asDic.Get("body_ext").AsValue.ToString();
				AttrDic asDic2 = asDic.Get("reward").AsDic;
				if (asDic2.Keys.Count > 0)
				{
					ResourceData resourceData = new ResourceData(asDic2);
					if (resourceData != null)
					{
						messageElement2.resource = resourceData;
					}
				}
			}
		}
		else if (messageElement2.IsCustomerSupportReward || messageElement2.IsOfferWallReward)
		{
			AttrList asList2 = dic.Get("parameters").AsList;
			if (asList2.Count > 0)
			{
				AttrDic asDic3 = asList2[0].AsDic;
				if (asDic3.Keys.Count > 0)
				{
					ResourceData resourceData2 = new ResourceData(asDic3);
					if (resourceData2 != null)
					{
						messageElement2.resource = resourceData2;
					}
				}
				AttrDic asDic4 = asList2[1].AsDic;
				if (asDic4.Keys.Count > 1)
				{
					messageElement2.newsSubject = asDic4.Get("subject").AsValue.ToString();
					messageElement2.newsBody = asDic4.Get("body").AsValue.ToString();
				}
			}
		}
		else if (messageElement2.IsTournamentMessage)
		{
			AttrList asList3 = dic.Get("parameters").AsList;
			if (asList3.Count > 0)
			{
				AttrDic asDic5 = asList3[0].AsDic;
				if (asDic5.ContainsKey("goal_id"))
				{
					messageElement2.goalRewardId = asDic5.Get("goal_id").AsValue.ToString();
				}
				if (asDic5.ContainsKey("position"))
				{
					messageElement2.position = asDic5.Get("position").AsValue.ToInt();
				}
				if (asDic5.ContainsKey("points"))
				{
					messageElement2.points = asDic5.Get("points").AsValue.ToInt();
				}
				if (asDic5.ContainsKey("category"))
				{
					try
					{
						string catStr = asDic5.Get("category").AsValue.ToString();
						if (string.Equals(catStr, "default", System.StringComparison.OrdinalIgnoreCase))
						{
							messageElement2.category = MPCategory.BRONZE;
						}
						else
						{
							messageElement2.category = (MPCategory)(int)System.Enum.Parse(typeof(MPCategory), catStr, true);
						}
					}
					catch
					{
						messageElement2.category = MPCategory.BRONZE;
					}
				}
				AttrDic asDic6 = asDic5.Get("reward").AsDic;
				if (asDic6.Keys.Count > 0)
				{
					ResourceData resourceData3 = new ResourceData(asDic6);
					if (resourceData3 != null)
					{
						messageElement2.resource = resourceData3;
					}
				}
			}
		}
		else if (messageElement2.messageType == InboxMessageType.multiplayer && dic.ContainsKey("parameters"))
		{
			AttrList asList4 = dic.Get("parameters").AsList;
			if (asList4.Count > 0)
			{
				messageElement2.nameRoom = asList4[0].AsDic.Get("info").AsValue.ToString();
			}
		}
		messageElement2.canBeRemoved = false;
		return messageElement2;
	}

	public void LoadInboxMessageData(string text)
	{
		LoadInboxMessageData(new JsonAttrParser().ParseString(text).AsList);
	}

	public void LoadInboxMessageData(AttrList attList)
	{
		MarkAllMessagesToRemove();
		_messages.AddRange(ParseListValues(attList));
		hasChangedMessages = false;
		int num = messageNumber;
		messageNumber = TotalMessages();
		hasChangedMessages |= num != messageNumber;
	}
}
