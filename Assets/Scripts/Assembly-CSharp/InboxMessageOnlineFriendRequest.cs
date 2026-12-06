public class InboxMessageOnlineFriendRequest : InboxMessageTwoButtons
{
	public override void ShowMessageElements()
	{
		TextureImage = "gr-silouette";
		GetMessagePicture();
		MessageSubject.SetText(string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_online_title"), element.senderName) + GetFacebookName(true));
		MessageBody.SetKey("tid_message_online_description");
	}
}
