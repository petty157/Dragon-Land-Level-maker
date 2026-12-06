public class NotificationOfferWall : InboxMessage
{
	public override void ShowMessageElements()
	{
		ButtonAcceptLabel.SetKey("tid_notification_offerwall_button");
		MessageSubject.SetKey("tid_message_offerwall_title");
		MessageBody.SetKey("tid_notification_offerwall_description");
	}

	public override void OnClickButtonAccept()
	{
		NodemapScenesController.Instance.commonElementsObj.settings.GOInboxFromOutsideSidePanel();
	}
}
