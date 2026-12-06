using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	public class PushEnabledCommand : Command
	{
		private static readonly string TypeName = "push_enabled";

		private static readonly string TokenKey = "token";

		public PushEnabledCommand(string token)
			: base(TypeName)
		{
			Atomic = true;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(TokenKey, token);
			Arguments = attrDic;
		}
	}
}
