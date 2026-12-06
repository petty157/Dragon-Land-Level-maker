using System.Collections.Generic;

namespace SocialPoint.Utils
{
	internal class ReverseComparer<TPriority> : IComparer<TPriority>
	{
		private IComparer<TPriority> _comparer;

		public ReverseComparer(IComparer<TPriority> comparer = null)
		{
			if (comparer == null)
			{
				comparer = Comparer<TPriority>.Default;
			}
			_comparer = comparer;
		}

		public int Compare(TPriority x, TPriority y)
		{
			return -1 * _comparer.Compare(x, y);
		}
	}
}
