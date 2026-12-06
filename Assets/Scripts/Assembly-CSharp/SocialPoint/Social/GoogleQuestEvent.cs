namespace SocialPoint.Social
{
	public class GoogleQuestEvent
	{
		public enum EventType
		{
			None = 0,
			Accept = 1,
			ClaimMilestone = 2
		}

		public static GoogleQuestEvent Empty = new GoogleQuestEvent();

		public string QuestId { get; private set; }

		public string MilestoneId { get; private set; }

		public EventType Type { get; private set; }

		private GoogleQuestEvent()
		{
			Type = EventType.None;
		}

		public static GoogleQuestEvent CreateAcceptEvent(string questId)
		{
			GoogleQuestEvent googleQuestEvent = new GoogleQuestEvent();
			googleQuestEvent.Type = EventType.Accept;
			googleQuestEvent.QuestId = questId;
			return googleQuestEvent;
		}

		public static GoogleQuestEvent CreateMilestoneEvent(string questId, string milestoneId)
		{
			GoogleQuestEvent googleQuestEvent = new GoogleQuestEvent();
			googleQuestEvent.Type = EventType.ClaimMilestone;
			googleQuestEvent.QuestId = questId;
			googleQuestEvent.MilestoneId = milestoneId;
			return googleQuestEvent;
		}
	}
}
