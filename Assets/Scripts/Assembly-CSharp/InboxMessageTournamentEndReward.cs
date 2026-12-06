public class InboxMessageTournamentEndReward : InboxMessage
{
	public UISprite MessageSpriteExtra;

	public UILabel MessageTextExtra;

	public override void ShowMessageElements()
	{
		MessageBody.SetKey("tid_message_tournament_end_OK_description", false, PrototypeHelper.FormatValueWithPoints(element.position));
		if (element.resource != null)
		{
			ElementSpriteName = GameResourcesManager.GetIconResource(element.resource);
			ElementNumber = element.resource.Value;
			MessageSpriteExtra.spriteName = ElementSpriteName;
			if (element.resource.TypeResource == GameResourcesManager.ResourceType.DRAGON)
			{
				if (element.resource.HasValidDragonOrSkin())
				{
					SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(element.resource.Type);
					DragonData dragonById = GameData.Instance.GetDragonById(dragonSkinsByUniqueSkinId.DragonID);
					string text = MessageBody.text + "\n" + string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_reward_dragon"), ServiceLocator.Instance.LocalizationManager.GetWord(dragonById.Name));
					MessageBody.SetText(text);
				}
			}
			else if (element.resource.TypeResource == GameResourcesManager.ResourceType.SKIN && element.resource.HasValidDragonOrSkin())
			{
				SkinsDragon dragonSkinsByUniqueSkinId2 = GameData.Instance.GetDragonSkinsByUniqueSkinId(element.resource.Type);
				DragonData dragonById2 = GameData.Instance.GetDragonById(dragonSkinsByUniqueSkinId2.DragonID);
				string text2 = MessageBody.text + "\n" + string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_reward_skin"), ServiceLocator.Instance.LocalizationManager.GetWord(dragonSkinsByUniqueSkinId2.Name), ServiceLocator.Instance.LocalizationManager.GetWord(dragonById2.Name));
				MessageBody.SetText(text2);
			}
			MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(ElementNumber));
		}
		else
		{
			MessageSpriteExtra.gameObject.SetActive(false);
			MessageTextExtra.gameObject.SetActive(false);
		}
		MessageSubject.SetKey("tid_message_tournament_end_OK_title");
		ButtonAcceptLabel.SetKey("tid_message_tournament_end_OK_button");
	}

	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (element.resource != null)
		{
			MPCategory category = element.category;
			EventTrackerHelper.TournamentEndReward(element.resource.TypeResource.ToString(), element.resource.Value, element.resource.Type.ToString(), category.ToString(), element.position);
			UserState.Instance.AddResource(element.resource, "Tournament", category.ToString());
		}
	}
}
