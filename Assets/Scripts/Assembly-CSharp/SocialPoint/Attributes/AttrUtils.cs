using SocialPoint.Base;

namespace SocialPoint.Attributes
{
	public static class AttrUtils
	{
		private const string ErrorKey = "error";

		private const string ErrorCodeKey = "code";

		private const string ErrorMessageKey = "message";

		private const string ErrorClientMessageKey = "client_message";

		private const string ErrorClientLocalizeKey = "client_localize";

		public static Error GetError(Attr data)
		{
			if (data == null)
			{
				return null;
			}
			AttrDic asDic = data.AsDic;
			if (!asDic.ContainsKey("error"))
			{
				return null;
			}
			AttrDic asDic2 = asDic.Get("error").AsDic;
			Error error = new Error();
			if (asDic2.ContainsKey("message"))
			{
				error.Msg = asDic2.GetValue("message").ToString();
			}
			if (asDic2.ContainsKey("code"))
			{
				error.Code = asDic2.GetValue("code").ToInt();
			}
			if (asDic2.ContainsKey("client_message"))
			{
				error.ClientMsg = asDic2.GetValue("client_message").ToString();
			}
			if (asDic2.ContainsKey("client_localize"))
			{
				error.ClientLocalize = asDic2.GetValue("client_localize").ToString();
			}
			return error;
		}
	}
}
