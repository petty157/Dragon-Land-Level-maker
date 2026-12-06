using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class CrossPromotionIconConfiguration : MonoBehaviour
	{
		[SerializeField]
		private Texture[] _textures;

		[SerializeField]
		private float _frameDelay = 0.0333f;

		[SerializeField]
		private float _startDelay;

		public Texture[] Textures
		{
			get
			{
				return _textures;
			}
		}

		public float FrameDelay
		{
			get
			{
				return _frameDelay;
			}
		}

		public float StartDelay
		{
			get
			{
				return _startDelay;
			}
		}
	}
}
