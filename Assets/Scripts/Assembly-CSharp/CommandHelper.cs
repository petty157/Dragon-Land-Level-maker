using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Network;
using SocialPoint.ServerSync;

public class CommandHelper
{
	public const string RemoveFriendCommandId = "remove_friendship";

	public const string RemoveFriendCommandAttrIDFromKey = "userIdFrom";

	public const string RemoveFriendCommandAttrIDToKey = "userIdTo";

	public const string SocialCommandId = "client_add_request";

	public const string SocialCommandAttrToKey = "to";

	public const string SocialCommandAttrTypeKey = "type";

	public const string SocialCommandAttrSenderId = "senderId";

	public const string SocialCommandAttrParameters = "parameters";

	public const string SocialCommandAttrInfo = "info";

	private const string ForceAttributeInviteCommandId = "force_attribute_invite";

	private const string ProgressiveInviteIncrementClaimedCommandName = "invite_reward_increment_claimed";

	public const string MPRoomClosedCommandId = "multiplayer_room_closed";

	public const string MPRoomClosedCommandAttrIDFromKey = "userId";

	public const string MPRoomClosedCommandAttrIDToKey = "to";

	public const string MPRoomClosedCommandAttrNameRoom = "roomId";

	public const string GenerateTestMessagesId = "send_test_messages";

	public const string GenerateTestMessagesUserIDKey = "user_id";

	public const string ChangeUsernameCommandId = "set_user_name";

	public const string ChangeUsernameCommandAttrUserIDKey = "user_id";

	public const string ChangeUsernameCommandAttrNameKey = "name";

	public const string ChangeUsernameCommandAttrRenameKey = "rename_if_exists";

	public const string RefreshFriendsCommandId = "facebook_friends";

	public const string RefreshFriendsCommandAttrSenderId = "user_id";

	public const string RefreshFriendsCommandAttrAccessToken = "access_token";

	public const string TournamentFinishedCommandId = "sync_tournament";

	public const string TournamentFinishedCommandAttrUserId = "user_id";

	public const string TournamentFinishedCommandAttrJoin = "join";

	public const string TournamentFinishedCommandAttrDragon = "dragon";

	public const string TournamentFinishedCommandAttrSkin = "skin";

	public const string TournamentFinishedCommandAttrLevel = "level";

	public const string ClientProcessCommandId = "client_process_request";

	public const string ClientProcessCommandAttrReceiverId = "receiverId";

	public const string ClientProcessCommandAttrRequestId = "requestId";

	public const string ClientProcessCommandAttrParameters = "parameters";

	public const string ClientProcessCommandAttrIsAccepted = "is_accepted";

	public const string ProcessDailyReward = "process_daily_reward";

	public const string RewardUUID = "reward_uuid";

	public const string UpdateGoalCommandId = "update_goal";

	public const string UpdateGoalCommandAttrUserId = "user_id";

	public const string UpdateGoalCommandAttrGoalId = "goal_id";

	public const string UpdateGoalCommandAttrAmount = "progression";

	public const string FinishGoalCommandId = "finish_goal";

	public const string FinishGoalCommandAttrUserId = "user_id";

	public const string FinishGoalCommandAttrGoalId = "goal_id";

	public const string StartRaceCommandId = "start_race";

	public const string StartRaceCommandAttrUserIdKey = "user_id";

	public const string EndRaceCommandId = "finish_race";

	public const string EndRaceCommandAttrUserIdKey = "user_id";

	public const string EndRaceCommandAttrRankingKey = "position";

	public const string EndRaceCommandAttrDragonKey = "dragon";

	public const string EndRaceCommandAttrSkinKey = "skin";

	public const string EndRaceCommandAttrLevelKey = "level";

	private const string ChangeCategoryCommandId = "change_racer_category";

	private const string ChangeCategoryCommandAttrCategoryKey = "category";

	private const string ChangeCategoryCommandAttrDragonKey = "dragon";

	private const string ChangeCategoryCommandAttrSkinKey = "skin";

	private const string ChangeCategoryCommandAttrLevelKey = "level";

	private const string CommandErrorCommandId = "trigger_custom_response";

	private const string CommandErrorAttrErrorId = "response_code";

	private const string CommandUpdateCampaignLBId = "update_campaign_leaderboard";

	private const string CommandUpdateCampaignLBUserId = "user_id";

	private const string CommandUpdateCampaignLBNode = "node";

	private const string CommandUpdateCampaignLBScore = "score";

	private const string CommandUpdateFastTrackLBId = "update_fast_track_leaderboard";

	private const string CommandUpdateFastTrackLBUserId = "user_id";

	private const string CommandUpdateFastTrackLBScore = "score";

	private const string SendProgressiveInviteCommandFacebookIds = "facebook_ids";

	private const string SendProgressiveInviteCommandName = "invite_facebook_friends";

	private static List<string> SentInboxMessages = new List<string>();

	public static string ASK_LIVES_COMMAND = "ask_for_life";

	public static string SEND_LIVES_COMMAND = "send_life";

	public static string FRIEND_REQUEST_COMMAND = "online_friend_request";

	public static string ASK_JOIN_ROOM = "multiplayer";

	public static Attr AutoSync()
	{
		if (UserState.IsValid && UserState.SyncEnabled)
		{
			return UserState.Instance.Serialize();
		}
		return null;
	}

	public static void OnCommandQueueResponseReceive(HttpResponse resp)
	{
	}

	public static void OnCommandQueueResponseAttrReceive(AttrDic dic)
	{
	}

	public static void OnCommandQueueGeneralError(CommandQueueErrorType errorType, Error error)
	{
		LogError(string.Format("Command Queue Error : {0} ", error.ToString()));
		if (error.Code != 500)
		{
			if (errorType == CommandQueueErrorType.ClockChange)
			{
				ServiceLocator.Instance.OnCommandError(PopUpEffectInformation.TypeInformation.NoConnectionClockChange);
			}
			else
			{
				ServiceLocator.Instance.OnCommandError();
			}
		}
	}

	public static void OnCommandQueueSyncChange()
	{
		if (ServiceLocator.Instance.CommandQueue.Synced)
		{
			UIController.Instance.ConnectivityController.WifiOn();
		}
		else
		{
			UIController.Instance.ConnectivityController.WifiOff();
		}
	}

	public static void OnCommandQueueCommandError(Command cmd, Error error, Attr resp)
	{
		if (cmd.Id == "sync_tournament")
		{
			NodemapScenesController.Instance.MultiPlayerRankingUI.FinishedLoadingDataWithError();
		}
		else
		{
			ServiceLocator.Instance.OnCommandError();
		}
	}

	public static void AddSentMessage(string id)
	{
		SentInboxMessages.Add(id);
	}

	public static List<string> CheckIfMessagePreparedToSend(List<string> lcomm)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < lcomm.Count; i++)
		{
			for (int j = 0; j < SentInboxMessages.Count; j++)
			{
				if (SentInboxMessages[j] == lcomm[i])
				{
					list.Add(lcomm[i]);
				}
			}
		}
		return list;
	}

	public static void AddUserStateCommand(Attr args, bool send)
	{
		Command cmd = new DLSyncCommand(args);
		EnqueueAndSend(cmd, true, send);
	}

	public static void SendRemoveFriendCommand(string friendToRemove)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("userIdFrom", long.Parse(HttpConnectionManager.Instance.UserId.ToString()));
		attrDic.SetValue("userIdTo", long.Parse(friendToRemove));
		Command cmd = new DLCommand("remove_friendship", attrDic);
		Enqueue(cmd);
	}

	public static void SendSocialCommand(List<long> ids, ulong sender, string action, string info)
	{
		AttrList attrList = new AttrList();
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("info", info);
		attrList.Add(attrDic);
		AttrList attrList2 = new AttrList();
		foreach (long id in ids)
		{
			attrList2.AddValue(id);
		}
		AttrDic attrDic2 = new AttrDic();
		attrDic2.SetValue("senderId", (long)sender);
		attrDic2.Set("to", attrList2);
		attrDic2.SetValue("type", action);
		attrDic2.Set("parameters", attrList);
		Command cmd = new DLCommand("client_add_request", attrDic2);
		Enqueue(cmd);
	}

	public static void AskForLifeCommand(List<long> ids, ulong sender)
	{
		SendSocialCommand(ids, sender, ASK_LIVES_COMMAND, string.Empty);
	}

	public static void AskJoinRoomCommand(List<long> ids, ulong sender, string room)
	{
		SendSocialCommand(ids, sender, ASK_JOIN_ROOM, room);
	}

	public static void SendFriendRequestCommand(List<long> ids, ulong sender)
	{
		SendSocialCommand(ids, sender, FRIEND_REQUEST_COMMAND, string.Empty);
	}

	public static void SendLiveCommand(List<long> ids, ulong sender)
	{
		SendSocialCommand(ids, sender, SEND_LIVES_COMMAND, string.Empty);
	}

	public static void ForceAttributeInvite(string invitedId)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("invited_user_facebook_id", invitedId);
		EnqueueAndSend(new DLCommand("force_attribute_invite", attrDic), false, true);
	}

	public static void ProgressiveInviteIncrementClaimed()
	{
		EnqueueAndSend(new DLCommand("invite_reward_increment_claimed"), false, true);
	}

	public static void SetMultiplayerRoomClosed(List<long> to, string room)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("userId", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("roomId", room);
		AttrList attrList = new AttrList();
		for (int i = 0; i < to.Count; i++)
		{
			attrList.Add(new AttrLong(to[i]));
		}
		attrDic.Set("to", attrList);
		Command cmd = new DLCommand("multiplayer_room_closed", attrDic);
		EnqueueAndSend(cmd, false, true);
	}

	public static void GenerateTestMessages()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		Command cmd = new DLCommand("send_test_messages", attrDic);
		EnqueueAndSend(cmd, false, true);
	}

	public static void SendSetUserNameCommand(string name, Action<Error, AttrDic> succCallback, bool force = false)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("name", name);
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("rename_if_exists", force);
		Command cmd = new DLCommand("set_user_name", attrDic);
		EnqueueAndSend(cmd, false, true, succCallback);
	}

	public static void RefreshMultiplayerFriends(ulong sender, string accessToken)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)sender);
		attrDic.SetValue("access_token", accessToken);
		Command cmd = new DLCommand("facebook_friends", attrDic);
		Enqueue(cmd);
	}

	public static void SendTournamentFinished(ulong sender, bool join, bool send, int dragonId, int skinId, int level, Action<Error, AttrDic> okCallback, Action errorCallback)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)sender);
		attrDic.SetValue("join", join);
		attrDic.SetValue("dragon", dragonId);
		attrDic.SetValue("skin", skinId);
		attrDic.SetValue("level", level);
		Command cmd = new DLCommand("sync_tournament", attrDic);
		if (!send)
		{
			Enqueue(cmd, okCallback);
		}
		else
		{
			EnqueueAndSend(cmd, true, true, okCallback);
		}
	}

	public static void ProcessingBackendMessageCommand(ulong receiver, string request, bool accepted)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("is_accepted", accepted);
		AttrDic attrDic2 = new AttrDic();
		attrDic2.SetValue("receiverId", (long)receiver);
		attrDic2.SetValue("requestId", request);
		attrDic2.Set("parameters", attrDic);
		Command cmd = new DLCommand("client_process_request", attrDic2);
		Enqueue(cmd);
	}

	public static void ProcessingDailyRewardCommand(string uuid)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("reward_uuid", uuid);
		Command cmd = new DLCommand("process_daily_reward", attrDic);
		Enqueue(cmd);
	}

	public static void UpdateMPGoalMessageCommand(string goalId, int progression)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("goal_id", goalId);
		attrDic.SetValue("progression", progression);
		Command cmd = new DLCommand("update_goal", attrDic);
		Enqueue(cmd);
	}

	public static void FinishMPGoalMessageCommand(string goalId)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("goal_id", goalId);
		Command cmd = new DLCommand("finish_goal", attrDic);
		Enqueue(cmd);
	}

	public static void SendStartRaceCommand()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		Command cmd = new DLCommand("start_race", attrDic);
		Enqueue(cmd);
	}

	public static void SendEndRaceCommand(int rankingPosition, int dragonId, int skinId, int level)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("position", rankingPosition);
		attrDic.SetValue("dragon", dragonId);
		attrDic.SetValue("skin", skinId);
		attrDic.SetValue("level", level);
		Command cmd = new DLCommand("finish_race", attrDic);
		Enqueue(cmd);
	}

	public static void ChangeTournamentCategoryCommand(string category, int dragonId, int skinId, int level)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("category", category);
		attrDic.SetValue("dragon", dragonId);
		attrDic.SetValue("skin", skinId);
		attrDic.SetValue("level", level);
		Command cmd = new DLCommand("change_racer_category", attrDic);
		Enqueue(cmd);
	}

	public static void ForceCommandError(int errorId)
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("response_code", errorId);
		Command cmd = new DLCommand("trigger_custom_response", attrDic);
		Enqueue(cmd);
	}

	public static void UpdateCampaignLeaderboard(int node, int score)
	{
        if (DL_LevelMakerReleaseSafety.AuthoringOnly) return;
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("node", node);
		attrDic.SetValue("score", score);
		Command cmd = new DLCommand("update_campaign_leaderboard", attrDic);
		Enqueue(cmd);
	}

	public static void UpdateFastTrackLeaderboard(int score)
	{
        if (DL_LevelMakerReleaseSafety.AuthoringOnly) return;
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("user_id", (long)HttpConnectionManager.Instance.UserId);
		attrDic.SetValue("score", score);
		Command cmd = new DLCommand("update_fast_track_leaderboard", attrDic);
		Enqueue(cmd);
	}

	public static void SendProgressiveInviteCommand(List<string> friendIds)
	{
		AttrList attrList = new AttrList();
		for (int i = 0; i < friendIds.Count; i++)
		{
			attrList.AddValue(friendIds[i]);
		}
		AttrDic attrDic = new AttrDic();
		attrDic.Set("facebook_ids", attrList);
		Enqueue(new DLCommand("invite_facebook_friends", attrDic));
	}

	private static void Enqueue(Command cmd, Action<Error, AttrDic> callback = null)
	{
		ServiceLocator.Instance.CommandQueue.Add(cmd, callback);
	}

	private static void EnqueueAndSend(Command cmd, bool flush, bool send, Action<Error, AttrDic> callback = null)
	{
		Enqueue(cmd, callback);
		if (flush)
		{
			Flush();
		}
		if (send)
		{
			Send();
		}
	}

	public static void Flush()
	{
		ServiceLocator.Instance.CommandQueue.Flush();
	}

	public static void Send()
	{
		ServiceLocator.Instance.CommandQueue.Send();
	}

	private static void LogError(object message)
	{
	}
}
