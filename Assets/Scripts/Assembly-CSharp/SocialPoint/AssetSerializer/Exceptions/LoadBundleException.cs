using System;

namespace SocialPoint.AssetSerializer.Exceptions
{
	public class LoadBundleException : Exception
	{
		private string message = string.Empty;

		public LoadBundleException(string msg)
		{
			message = msg;
		}

		public override string ToString()
		{
			return "LoadBundleException - Error: " + message;
		}
	}
}
