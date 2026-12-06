public class InboxMessageTournamentReward : InboxMessage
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
		MessageSubject.SetKey("tid_message_tournament_reward_title");
		MessageBody.SetKey("tid_message_tournament_reward_description");
		ButtonAcceptLabel.SetKey("tid_message_tournament_reward_button");
	}

	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		int id = -1;
		MPTournamentGoalData tournamentsGoalsById = GameData.Instance.GetTournamentsGoalsById(element.goalRewardId);
		if (tournamentsGoalsById != null)
		{
			id = tournamentsGoalsById.NumID;
		}
		if (element.resource != null)
		{
			EventTrackerHelper.GoalCompleted(id, "Tournament");
			UserState.Instance.AddResource(element.resource, "Tournament", string.Empty);
		}
	}
}
