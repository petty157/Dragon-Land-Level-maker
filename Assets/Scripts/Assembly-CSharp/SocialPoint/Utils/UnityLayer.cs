using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	[Serializable]
	public class UnityLayer
	{
		[SerializeField]
		public int LayerIndex;

		public int Mask
		{
			get
			{
				return 1 << LayerIndex;
			}
		}

		public void Set(int layerIndex)
		{
			if (layerIndex > 0 && layerIndex < 32)
			{
				LayerIndex = layerIndex;
			}
		}
	}
}
