using SocialPoint.Attributes;
using SocialPoint.ServerSync;

namespace SocialPoint.Login
{
	public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);
}
