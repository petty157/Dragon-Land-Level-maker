using UnityEngine;

public class ToolTipUpgradeDragon : MonoBehaviour
{
	public GameObject tooltip;

	public UIWidget containerBonus;

	public UIWidget containerAttack;

	public UIWidget containerBooster;

	public UIWidget containerSpeed;

	public UIWidget containerAttackSpecial;

	private int _dragonId;

	private UISprite _tooltipSprite;

	private UILabel _text;

	private UILabel _textMaxStat;

	private DragonUserState _dragonUserState;

	private void Start()
	{
		_dragonId = SharedDataDragon.Instance.dragonToUpgrade;
		_dragonUserState = UserState.Instance.GetDragonOwnedById(_dragonId);
		tooltip.SetActive(false);
		_text = tooltip.transform.GetChild(0).Find("TextTooltip").GetComponent<UILabel>();
		_textMaxStat = tooltip.transform.GetChild(0).Find("TextTooltipStat").GetComponent<UILabel>();
		_tooltipSprite = tooltip.transform.GetChild(0).Find("Tooltip1").GetComponent<UISprite>();
	}

	private void RestoreLocalPosition(Transform parent)
	{
		tooltip.transform.parent = parent;
		tooltip.transform.localPosition = Vector3.zero - Vector3.forward * 200f;
		tooltip.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel6"));
	}

	public void OnClickBonus()
	{
		_tooltipSprite.height = 120;
		_text.SetKey("TooltipGoldBonus");
		string text = "+" + string.Format("{0:##0.0}", _dragonUserState.GetMaxStatGoldPercentToShow()) + "%";
		_textMaxStat.SetKey("tid_dragonUpgrade_statGoldMax", false, text);
		tooltip.SetActive(true);
		RestoreLocalPosition(containerBonus.transform);
	}

	public void OnClickAttack()
	{
		_tooltipSprite.height = 120;
		_text.SetKey("TooltipAttackBonus");
		string text = string.Format("{0:##0}", Mathf.FloorToInt(_dragonUserState.GetMaxStatAttackNumberValueToShow()));
		_textMaxStat.SetKey("tid_dragonUpgrade_statAttackMax", false, text);
		tooltip.SetActive(true);
		RestoreLocalPosition(containerAttack.transform);
	}

	public void OnClickBooster()
	{
		_tooltipSprite.height = 120;
		_text.SetKey("TooltipBoosterBonus");
		string text = "+" + string.Format("{0:##0.00}", _dragonUserState.GetMaxStatBoosterDurationPercentToShow()) + "%";
		_textMaxStat.SetKey("tid_dragonUpgrade_statBoosterMax", false, text);
		tooltip.SetActive(true);
		RestoreLocalPosition(containerBooster.transform);
	}

	public void OnClickSpeed()
	{
		_tooltipSprite.height = 120;
		_text.SetKey("TooltipSpeedBonus");
		string text = "+" + string.Format("{0:##0.00}", _dragonUserState.GetMaxStatSpeedPercentToShow()) + "%";
		_textMaxStat.SetKey("tid_dragonUpgrade_statSpeedMax", false, text);
		tooltip.SetActive(true);
		RestoreLocalPosition(containerSpeed.transform);
	}

	public void OnClickSpecialAttack()
	{
		DragonData dragonById = GameData.Instance.GetDragonById(_dragonId);
		_tooltipSprite.height = 86;
		_text.SetKey(dragonById.SpecialAttackDescription);
		_textMaxStat.SetText(string.Empty);
		tooltip.SetActive(true);
		RestoreLocalPosition(containerAttackSpecial.transform);
	}

	public void OnReleaseTooltip()
	{
		tooltip.SetActive(false);
	}
}
