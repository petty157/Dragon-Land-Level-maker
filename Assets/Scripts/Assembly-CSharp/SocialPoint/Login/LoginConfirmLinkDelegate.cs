using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	public delegate void LoginConfirmLinkDelegate(ILink link, LinkConfirmType type, Attr data, LoginConfirmBackLinkDelegate cbk);
}
