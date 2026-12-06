using DarkTonic.MasterAudio;
using UnityEngine;

public class UpgradeStatController : MonoBehaviour
{
	public enum StateLabel
	{
		OUT = 0,
		IN = 1,
		WAITING = 2,
		FINISHED = 3
	}

	public STATS_DRAGON statType;

	public UILabel baseStatLabel;

	public CountController numCountController;

	public UILabel upgradeStatLabel;

	public UIButton upgradeButton;

	public UISprite crossButton;

	public UILabel costUpgrade;

	public UILabel amountUpgrade;

	public UILabel maxUpgrade;

	public GameObject scaleLabel;

	private int dragonID;

	private int baseStat;

	private EventDelegate _ed;

	private TweenAlpha _twa;

	public float timeAlpha = 0.3f;

	public float heightPosition = 35f;

	public float timePosition = 0.4f;

	private StateLabel statLabelState;

	public float waitTime = 4.5f;

	private float passedTime;

	public void SetInfo(int aDragonId)
	{
		dragonID = aDragonId;
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonID);
		baseStat = (int)dragonOwnedById.GetMaxStat(statType);
		baseStatLabel.SetText(PrototypeHelper.FormatValueWithPoints(baseStat));
		if (_ed == null)
		{
			_ed = new EventDelegate(delegate
			{
				VanishUpgradeLabel();
			});
		}
		SetButtonAndAmountInfo();
	}

	public void SetButtonAndAmountInfo()
	{
		int num = 1;
		int num2 = 1;
		upgradeButton.isEnabled = UserState.Instance.CanStatBeImproved(dragonID, statType);
		amountUpgrade.SetText(num.ToString());
		maxUpgrade.SetText(num2.ToString());
	}

	public void Upgrade()
	{
		if (!UserState.Instance.BuyDragonUpgrade(dragonID))
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonID);
			if (dragonOwnedById != null)
			{
				int boostLevel = dragonOwnedById.BoostLevel;
				ResourceData resourceCostForStat = UserState.Instance.GetResourceCostForStat(boostLevel);
				NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.BOOST_STATS, resourceCostForStat.Value);
			}
		}
		else
		{
			TutorialManager.Instance.ThrowEvent();
			MasterAudio.PlaySoundAndForget("EFBuyCoins");
			NodemapScenesController.Instance.DragonUpgradeScreenUI.SetButtonAndUpgradeInfoToStats();
		}
	}

	private void SetState(StateLabel state)
	{
		StateLabel stateLabel = statLabelState;
		statLabelState = state;
		switch (statLabelState)
		{
		case StateLabel.IN:
			if (upgradeStatLabel.alpha == 0f || stateLabel == StateLabel.FINISHED)
			{
				FadeInLabel();
			}
			scaleLabel.GetComponent<TweenScale>().ResetToBeginning();
			scaleLabel.GetComponent<TweenScale>().PlayForward();
			SetButtonAndAmountInfo();
			passedTime = 0f;
			SetState(StateLabel.WAITING);
			break;
		case StateLabel.WAITING:
			break;
		case StateLabel.OUT:
			baseStatLabel.GetComponent<TweenScale>().PlayForward();
			numCountController.Init(baseStat, (int)UserState.Instance.GetDragonOwnedById(dragonID).GetMaxStat(statType), delegate
			{
				SetState(StateLabel.FINISHED);
			});
			break;
		case StateLabel.FINISHED:
			baseStatLabel.GetComponent<TweenScale>().ResetToBeginning();
			SetInfo(dragonID);
			FadeOutLabel();
			break;
		}
	}

	public void SetUpgradeLabel(float upgradeBought)
	{
		upgradeStatLabel.SetText("+" + PrototypeHelper.FormatValueWithPoints((int)(upgradeBought - (float)baseStat)));
		SetState(StateLabel.IN);
	}

	public void Reset()
	{
		SetState(StateLabel.FINISHED);
	}

	private void FadeInLabel()
	{
		upgradeStatLabel.alpha = 0f;
		_twa = TweenAlpha.Begin(upgradeStatLabel.gameObject, 0.3f, 1f);
		_twa.from = 0f;
	}

	private void FadeOutLabel()
	{
		if (_twa != null)
		{
			_twa.PlayReverse();
		}
	}

	private void Update()
	{
		if (statLabelState == StateLabel.WAITING)
		{
			passedTime += Time.deltaTime;
			if (passedTime >= waitTime)
			{
				SetState(StateLabel.OUT);
			}
		}
	}

	private void VanishUpgradeLabel()
	{
		_twa.PlayReverse();
	}

	private float GetUpgradestat(STATS_DRAGON stat)
	{
		switch (stat)
		{
		case STATS_DRAGON.HEALTH:
			return GameData.Instance.GetDragonById(dragonID).UpgradeStats.Health;
		case STATS_DRAGON.ATTACK_DMG:
			return GameData.Instance.GetDragonById(dragonID).UpgradeStats.AttackDMG;
		default:
			return 0f;
		}
	}
}
