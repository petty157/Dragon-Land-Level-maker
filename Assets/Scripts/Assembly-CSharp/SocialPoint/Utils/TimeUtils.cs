using System;
using System.Collections;

namespace SocialPoint.Utils
{
	public static class TimeUtils
	{
		public delegate void OffsetChangeDelegate(TimeSpan change);

		private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		private static TimeSpan _offset = default(TimeSpan);

		public static TimeSpan Offset
		{
			get
			{
				return _offset;
			}
			set
			{
				if (_offset != value)
				{
					TimeSpan change = value - _offset;
					_offset = value;
					if (TimeUtils.OffsetChanged != null)
					{
						TimeUtils.OffsetChanged(change);
					}
				}
			}
		}

		private static long SecondsOffset
		{
			get
			{
				return GetTimestamp(Offset);
			}
		}

		public static DateTime Now
		{
			get
			{
				return DateTime.UtcNow + Offset;
			}
		}

		[Obsolete("Use the Timestamp property instead")]
		public static long TimeStamp
		{
			get
			{
				return Timestamp;
			}
		}

		[Obsolete("Use the TimestampDouble property instead")]
		public static long TimeStampD
		{
			get
			{
				return Timestamp;
			}
		}

		public static long Timestamp
		{
			get
			{
				return GetTimestamp(Now);
			}
		}

		public static double TimestampDouble
		{
			get
			{
				return GetTimestampDouble(Now);
			}
		}

		public static long TimestampMilliseconds
		{
			get
			{
				return GetTimestampMilliseconds(Now);
			}
		}

		public static event OffsetChangeDelegate OffsetChanged;

		public static long GetTimestamp(TimeSpan span)
		{
			return (long)Offset.TotalSeconds;
		}

		public static long GetTimestamp(DateTime dt)
		{
			return (long)dt.Subtract(Epoch).TotalSeconds;
		}

		public static DateTime GetDateTime(long ts)
		{
			return Epoch.AddSeconds(ts);
		}

		public static double GetTimestampDouble(DateTime dt)
		{
			return dt.Subtract(Epoch).TotalSeconds;
		}

		public static long GetTimestampMilliseconds(DateTime dt)
		{
			return (long)dt.Subtract(Epoch).TotalMilliseconds;
		}

		public static DateTime GetTime(double timestamp)
		{
			return Epoch.AddSeconds(timestamp).ToLocalTime();
		}

		public static string FormatTime(long timeInSeconds)
		{
			return FormatTime((float)timeInSeconds);
		}

		public static string FormatTime(float time)
		{
			TimeSpan ts = TimeSpan.FromSeconds(time);
			if (ts.Days > 0)
			{
				if (ts.Hours > 0)
				{
					return ts.FormatTime("{0}d {1}h");
				}
				return ts.FormatTime("{0}d");
			}
			if (ts.Hours > 0)
			{
				if (ts.Minutes > 0)
				{
					return ts.FormatTime("{1}h {2}m");
				}
				return ts.FormatTime("{1}h");
			}
			if (ts.Minutes > 0)
			{
				if (ts.Seconds > 0)
				{
					return ts.FormatTime("{2}m {3}s");
				}
				return ts.FormatTime("{2}m ");
			}
			return ts.FormatTime("{3}s");
		}

		public static string FormatTime(this TimeSpan ts, string formatString)
		{
			return string.Format(formatString, ts.Days, ts.Hours, ts.Minutes, ts.Seconds);
		}

		public static IEnumerator WaitForRealSeconds(float time)
		{
			double start = TimestampDouble;
			while (TimestampDouble < start + (double)time)
			{
				yield return null;
			}
		}

		public static DateTime ToDateTime(this int timestamp)
		{
			return timestamp.ToDateTime();
		}

		public static DateTime ToDateTime(this long timestamp)
		{
			return Epoch.AddSeconds(timestamp).ToLocalTime();
		}

		public static DateTime ToUtcDateTime(long ts)
		{
			return Epoch.AddSeconds(ts);
		}
	}
}
