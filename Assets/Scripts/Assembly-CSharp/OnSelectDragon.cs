using System;

public class OnSelectDragon : EventArgs
{
	public int Id { get; set; }

	public OnSelectDragon(int id)
	{
		Id = id;
	}
}
