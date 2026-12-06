public class NetworkEvents
{
	public enum ENetCode : byte
	{
		ROOM_INFO = 1,
		DRAGONS_SET = 2,
		ENTER_NETWORK_LOBBY = 3,
		DATA_PREPARE_TO_START = 10,
		DATA_ENTER_GOALZONE = 11,
		DATA_RACE_FINISHED = 12,
		DATA_UPDATE_FINAL_RANK = 13,
		DATA_START_PODIUM = 14,
		DATA_GET_GEM = 15
	}
}
