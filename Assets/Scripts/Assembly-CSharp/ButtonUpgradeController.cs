using UnityEngine;

public class ButtonUpgradeController : MonoBehaviour
{
	public UISprite coins;

	public UISprite separator;

	public UILabel exp;

	public UILabel coinsLabel;

	public UILabel UpgradeLabel;

	public UILabel SpeedUpLabel;

	public UILabel SpeedGemsUpLabel;

	public UISprite background;

	public void ReloadButton(int idDragon)
	{
		if (UserState.Instance.IsDragonEvolving(idDragon) && GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			background.spriteName = "bt-blue_70";
			coins.spriteName = GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS);
			coins.gameObject.SetActive(true);
			separator.gameObject.SetActive(true);
			exp.gameObject.SetActive(false);
			SpeedUpLabel.gameObject.SetActive(true);
			coinsLabel.gameObject.SetActive(false);
			SpeedGemsUpLabel.gameObject.SetActive(true);
			UpgradeLabel.gameObject.SetActive(false);
		}
		else if (GameData.Instance.MaxTierDragonEvolution(idDragon) && GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			background.spriteName = "bt-blue_70";
			coins.gameObject.SetActive(false);
			separator.gameObject.SetActive(false);
			exp.gameObject.SetActive(false);
			SpeedUpLabel.gameObject.SetActive(false);
			coinsLabel.gameObject.SetActive(false);
			SpeedGemsUpLabel.gameObject.SetActive(false);
			UpgradeLabel.gameObject.SetActive(true);
		}
		else if (GameData.Instance.MaxTierDragonEvolution(idDragon))
		{
			if (!TutorialManager.Instance.IsTutorialActive())
			{
				TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.EVOLVE);
			}
			background.spriteName = "bt-blue_70";
			coins.spriteName = GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS);
			coins.gameObject.SetActive(true);
			separator.gameObject.SetActive(true);
			exp.gameObject.SetActive(false);
			SpeedUpLabel.gameObject.SetActive(true);
			coinsLabel.gameObject.SetActive(false);
			SpeedGemsUpLabel.gameObject.SetActive(true);
			UpgradeLabel.gameObject.SetActive(false);
			ReloadGemsInfo(idDragon);
		}
		else
		{
			background.spriteName = "bt-orange_70";
			coins.spriteName = GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GOLD);
			coins.gameObject.SetActive(true);
			separator.gameObject.SetActive(true);
			SpeedUpLabel.gameObject.SetActive(false);
			exp.gameObject.SetActive(true);
			coinsLabel.gameObject.SetActive(true);
			SpeedGemsUpLabel.gameObject.SetActive(false);
			UpgradeLabel.gameObject.SetActive(false);
		}
	}

	public void ReloadGemsInfo(int idDragon)
	{
		if (GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			SpeedGemsUpLabel.SetText(GameData.Instance.GetGemsCostForSpeedUp(idDragon).ToString());
		}
		else
		{
			SpeedGemsUpLabel.SetText(GameData.Instance.GetCostByDragon(idDragon).ToString());
		}
	}
}
