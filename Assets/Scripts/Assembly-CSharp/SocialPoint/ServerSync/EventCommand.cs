using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	public class EventCommand : Command
	{
		private static readonly string TypeName = "event";

		private static readonly string NameKey = "type";

		private static readonly string DataKey = "data";

		public EventCommand(string name, Attr data)
			: base(TypeName)
		{
			Atomic = false;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(NameKey, name);
			attrDic.Set(DataKey, data);
			Arguments = attrDic;
		}
	}
}
