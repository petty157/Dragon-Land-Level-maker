using SocialPoint.Attributes;
using SocialPoint.ServerSync;

public class DLCommand : Command
{
	public DLCommand(string name, Attr args = null, bool unique = false, bool atomic = true)
		: base(name, args, unique, atomic)
	{
	}
}
