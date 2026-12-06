public class DialogBoss
{
	public enum Speaker
	{
		NONE = 0,
		PLAYER = 1,
		BOSS = 2
	}

	public Speaker speaker { get; private set; }

	public string TextDialog { get; private set; }

	public DialogBoss(string speakerS, string text)
	{
		if (speakerS.CompareTo("p") == 0)
		{
			speaker = Speaker.PLAYER;
		}
		else
		{
			speaker = Speaker.BOSS;
		}
		TextDialog = text;
	}
}
