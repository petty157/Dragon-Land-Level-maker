using System.Collections.Generic;
using System.Linq;
using System.Text;
using SocialPoint.Attributes;

namespace SocialPoint.Social
{
	public class FacebookAppRequest : FacebookRequest
	{
		private static readonly string RequestIdResultParam = "request";

		private static readonly string RequestCancelledParam = "cancelled";

		private static readonly string RequestErrorMesageParam = "error_code";

		private static readonly string ToSeparator = ",";

		private static readonly string ActionTypeSend = "send";

		private static readonly string ActionTypeAskFor = "askfor";

		public string RequestId { get; set; }

		public bool RequestCancelled { get; set; }

		public List<string> To { get; set; }

		public List<string> Processed { get; set; }

		public string Message { get; set; }

		public string Title { get; set; }

		public AttrDic ResultParams { get; set; }

		public bool FrictionLess { get; set; }

		public string ActionType { get; private set; }

		public string ObjectId { get; private set; }

		public string[] ExcludeIds { get; set; }

		public List<object> Filters { get; set; }

		public string ResultUrl
		{
			set
			{
				Result = new JsonAttrParser().ParseString(value).AsDic;
			}
		}

		public byte[] ResultData
		{
			set
			{
				ResultUrl = Encoding.UTF8.GetString(value);
			}
		}

		public AttrDic Result
		{
			set
			{
				RequestCancelled = false;
				ResultParams = value;
				if (ResultParams.Get(RequestIdResultParam) != null)
				{
					RequestId = ResultParams.GetValue(RequestIdResultParam).ToString();
				}
				RequestCancelled = ResultParams.GetValue(RequestCancelledParam).ToBool() || ResultParams.GetValue(RequestErrorMesageParam).ToLong() == IFacebook.ErrorDialogButtonCancelled;
			}
		}

		public FacebookAppRequest()
		{
			FrictionLess = false;
			To = new List<string>();
			Processed = new List<string>();
			ExcludeIds = null;
			Filters = null;
		}

		public FacebookAppRequest(string message)
			: this()
		{
			Message = message;
		}

		public void SetTo(string to)
		{
			To.Clear();
			To.AddRange(to.Split(ToSeparator.ToArray()));
		}

		public string GetTo()
		{
			return string.Join(ToSeparator, To.ToArray());
		}

		public void SetSendObject(string objectId)
		{
			ActionType = ActionTypeSend;
			ObjectId = objectId;
		}

		public void SetAskForObject(string objectId)
		{
			ActionType = ActionTypeAskFor;
			ObjectId = objectId;
		}
	}
}
