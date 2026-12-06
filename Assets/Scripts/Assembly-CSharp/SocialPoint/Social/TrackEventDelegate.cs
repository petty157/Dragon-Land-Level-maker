using SocialPoint.Attributes;
using SocialPoint.ServerSync;

namespace SocialPoint.Social
{
	public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);
}
