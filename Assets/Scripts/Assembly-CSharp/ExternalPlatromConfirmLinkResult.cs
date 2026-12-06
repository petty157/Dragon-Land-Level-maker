using System;

public class ExternalPlatromConfirmLinkResult : EventArgs
{
	public bool LinkExternalAccount { get; private set; }

	public ExternalPlatromConfirmLinkResult(bool result)
	{
		LinkExternalAccount = result;
	}
}
