using SocialPoint.Utils;

namespace SocialPoint.Crash
{
	public struct Breadcrumb
	{
		private long timestamp;

		private string info;

		public Breadcrumb(string info)
		{
			timestamp = TimeUtils.Timestamp;
			this.info = info;
		}

		public override string ToString()
		{
			return string.Format("{0} \t{1}", TimeUtils.GetTime(timestamp).ToString("yyyy/MM/dd HH:mm:ss"), info);
		}
	}
}
