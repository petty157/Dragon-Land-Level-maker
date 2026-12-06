using SocialPoint.Attributes;
using SocialPoint.ServerSync;
using SocialPoint.Utils;

namespace SocialPoint.Events
{
	public class Event
	{
		private const string AttrKeyType = "type";

		private const string AttrKeyTimestamp = "ts";

		private const string AttrKeyData = "data";

		private const string AttrKeyNum = "num";

		public const int NoNum = -1;

		public CommandErrorDelegate ResponseDelegate;

		public string Name;

		public long Timestamp;

		public AttrDic Data;

		public int Num = -1;

		public int Retries = -1;

		public bool CanRetry
		{
			get
			{
				return Retries != 0;
			}
		}

		public Event(string name, AttrDic data, CommandErrorDelegate responseDelegate = null)
		{
			Name = name;
			Data = data;
			Timestamp = TimeUtils.Timestamp;
			ResponseDelegate = responseDelegate;
		}

		public void FromAttr(Attr data)
		{
			AttrDic assertDic = data.AssertDic;
			Name = assertDic.GetValue("type").ToString();
			Timestamp = assertDic.GetValue("ts").ToLong();
			Num = ((!assertDic.ContainsKey("num")) ? (-1) : assertDic.GetValue("num").ToInt());
			Data = assertDic.Get("data").AsDic;
		}

		public void OnStart()
		{
			if (Retries > 0)
			{
				Retries--;
			}
		}

		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("type", Name);
			attrDic.SetValue("ts", Timestamp);
			attrDic.Set("data", Data);
			if (Num != -1)
			{
				attrDic.SetValue("num", Num);
			}
			return attrDic;
		}
	}
}
