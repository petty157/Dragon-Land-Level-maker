namespace SocialPoint.ServerSync
{
	public class PackedCommand
	{
		public Command Command;

		public CommandErrorDelegate Finished;

		public PackedCommand(Command cmd, CommandErrorDelegate finish = null)
		{
			Command = cmd;
			Finished = finish;
		}
	}
}
