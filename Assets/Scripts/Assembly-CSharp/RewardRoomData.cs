using System.Collections.Generic;

public class RewardRoomData
{
	private int _idRoom;

	private int _idLevel;

	private int _chestAvailable;

	private List<ResourceData> _resources;

	public int IdRoom
	{
		get
		{
			return _idRoom;
		}
	}

	public int IdLevel
	{
		get
		{
			return _idLevel;
		}
	}

	public int NumChestAvailable
	{
		get
		{
			return _chestAvailable;
		}
	}

	public int LengthResources
	{
		get
		{
			return _resources.Count;
		}
	}

	public RewardRoomData(int idRoom, int idLevel, int chestAvailable, List<ResourceData> resources)
	{
		_idRoom = idRoom;
		_idLevel = idLevel;
		_chestAvailable = chestAvailable;
		_resources = resources;
	}

	public ResourceData GetResourceById(int id)
	{
		if (id >= _resources.Count)
		{
			return null;
		}
		return _resources[id];
	}
}
