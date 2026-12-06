using DarkTonic.MasterAudio;
using UnityEngine;

public class PopupBoostStats : ViewController
{
	public UISprite Separator;

	public UIWidget SizeBarHelper;

	public UILabel PercentLabel;

	public UILabel CostLabel;

	public UIPanel GreenPanel;

	public UIPanel YellowPanel;

	public GameObject BoostButton;

	public GameObject BlockedButton;

	public UILabel baseStatHealth;

	public UILabel boostedStatHealth;

	public UILabel maxBoostedStatHealth;

	public UILabel baseStatDamage;

	public UILabel boostedStatDamage;

	public UILabel maxBoostedStatDamage;

	public GameObject HealthContainer;

	public GameObject BoostedHealthContainer;

	public GameObject DamageContainer;

	public GameObject BoostedDamageContainer;

	public GameObject desc;

	public GameObject maxDesc;

	private int amountToSeparate = 10;

	private int dragonId;

	private DragonUserState dus;

	private int separation;

	public static PopupBoostStats Create()
	{
		GameObject original = Resources.Load("Popups/PopupBoostStats") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupBoostStats component = gameObject.GetComponent<PopupBoostStats>();
		component.Init();
		return component;
	}

	private void Start()
	{
	}

	public override void Init()
	{
		base.Init();
		amountToSeparate = GameData.Instance.DragonBoostCost.BoostList.Count;
		int num = amountToSeparate - 1;
		separation = SizeBarHelper.width / amountToSeparate;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = Object.Instantiate(Separator.gameObject);
			gameObject.transform.parent = Separator.transform.parent;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = SizeBarHelper.transform.localPosition + new Vector3(separation * (i + 1), 0f, 0f);
			gameObject.name = "Sep " + i;
		}
		Separator.gameObject.SetActive(false);
		dragonId = SharedDataDragon.Instance.dragonToUpgrade;
		dus = UserState.Instance.GetDragonOwnedById(dragonId);
		float num2 = 10f;
		PercentLabel.SetText(num2 + " %");
		SetBoostLevel();
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpBoostStats);
		if (BlockedButton.activeSelf)
		{
			ProxyPadController.Instance.PadNavigation.ForceFocusButton("ContainerClose");
		}
	}

	public void OnBuyPressed()
	{
		if (dus.BoostLevel >= GameData.Instance.DragonBoostCost.BoostList.Count)
		{
			return;
		}
		if (UserState.Instance.BuyDragonUpgrade(dragonId))
		{
			SetBoostLevel();
			NodemapScenesController.Instance.DragonUpgradeScreenUI.UpdateStats();
			MasterAudio.PlaySoundAndForget("UIUnlockBoss");
			return;
		}
		int value = GameData.Instance.DragonBoostCost.GetBoostInfo(dus.BoostLevel).Cost.Value;
		if (GameData.Instance.DragonBoostCost.GetBoostInfo(dus.BoostLevel).Cost.TypeResource == GameResourcesManager.ResourceType.GEMS && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.BOOST_STATS))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
			PopupFlashOffer.Instance.GemsMissing = value - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.BOOST_STATS;
		}
		else if (GameData.Instance.DragonBoostCost.GetBoostInfo(dus.BoostLevel).Cost.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.BOOST_STATS, value);
		}
		else if (GameData.Instance.DragonBoostCost.GetBoostInfo(dus.BoostLevel).Cost.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.BOOST_STATS, value);
		}
	}

	private void SetBoostLevel()
	{
		int num = dus.BoostLevel * separation;
		if (dus.BoostLevel >= amountToSeparate)
		{
			num = GreenPanel.gameObject.transform.parent.GetComponent<UIWidget>().width;
		}
		int absolute = ((dus.BoostLevel < amountToSeparate) ? (num + separation) : (num - 2));
		int num2 = ((dus.BoostLevel < GameData.Instance.DragonBoostCost.BoostList.Count) ? (dus.BoostLevel + 1) : dus.BoostLevel);
		if (num2 >= amountToSeparate)
		{
			absolute = YellowPanel.gameObject.transform.parent.GetComponent<UIWidget>().width;
		}
		GreenPanel.rightAnchor.absolute = num;
		YellowPanel.rightAnchor.absolute = absolute;
		BoosterCostInfo boostInfo = GameData.Instance.DragonBoostCost.GetBoostInfo(dus.BoostLevel);
		if (boostInfo != null)
		{
			int value = boostInfo.Cost.Value;
			CostLabel.SetText(value + string.Empty);
		}
		BoostButton.SetActive(dus.BoostLevel < amountToSeparate);
		BlockedButton.SetActive(dus.BoostLevel >= amountToSeparate);
		baseStatHealth.SetText((int)dus.MaxHealth() + string.Empty);
		boostedStatHealth.SetText((int)dus.GetStat(STATS_DRAGON.HEALTH, num2) + string.Empty);
		maxBoostedStatHealth.SetText((int)dus.MaxHealth() + string.Empty);
		baseStatDamage.SetText((int)dus.AttackDamage() + string.Empty);
		boostedStatDamage.SetText((int)dus.GetStat(STATS_DRAGON.ATTACK_DMG, num2) + string.Empty);
		maxBoostedStatDamage.SetText((int)dus.AttackDamage() + string.Empty);
		desc.gameObject.SetActive(dus.BoostLevel < amountToSeparate);
		maxDesc.gameObject.SetActive(dus.BoostLevel >= amountToSeparate);
		HealthContainer.SetActive(dus.BoostLevel < amountToSeparate);
		BoostedHealthContainer.SetActive(dus.BoostLevel >= amountToSeparate);
		DamageContainer.SetActive(dus.BoostLevel < amountToSeparate);
		BoostedDamageContainer.SetActive(dus.BoostLevel >= amountToSeparate);
		if (BlockedButton.activeSelf)
		{
			ProxyPadController.Instance.PadNavigation.ForceFocusButton("ContainerClose");
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
		if (dus.BoostLevel < GameData.Instance.DragonBoostCost.BoostList.Count)
		{
			int value = GameData.Instance.DragonBoostCost.GetBoostInfo(dus.BoostLevel).Cost.Value;
			if (UserState.Instance.Gems < value && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.BOOST_STATS_CLOSE))
			{
				UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
				PopupFlashOffer.Instance.GemsMissing = value - UserState.Instance.Gems;
				PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.BOOST_STATS_CLOSE;
			}
		}
	}
}
