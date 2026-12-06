public class InboxMessageJoinMultiplayerRequest : InboxMessage
{
	public override void ShowMessageElements()
	{
		TextureImage = "gr-silouette";
		GetMessagePicture();
		MessageSubject.SetText(string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_join_multiplayer_title"), element.senderName) + GetFacebookName(true));
		MessageBody.SetKey("tid_message_join_multiplayer_description");
		ButtonAcceptLabel.SetKey("tid_message_join_multiplayer_button");
	}

	public override void OnClickButtonAccept()
	{
		AcceptEffect();
	}

	public override void AcceptEffect()
	{
		DisableButtons();
		if (UserState.Instance.HasNoLives)
		{
			if (EmergentNotificationsController.IsValid)
			{
				GameData.Instance.GetMessageData().RemoveNotificationMessage(element);
				EmergentNotificationsController.Instance.ForceRemoveVisualGO();
			}
			UIController.Instance.Push(POPUP_TYPE.NO_LIVES);
		}
		else
		{
			SetAcceptCommand();
			element.isBeingRemoved = true;
			InboxMessageCenter.Instance.JoinMultiplayer(element);
		}
	}
}
