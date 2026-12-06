using System;

public class CommandErrorResult : EventArgs
{
	public bool Result { get; private set; }

	public CommandErrorResult(bool result)
	{
		Result = result;
	}
}
