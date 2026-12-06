using System.Collections.Generic;

public class InboxMessageLifeHelpRequest : InboxMessage
{
	public override void ShowMessageElements()
	{
		GetMessagePicture();
		MessageSubject.SetKey("tid_message_help_title", false, GetFacebookName());
		MessageBody.SetKey("tid_message_help_description");
		ButtonAcceptLabel.SetKey("tid_message_help_button");
	}

	public override void OnClickButtonAccept()
	{
		base.DisableButtons();
		if (UIController.Instance != null)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		string friendSocialId = UserState.Instance.getFriendSocialId(element.senderId.ToString());
		if (!string.IsNullOrEmpty(friendSocialId))
		{
			HttpConnectionManager.Instance.FacebookSendLives(new List<string> { friendSocialId }, RemoveMessage, OnErrorRequest);
			List<long> list = new List<long>();
			list.Add((long)element.senderId);
			CommandHelper.SendLiveCommand(list, HttpConnectionManager.Instance.UserId);
		}
		else
		{
			OnErrorRequest();
		}
	}

	public override void RemoveMessage()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		base.RemoveMessage();
	}

	public override void OnErrorRequest()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		base.OnErrorRequest();
	}
}
