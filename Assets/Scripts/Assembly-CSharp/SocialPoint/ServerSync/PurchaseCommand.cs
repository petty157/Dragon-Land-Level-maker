using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	public class PurchaseCommand : Command
	{
		private static readonly string TypeName = "purchase";

		private static readonly string ReceiptKey = "receipt";

		private static readonly string GatewayKey = "gateway";

		public PurchaseCommand(string receipt, string store)
			: base(TypeName)
		{
			Atomic = false;
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue(ReceiptKey, receipt);
			attrDic.SetValue(GatewayKey, store);
			Arguments = attrDic;
		}
	}
}
