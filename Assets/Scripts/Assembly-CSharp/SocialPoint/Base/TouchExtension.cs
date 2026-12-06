using UnityEngine;

namespace SocialPoint.Base
{
	public static class TouchExtension
	{
		public static Vector2 NormalizedDeltaPosition(this Touch touch)
		{
			Vector2 deltaPosition = touch.deltaPosition;
			if (touch.deltaTime > 0f)
			{
				deltaPosition *= Time.deltaTime / touch.deltaTime;
			}
			return deltaPosition;
		}
	}
}
