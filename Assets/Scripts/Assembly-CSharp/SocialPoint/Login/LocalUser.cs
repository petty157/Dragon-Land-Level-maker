using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	public class LocalUser : User
	{
		private const string kAttrKeySessionId = "session_id";

		private const string kAttrKeyIsNewUser = "is_ngu";

		private const string kAttrKeyIsAnonymous = "is_anonymous";

		private const string kAttrKeyEnableFacebook = "enable_facebook";

		private const string kAttrKeyVideoAdsGDPRConsent = "videoads_gdpr_consent";

		private const string kAttrKeyAttributionAnonymizeData = "attribution_anonymize_data";

		public string SessionId { get; set; }

		public bool IsNewUser { get; private set; }

		public bool IsAnonymous { get; set; }

		public bool IsFacebookEnabled { get; set; }

		public bool IsVideoAdsAnonymous { get; set; }

		public string AttributionAnonymizeData { get; set; }

		public LocalUser()
		{
		}

		public LocalUser(ulong userId, List<UserMapping> links, Attr data)
			: base(userId, links)
		{
			AttrDic asDic = data.AsDic;
			SessionId = asDic.GetValue("session_id").ToString();
			IsNewUser = asDic.GetValue("is_ngu").ToBool();
			setGDPRDataDic(asDic);
		}

		public LocalUser(LocalUser other)
			: base(other)
		{
			SessionId = other.SessionId;
		}

		public void setGDPRDataDic(AttrDic dict)
		{
			IsAnonymous = dict.GetValue("is_anonymous").ToBool();
			IsFacebookEnabled = !IsAnonymous;
			if (dict.ContainsKey("enable_facebook"))
			{
				IsFacebookEnabled = dict.GetValue("enable_facebook").ToBool();
			}
			IsVideoAdsAnonymous = IsAnonymous;
			if (dict.ContainsKey("videoads_gdpr_consent"))
			{
				IsVideoAdsAnonymous = dict.GetValue("videoads_gdpr_consent").ToBool();
			}
			AttributionAnonymizeData = ((!IsAnonymous) ? "never" : "before_install");
			if (dict.ContainsKey("attribution_anonymize_data"))
			{
				AttributionAnonymizeData = dict.GetValue("attribution_anonymize_data").ToString();
			}
		}

		public override string ToString()
		{
			return string.Format("{0} // [LocalUser: SessionId={1}]", base.ToString(), SessionId);
		}
	}
}
