public class DLFriend
{
	private string id;

	private string name;

	private FRIEND_STATE state;

	private bool isBot;

	public string ID
	{
		get
		{
			return id;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
	}

	public bool IsBot
	{
		get
		{
			return isBot;
		}
	}

	public FRIEND_STATE State
	{
		get
		{
			return state;
		}
	}

	public DLFriend(string aid, string aname, FRIEND_STATE astate, bool bot = false)
	{
		id = aid;
		name = aname;
		state = astate;
		isBot = bot;
	}
}
