public class InboxMessageTournamentEnd : InboxMessage
{
	public override void ShowMessageElements()
	{
		MessageSubject.SetKey("tid_message_tournament_end_KO_title");
		MessageBody.SetKey("tid_message_tournament_end_KO_description", false, PrototypeHelper.FormatValueWithPoints(element.position), PrototypeHelper.FormatValueWithPoints(element.points));
		ButtonAcceptLabel.SetKey("tid_message_tournament_end_KO_button");
	}
}
