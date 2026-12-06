using System;

public class OnChangeSkin : EventArgs
{
	public ContainerSelectSkin _container { get; set; }

	public OnChangeSkin(ContainerSelectSkin container)
	{
		_container = container;
	}
}
