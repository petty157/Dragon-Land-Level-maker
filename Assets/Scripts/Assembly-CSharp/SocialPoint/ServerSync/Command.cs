using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Utils;

namespace SocialPoint.ServerSync
{
	public class Command
	{
		public string Id;

		public string Name;

		public long Timestamp;

		public bool Unique;

		public bool Atomic;

		public Attr Arguments;

		private static readonly string AttrKeyName = "cmd";

		private static readonly string AttrKeyId = "cid";

		private static readonly string AttrKeyTimestamp = "ts";

		private static readonly string AttrKeyArguments = "args";

		private static readonly string AttrKeyUnique = "unique";

		private static readonly string AttrKeyAtomic = "atomic";

		public Command(string name, Attr args = null, bool unique = false, bool atomic = true)
		{
			Id = RandomUtils.GetUuid();
			Name = name;
			Arguments = args;
			Unique = unique;
			Atomic = atomic;
			Timestamp = TimeUtils.Timestamp;
		}

		public Command(Attr data)
		{
			FromAttr(data);
		}

		public override string ToString()
		{
			return ToAttr().ToString();
		}

		public void FromAttr(Attr data)
		{
			AttrDic assertDic = data.AssertDic;
			Id = assertDic.GetValue(AttrKeyId).ToString();
			Name = assertDic.GetValue(AttrKeyName).ToString();
			Timestamp = assertDic.GetValue(AttrKeyTimestamp).ToLong();
			Unique = assertDic.GetValue(AttrKeyUnique).ToBool();
			Atomic = assertDic.GetValue(AttrKeyAtomic).ToBool();
			Arguments = assertDic.Get(AttrKeyArguments);
		}

		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(AttrKeyId, Id);
			attrDic.SetValue(AttrKeyName, Name);
			attrDic.SetValue(AttrKeyUnique, Unique);
			attrDic.SetValue(AttrKeyAtomic, Atomic);
			attrDic.SetValue(AttrKeyTimestamp, Timestamp);
			if (Arguments != null)
			{
				attrDic.Set(AttrKeyArguments, Arguments);
			}
			return attrDic;
		}

		public Attr ToRequestAttr()
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(AttrKeyId, Id);
			attrDic.SetValue(AttrKeyName, Name);
			attrDic.SetValue(AttrKeyTimestamp, Timestamp);
			if (Arguments != null)
			{
				attrDic.Set(AttrKeyArguments, Arguments);
			}
			return attrDic;
		}

		public Error Validate(Attr response)
		{
			return null;
		}
	}
}
