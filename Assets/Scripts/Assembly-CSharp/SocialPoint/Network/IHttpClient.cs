using System;

namespace SocialPoint.Network
{
	public interface IHttpClient : IDisposable
	{
		[Obsolete("Please use the RequestSetup event to set default request values")]
		string DefaultProxy { set; }

		event HttpRequestDelegate RequestSetup;

		IHttpConnection Send(HttpRequest request, HttpResponseDelegate del = null);
	}
}
