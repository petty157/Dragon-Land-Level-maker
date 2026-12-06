using System;

public class UpdateNodesNextVersionData
{
	public enum ACTION
	{
		NONE = 0,
		REMOVE = 1,
		UPDATE = 2
	}

	public string EpisodeId { get; private set; }

	public int LevelToRemove { get; private set; }

	public int LevelNew { get; private set; }

	public ACTION Action { get; private set; }

	public LevelData.GameType GameType { get; private set; }

	public UpdateNodesNextVersionData(string episodeId, int levelToRemove, int levelNew, string action, string gameType)
	{
		EpisodeId = episodeId;
		LevelToRemove = levelToRemove;
		LevelNew = levelNew;
		if (string.IsNullOrEmpty(action))
		{
			Action = ACTION.NONE;
		}
		else if (Enum.IsDefined(typeof(ACTION), action.ToUpper()))
		{
			Action = (ACTION)(int)Enum.Parse(typeof(ACTION), action.ToUpper());
		}
		else
		{
			Action = ACTION.NONE;
		}
		if (string.IsNullOrEmpty(gameType))
		{
			GameType = LevelData.GameType.NONE;
		}
		else if (Enum.IsDefined(typeof(LevelData.GameType), gameType.ToUpper()))
		{
			GameType = (LevelData.GameType)(int)Enum.Parse(typeof(LevelData.GameType), gameType.ToUpper());
		}
		else
		{
			GameType = LevelData.GameType.NONE;
		}
	}
}
