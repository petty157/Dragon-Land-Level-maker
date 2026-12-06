using System;

public class OnChangeDragon : EventArgs
{
	public ContainerDragonBook _container { get; set; }

	public OnChangeDragon(ContainerDragonBook container)
	{
		_container = container;
	}
}
