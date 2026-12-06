using System;

public class ItemUsedArgs : EventArgs
{
	public ItemData Item { get; private set; }

	public ItemUsedArgs(ItemData item)
	{
		Item = item;
	}
}
