public class ProxyPlayer
{
	private DragonCharacterController _dcc;

	public ProxyPlayer(DragonCharacterController dcc)
	{
		_dcc = dcc;
	}

	public void ChangeDragon(DragonCharacterController dcc)
	{
		_dcc = dcc;
	}

	public DragonCharacterController GetDragon()
	{
		return _dcc;
	}

	public bool IsValidDragon()
	{
		return _dcc != null;
	}
}
