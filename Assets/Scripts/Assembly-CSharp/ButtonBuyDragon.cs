using System.Collections;
using UnityEngine;

public class ButtonBuyDragon : MonoBehaviour
{
	public UIButton button;

	public UISprite CoinSprite;

	public UILabel PrizeLabel;

	[HideInInspector]
	public int IdDragon;

	[HideInInspector]
	public ContainerDragonBook CDB;

	private CostDragon _costD;

	private void Start()
	{
		_costD = GameData.Instance.GetDragonById(IdDragon).Cost;
		if (_costD.CostType == CostDragon.UseToBuy.COINS)
		{
			CheckPrize(_costD);
		}
		else
		{
			CheckPrize(_costD);
		}
	}

	private void CheckPrize(CostDragon costD)
	{
		PrizeLabel.SetText(costD.Quantity + string.Empty);
		if (costD.CostType == CostDragon.UseToBuy.GEMS)
		{
			CoinSprite.spriteName = "gem";
		}
	}

	public void Buy()
	{
		if ((_costD.CostType != CostDragon.UseToBuy.COINS || UserState.Instance.Coins >= _costD.Quantity) && (_costD.CostType != CostDragon.UseToBuy.GEMS || UserState.Instance.Gems >= _costD.Quantity))
		{
			BoxCollider component = base.gameObject.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.enabled = false;
			}
			bool flag = UserState.Instance.BuyDragon(IdDragon);
			SharedDataDragon.Instance.nodeMapController.CheckUnlockedDragon();
			if (flag)
			{
				StartCoroutine(buyButtonEffect());
			}
		}
	}

	private IEnumerator buyButtonEffect()
	{
		yield return new WaitForSeconds(0.2f);
		CDB.ReloadButton();
	}
}
