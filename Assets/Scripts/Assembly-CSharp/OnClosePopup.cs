using System;

public class OnClosePopup : EventArgs
{
	public ContainerDragonBook _container { get; set; }

	public OnClosePopup(ContainerDragonBook container)
	{
		_container = container;
	}
}
