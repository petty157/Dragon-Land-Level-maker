using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;

public class DebugCommandPanel : IDebugPanel
{
	public DebugCommandPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		GUI.color = Color.white;
		string text = "UserId : " + HttpConnectionManager.Instance.UserId;
		string text2 = "Environment : " + HttpConnectionManager.Instance.GetEnvironment();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text2);
		GUILayout.EndHorizontal();
		int num = 472;
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Command Error : " + num))
		{
			CommandError(num);
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Sync"))
		{
			SendSync();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Test All Commands"))
		{
			SendAllCommands();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Ask For Life"))
		{
			SendAskForLife();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Life"))
		{
			SendLife();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Ask Join Room"))
		{
			SendAskJoinRoom();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Friend Request"))
		{
			SendFriendRequest();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Tournament Finished"))
		{
			SendTournamentFinished();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send UserName"))
		{
			SendUserName();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Refresh MP Friends : Facebook Required"))
		{
			SendRefreshMultiplayerFriends();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Process Inbox Message"))
		{
			SendProcessingBackendMessage();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Update Goal MP Message"))
		{
			SendUpdateMPGoalMessage();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Finsih Goal MP Message"))
		{
			SendFinishMPGoalMessage();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Start Race"))
		{
			SendStartRace();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send End Race"))
		{
			SendEndRace();
			ForceSend();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Send Change Tournament Category"))
		{
			SendChangeTournamentCategory();
			ForceSend();
		}
		GUILayout.EndHorizontal();
	}

	private void SendAllCommands()
	{
		SendAskForLife();
		SendLife();
		SendAskJoinRoom();
		SendFriendRequest();
		SendMultiplayerRoomClosed();
		SendTournamentFinished();
		SendUserName();
		SendRefreshMultiplayerFriends();
		SendProcessingBackendMessage();
		SendUpdateMPGoalMessage();
		SendFinishMPGoalMessage();
		SendStartRace();
		SendEndRace();
		SendChangeTournamentCategory();
		SendSync();
	}

	private void SendAskForLife()
	{
		CommandHelper.AskForLifeCommand(new List<long>(), HttpConnectionManager.Instance.UserId);
	}

	private void SendLife()
	{
		CommandHelper.SendLiveCommand(new List<long>(), HttpConnectionManager.Instance.UserId);
	}

	private void SendAskJoinRoom()
	{
		CommandHelper.AskJoinRoomCommand(new List<long>(), HttpConnectionManager.Instance.UserId, "room1");
	}

	private void SendFriendRequest()
	{
		CommandHelper.SendFriendRequestCommand(new List<long>(), HttpConnectionManager.Instance.UserId);
	}

	private void SendMultiplayerRoomClosed()
	{
		CommandHelper.SetMultiplayerRoomClosed(new List<long>(), "room1");
	}

	private void SendTournamentFinished()
	{
		CommandHelper.SendTournamentFinished(HttpConnectionManager.Instance.UserId, true, false, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID), null, null);
	}

	private void SendUserName()
	{
		CommandHelper.SendSetUserNameCommand("Romualdo", null);
	}

	private void SendRefreshMultiplayerFriends()
	{
		if (FB.IsLoggedIn)
		{
			CommandHelper.RefreshMultiplayerFriends(HttpConnectionManager.Instance.UserId, AccessToken.CurrentAccessToken.TokenString);
		}
	}

	private void SendProcessingBackendMessage()
	{
		CommandHelper.ProcessingBackendMessageCommand(HttpConnectionManager.Instance.UserId, "1", true);
	}

	private void SendUpdateMPGoalMessage()
	{
		CommandHelper.UpdateMPGoalMessageCommand("goal1", 20);
	}

	private void SendFinishMPGoalMessage()
	{
		CommandHelper.FinishMPGoalMessageCommand("goal1");
	}

	private void SendStartRace()
	{
		CommandHelper.SendStartRaceCommand();
	}

	private void SendEndRace()
	{
		CommandHelper.SendEndRaceCommand(1, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID));
	}

	private void SendChangeTournamentCategory()
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_BRONZE), 0, 0, 1);
	}

	private void SendSync()
	{
		UserState.Instance.SaveState(true);
	}

	private void CommandError(int errorId)
	{
		CommandHelper.ForceCommandError(errorId);
	}

	private void ForceSend()
	{
		CommandHelper.Send();
	}
}
