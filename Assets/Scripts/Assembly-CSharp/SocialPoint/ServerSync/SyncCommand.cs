using System;
using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	public class SyncCommand : Command
	{
		private static readonly string DefaultKey = "data";

		private static readonly string TypeName = "sync";

		private static readonly string KeyKey = "key";

		private static readonly string ValueKey = "value";

		public SyncCommand(Attr value)
			: this(DefaultKey, value)
		{
		}

		public SyncCommand(byte[] value)
			: this(DefaultKey, value)
		{
		}

		public SyncCommand(string value)
			: this(DefaultKey, value)
		{
		}

		public SyncCommand(string key, Attr value)
			: base(TypeName)
		{
			AttrDic attrDic = Init(key);
			attrDic.Set(ValueKey, value);
		}

		public SyncCommand(string key, string value)
			: base(TypeName)
		{
			AttrDic attrDic = Init(key);
			attrDic.SetValue(ValueKey, value);
		}

		public SyncCommand(string key, byte[] value)
			: base(TypeName)
		{
			AttrDic attrDic = Init(key);
			attrDic.SetValue(ValueKey, Convert.ToBase64String(value));
		}

		private AttrDic Init(string key)
		{
			Unique = true;
			Atomic = true;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(KeyKey, key);
			Arguments = attrDic;
			return attrDic;
		}
	}
}
