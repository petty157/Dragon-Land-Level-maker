public class InboxMessageTournamentDemotion : InboxMessage
{
	private UISprite spriteChange;

	public override void ShowMessageElements()
	{
		MPCategory category = element.category;
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_tournament_category_name_" + category.ToString().ToLower());
		MessageSubject.SetKey("tid_message_tournament_demotion_title");
		MessageBody.SetKey("tid_message_tournament_demotion_description", false, word);
		ButtonAcceptLabel.SetKey("tid_message_tournament_demotion_button");
	}
}
