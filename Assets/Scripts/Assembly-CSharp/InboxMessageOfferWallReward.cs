public class InboxMessageOfferWallReward : InboxMessage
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
		MessageSubject.SetKey(element.newsSubject);
		MessageBody.SetKey(element.newsBody);
		ButtonAcceptLabel.SetKey("tid_message_offerwall_button");
	}

	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (element.resource != null)
		{
			UserState.Instance.AddResource(element.resource, "OfferWall", string.Empty);
		}
	}
}
