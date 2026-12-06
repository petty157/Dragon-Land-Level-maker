using UnityEngine;

public class MessageElement
{
	public enum EmergentNotifType
	{
		BACKEND = 0,
		DAILY_GOAL = 1,
		TOURNAMENT_GOAL = 2,
		DRAGON_CAP = 3
	}

	public InboxMessageType messageType;

	public string messageId;

	public ulong senderId;

	public string senderName;

	public ulong receiverId;

	public string receiverName;

	public Texture texture;

	public GameObject visualGO;

	public bool isNewMessage = true;

	public bool canBeRemoved;

	public bool isBeingRemoved;

	public EmergentNotifType notificationType;

	public string newsSubject;

	public string newsBody;

	public string newsSubjectExt;

	public string newsBodyExt;

	public ResourceData resource;

	public string goalRewardId;

	public int position;

	public int points;

	public MPCategory category;

	public string nameRoom;

	public bool IsRewardedMessage
	{
		get
		{
			return messageType == InboxMessageType.add_resource || messageType == InboxMessageType.offer_wall || messageType == InboxMessageType.tournament_finished_reward || messageType == InboxMessageType.upgrade_reward;
		}
	}

	public bool HasCorrectFriends
	{
		get
		{
			return UserState.Instance.getFriendSocialId(senderId.ToString()) != null || messageType == InboxMessageType.news || messageType == InboxMessageType.upgrade_reward || messageType == InboxMessageType.multiplayer || messageType == InboxMessageType.online_friend_request || messageType == InboxMessageType.tournament_finished || messageType == InboxMessageType.tournament_finished_reward || messageType == InboxMessageType.tournament_demotion || messageType == InboxMessageType.tournament_promotion || messageType == InboxMessageType.tournament_goal_completed || messageType == InboxMessageType.add_resource || messageType == InboxMessageType.offer_wall;
		}
	}

	public bool IsFacebookDependant
	{
		get
		{
			return messageType == InboxMessageType.send_life || messageType == InboxMessageType.ask_for_life;
		}
	}

	public bool IsEmergentNotification
	{
		get
		{
			return messageType == InboxMessageType.multiplayer || messageType == InboxMessageType.offer_wall;
		}
	}

	public bool IsNewsMessage
	{
		get
		{
			return messageType == InboxMessageType.news || messageType == InboxMessageType.upgrade_reward;
		}
	}

	public bool IsCustomerSupportReward
	{
		get
		{
			return messageType == InboxMessageType.add_resource;
		}
	}

	public bool IsOfferWallReward
	{
		get
		{
			return messageType == InboxMessageType.offer_wall;
		}
	}

	public bool IsTournamentMessage
	{
		get
		{
			return messageType == InboxMessageType.tournament_finished || messageType == InboxMessageType.tournament_finished_reward || messageType == InboxMessageType.tournament_demotion || messageType == InboxMessageType.tournament_promotion || messageType == InboxMessageType.tournament_goal_completed;
		}
	}

	public MessageElement()
	{
	}

	public MessageElement(MessageElement element)
	{
		messageId = element.messageId;
		senderId = element.senderId;
		senderName = element.senderName;
		receiverId = element.receiverId;
		receiverName = element.receiverName;
		texture = element.texture;
		messageType = element.messageType;
		visualGO = element.visualGO;
		isNewMessage = element.isNewMessage;
		canBeRemoved = element.canBeRemoved;
		isBeingRemoved = element.isBeingRemoved;
		notificationType = element.notificationType;
		newsSubject = element.newsSubject;
		newsBody = element.newsBody;
		newsSubjectExt = element.newsSubjectExt;
		newsBodyExt = element.newsBodyExt;
		resource = element.resource;
		goalRewardId = element.goalRewardId;
		position = element.position;
		points = element.points;
		category = element.category;
		nameRoom = element.nameRoom;
	}
}
