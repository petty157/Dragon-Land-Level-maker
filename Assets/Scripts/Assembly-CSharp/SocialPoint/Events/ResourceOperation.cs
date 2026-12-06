using SocialPoint.Attributes;

namespace SocialPoint.Events
{
	public class ResourceOperation
	{
		public string Resource;

		public int Amount;

		public string Category;

		public string Subcategory;

		public AttrDic AdditionalData;

		private bool _potentialAmountSet;

		private int _potentialAmount;

		public bool IsExcessLost;

		public int PotentialAmount
		{
			get
			{
				return (!_potentialAmountSet) ? Amount : _potentialAmount;
			}
			set
			{
				_potentialAmountSet = true;
				_potentialAmount = value;
			}
		}

		public int LostAmount
		{
			get
			{
				return IsExcessLost ? (PotentialAmount - Amount) : 0;
			}
		}
	}
}
