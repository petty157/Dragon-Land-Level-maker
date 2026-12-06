using System;

namespace SocialPoint.Notifications
{
	public class Notification
	{
		public string Title = string.Empty;

		public string Message = string.Empty;

		[Obsolete("Not supported anymore")]
		public int IconBadgeNumber;

		public long FireDelay;

		[Obsolete("Not supported anymore")]
		public long RepeatingSeconds;

		[Obsolete("Use Title")]
		public string AlertAction
		{
			get
			{
				return Title;
			}
			set
			{
				Title = value;
			}
		}

		[Obsolete("Use Message")]
		public string AlertBody
		{
			get
			{
				return Message;
			}
			set
			{
				Message = value;
			}
		}

		[Obsolete("Use FireDelay")]
		public DateTime FireDate
		{
			get
			{
				return DateTime.Now.ToLocalTime().AddSeconds(FireDelay);
			}
			set
			{
				FireDelay = (long)value.Subtract(DateTime.Now.ToLocalTime()).TotalSeconds;
			}
		}

		public override string ToString()
		{
			return string.Format("Notification: -- Title: {0}-- Message: {1}  -- FireDelay: {2}", Title, Message, FireDelay);
		}
	}
}
