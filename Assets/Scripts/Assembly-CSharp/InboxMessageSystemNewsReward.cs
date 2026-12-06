public class InboxMessageSystemNewsReward : InboxMessage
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
		if (element.resource != null)
		{
			switch (element.messageType)
			{
			case InboxMessageType.upgrade_reward:
				MessageSubject.SetKey("tid_message_newsupgrade_title");
				MessageBody.SetKey("tid_message_newsupgrade_body");
				ButtonAcceptLabel.SetKey("tid_message_newsupgrade_button");
				break;
			case InboxMessageType.add_resource:
				MessageSubject.SetKey(element.newsSubject);
				MessageBody.SetKey(element.newsBody);
				break;
			}
		}
		ButtonAcceptLabel.SetKey("tid_message_newsupgrade_button");
	}

	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (element.resource != null)
		{
			switch (element.messageType)
			{
			case InboxMessageType.upgrade_reward:
				UserState.Instance.AddResource(element.resource, "AppUpgrade", string.Empty);
				break;
			case InboxMessageType.add_resource:
				UserState.Instance.AddResource(element.resource, "CustomerSupportReward", string.Empty);
				break;
			}
		}
	}
}
