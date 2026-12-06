using SocialPoint.Attributes;
using SocialPoint.ServerSync;

public class DLSyncCommand : SyncCommand
{
	public DLSyncCommand(Attr value)
		: base(value)
	{
	}

	public DLSyncCommand(byte[] value)
		: base(value)
	{
	}

	public DLSyncCommand(string value)
		: base(value)
	{
	}
}
