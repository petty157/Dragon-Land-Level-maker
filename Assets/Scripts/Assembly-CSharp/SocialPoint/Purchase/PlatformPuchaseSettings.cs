using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public class PlatformPuchaseSettings
	{
		public delegate void SetBoolSettingDelegate(bool settingValue);

		public const string IOSUseAppReceiptKey = "IOSUseAppReceiptKey";

		public const string IOSUseDetailedLogKey = "IOSUseDetailedLogKey";

		public const string IOSSendTransactionUpdateEventsKey = "IOSSendTransactionUpdateEventsKey";

		public const string AndroidUseDetailedLogKey = "AndroidUseDetailedLogKey";

		public static AttrDic GetDebugSettings()
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("AndroidUseDetailedLogKey", true);
			return attrDic;
		}

		public static void SetBoolSetting(AttrDic settings, string key, SetBoolSettingDelegate Setter)
		{
			if (settings.ContainsKey(key))
			{
				Setter(settings.GetValue(key).ToBool());
			}
		}
	}
}
