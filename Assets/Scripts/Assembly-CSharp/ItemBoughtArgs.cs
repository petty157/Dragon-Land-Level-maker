using System;
using UnityEngine;

public class ItemBoughtArgs : EventArgs
{
	public SHOP_KIND PurchaseKind { get; private set; }

	public int ItemId { get; private set; }

	public string IAPIdentifier { get; private set; }

	public GameObject Item { get; private set; }

	public ItemBoughtArgs(SHOP_KIND purchageKind, int itemId, string iapIdentifier, GameObject item)
	{
		PurchaseKind = purchageKind;
		ItemId = itemId;
		IAPIdentifier = iapIdentifier;
		Item = item;
	}
}
