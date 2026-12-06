public class InboxMessageSystemNews : InboxMessage
{
	public override void ShowMessageElements()
	{
		MessageSubject.SetText(element.newsSubject);
		MessageBody.SetText(element.newsBody);
		ButtonAcceptLabel.SetKey("tid_message_news_button");
	}

	public override void OnClickButtonAccept()
	{
		DisableButtons();
		AcceptEffect();
	}

	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.NewsMessage = this;
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MessageCenterNews);
	}
}
