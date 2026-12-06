using System.Collections;

namespace SocialPoint.Network
{
	public abstract class BaseYieldHttpConnection : IHttpConnection
	{
		public abstract IEnumerator Update();

		public abstract void Cancel();

		public abstract void RemoveEvent();
	}
}
