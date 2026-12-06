using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	public class LoginUpgradeData
	{
		private const string AttrKeyUpgradeMessage = "message";

		private const string AttrKeyUpgradeVersion = "version";

		public UpgradeType Type;

		public string Message;

		public string Version;

		public LoginUpgradeData(UpgradeType type, Attr data = null)
		{
			Type = type;
			if (data != null && data.AttrType == AttrType.DICTIONARY)
			{
				AttrDic asDic = data.AsDic;
				Message = asDic.Get("message").AsValue.ToString();
				Version = asDic.GetValue("version").AsValue.ToString();
			}
		}
	}
}
