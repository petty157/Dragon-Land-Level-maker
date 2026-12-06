public class InboxMessageTournamentPromotion : InboxMessage
{
	private UISprite spriteChange;

	public override void ShowMessageElements()
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_tournament_category_name_" + element.category.ToString().ToLower());
		MessageSubject.SetKey("tid_message_tournament_promotion_title");
		MessageBody.text = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_tournament_promotion_description"), word);
		ButtonAcceptLabel.SetKey("tid_message_tournament_promotion_button");
	}
}
