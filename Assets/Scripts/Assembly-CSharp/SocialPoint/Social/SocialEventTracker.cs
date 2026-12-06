using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Social
{
	public static class SocialEventTracker
	{
		public const string LoginStartEventName = "link.start_linking";

		public const string LoginEndEventName = "link.finish_linking";

		public const string AttrKeyLink = "link";

		public const string AttrKeyUID = "uid";

		public const string AttrKeyPlatform = "platform";

		public const string AttrKeyResult = "result";

		public const string PlatformFBLink = "fb";

		public const string PlatformGCLink = "gc";

		public const string PlatformGPLink = "gp";

		public static string CreateLoginSessionUID()
		{
			return RandomUtils.GetUuid("N");
		}

		public static void TrackLoginStartEvent(string uid, string platform, TrackEventDelegate del)
		{
			if (del != null)
			{
				AttrDic attrDic = new AttrDic();
				attrDic.SetValue("uid", uid);
				attrDic.SetValue("platform", platform);
				AttrDic attrDic2 = new AttrDic();
				attrDic2.Set("link", attrDic);
				del("link.start_linking", attrDic2);
			}
		}

		public static void TrackLoginEndEvent(string uid, string result, string platform, TrackEventDelegate del)
		{
			if (del != null)
			{
				AttrDic attrDic = new AttrDic();
				attrDic.SetValue("uid", uid);
				attrDic.SetValue("result", result);
				attrDic.SetValue("platform", platform);
				AttrDic attrDic2 = new AttrDic();
				attrDic2.Set("link", attrDic);
				del("link.finish_linking", attrDic2);
			}
		}
	}
}
