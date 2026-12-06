using System;

public class InboxMessageProgressiveInviteClaim : InboxMessage
{
	public UISprite MessageSpriteExtra;

	public UILabel MessageTextExtra;

	public override void ShowMessageElements()
	{
		if (element.resource != null)
		{
			ElementSpriteName = GameResourcesManager.GetIconResource(element.resource);
			ElementNumber = element.resource.Value;
			MessageSpriteExtra.spriteName = ElementSpriteName;
			MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(ElementNumber));
		}
		else
		{
			MessageSpriteExtra.gameObject.SetActive(false);
			MessageTextExtra.gameObject.SetActive(false);
		}
		MessageSubject.SetKey("tid_message_center_invited_friend_title");
		MessageBody.SetKey("tid_message_center_invited_friend_text", false, element.senderName);
		ButtonAcceptLabel.SetKey("tid_message_center_invited_friend_button");
		try
		{
			GetMessagePicture();
		}
		catch (Exception e)
		{
			ServiceLocator.Instance.CrashReporter.ReportHandledException(e);
		}
	}

	public PopUpEffectInboxMessageCenter.CloseResult CloseWithResult()
	{
		return PopUpEffectInboxMessageCenter.CloseResult.LobbyProgressiveInvite;
	}

	public override void RemoveMessage()
	{
		SetAcceptCommand();
		InboxMessageCenter.Instance.RemoveMessageFromMessageCenterPopup(element, CloseWithResult);
	}
}
