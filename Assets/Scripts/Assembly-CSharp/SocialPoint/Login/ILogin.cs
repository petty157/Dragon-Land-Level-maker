using System;
using SocialPoint.Base;
using SocialPoint.Network;

namespace SocialPoint.Login
{
	public interface ILogin : IDisposable
	{
		ulong UserId { get; set; }

		string SessionId { get; }

		event LoginHttpRequestDelegate HttpRequestEvent;

		event LoginNewUserDelegate NewUserEvent;

		event LoginUpdateUserDelegate UpdateUserEvent;

		event NewGenericDataDelegate NewGenericDataEvent;

		event LoginNewLinkDelegate NewLinkBeforeFriendsEvent;

		event LoginNewLinkDelegate NewLinkAfterFriendsEvent;

		event LoginConfirmLinkDelegate ConfirmLinkEvent;

		event LoginErrorDelegate ErrorEvent;

		event RestartDelegate RestartEvent;

		void SetupHttpRequest(HttpRequest req, string uri);

		void Login(ErrorDelegate cbk = null, LinkFilter filter = LinkFilter.Auto);
	}
}
