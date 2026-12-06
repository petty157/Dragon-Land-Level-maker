using SocialPoint.Attributes;
using SocialPoint.Base;

namespace SocialPoint.ServerSync
{
	public delegate void CommandErrorDelegate(Command cmd, Error err, Attr resp);
}
