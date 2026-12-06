using SocialPoint.Attributes;

namespace SocialPoint.Social
{
	public class FacebookRequest
	{
		public AttrDic AdditionalData { get; private set; }

		public FacebookRequest()
		{
			AdditionalData = new AttrDic();
		}

		public string AdditionalDataToString()
		{
			return AdditionalData.ToString();
		}
	}
}
