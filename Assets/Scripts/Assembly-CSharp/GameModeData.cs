using System;

public class GameModeData
{
	public int Id { get; private set; }

	public GAMEMODE Type { get; set; }

	public bool ShowInLobby { get; private set; }

	public bool ComingSoon { get; private set; }

	public int OrderInLobby { get; private set; }

	public string Card { get; private set; }

	public bool HasGameState { get; private set; }

	public GameModeData(int id, string type, bool showInLobby, bool comingSoon, int orderInLobby, string card, bool hasGameState)
	{
		Id = id;
		if (Enum.IsDefined(typeof(GAMEMODE), type))
		{
			Type = (GAMEMODE)(int)Enum.Parse(typeof(GAMEMODE), type);
		}
		else
		{
			Type = GAMEMODE.NONE;
		}
		ShowInLobby = showInLobby;
		ComingSoon = comingSoon;
		OrderInLobby = orderInLobby;
		Card = card;
		HasGameState = hasGameState;
	}
}
