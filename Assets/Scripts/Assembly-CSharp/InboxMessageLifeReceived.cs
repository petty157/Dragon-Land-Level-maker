public class InboxMessageLifeReceived : InboxMessage
{
	public UISprite MessageSpriteExtra;

	public UILabel MessageTextExtra;

	public override void ShowMessageElements()
	{
		switch (element.messageType)
		{
		case InboxMessageType.send_life:
			ShowMessageElementsLifeReceived();
			break;
		case InboxMessageType.ENERGY_RECEIVED:
			ShowMessageElementsEnergyReceived();
			break;
		}
	}

	public void ShowMessageElementsLifeReceived()
	{
		element.resource = new ResourceData(GameResourcesManager.ResourceType.LIVES, 1);
		GetMessagePicture();
		ElementSpriteName = GameResourcesManager.GetIconResource(element.resource);
		ElementNumber = element.resource.Value;
		MessageSubject.SetKey("tid_message_life_title", false, GetFacebookName());
		MessageBody.SetKey("tid_message_body_life_received");
		ButtonAcceptLabel.SetKey("tid_message_life_button");
		MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(ElementNumber));
		MessageSpriteExtra.spriteName = ElementSpriteName;
	}

	public void ShowMessageElementsEnergyReceived()
	{
		element.resource = new ResourceData(GameResourcesManager.ResourceType.ENERGY, 1);
		GetMessagePicture();
		ElementSpriteName = GameResourcesManager.GetIconResource(element.resource);
		ElementNumber = element.resource.Value;
		MessageSubject.SetKey("tid_message_energy_title", false, GetFacebookName());
		MessageBody.SetKey("tid_message_body_life_received");
		ButtonAcceptLabel.SetKey("tid_message_energy_button");
		MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(ElementNumber));
		MessageSpriteExtra.spriteName = ElementSpriteName;
	}

	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (element.resource != null)
		{
			UserState.Instance.AddResource(element.resource, "FaceBookFriend", string.Empty);
		}
	}
}
