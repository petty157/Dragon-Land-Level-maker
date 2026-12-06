using System;

public class OnTooltip : EventArgs
{
	public ContainerDragonBook _container { get; set; }

	public OnTooltip(ContainerDragonBook container)
	{
		_container = container;
	}
}
