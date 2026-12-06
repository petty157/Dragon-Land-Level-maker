using System;
using System.Collections;
using UnityEngine;

public class PopupUpgradeYourDragon : ViewController
{
	public GameObject Hearts;

	public UILabel labelPlay;

	public UILabel labelDragonHealth;

	public UILabel labelRecommendeHealth;

	public UILabel labelDescription;

	public UILabel labelDragonStat;

	public UILabel recommendRequiredLabel;

	public UISprite statSprite;

	public GameObject playButton;

	public GameObject upgradeButton;

	public GameObject upgradeCenteredButton;

	public UILabel levelDragon;

	private int _currentLevel;

	public static PopupUpgradeYourDragon Create()
	{
		GameObject original = Resources.Load("Popups/PopupUpgradeYourDragon") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopupUpgradeYourDragon component = gameObject.GetComponent<PopupUpgradeYourDragon>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		NodeMapController nodeMapController = SharedDataDragon.Instance.nodeMapController;
		_currentLevel = nodeMapController.GetClickedLevel();
		LevelData levelById = GameData.Instance.GetLevelById(_currentLevel);
		recommendRequiredLabel.SetKey((!levelById.DragonRequirements.IsStatRequirementMandatory()) ? "Recommended" : "tid_popupplay_required");
		if (levelById.DragonRequirements.IsStatRequirementMandatory())
		{
			recommendRequiredLabel.color = Color.red;
			recommendRequiredLabel.effectColor = Color.white;
			recommendRequiredLabel.applyGradient = false;
		}
		labelDescription.SetKey(PrototypeHelper.GetPopupDescriptionGivenRequirement(levelById.DragonRequirements));
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		labelDragonHealth.SetKey("tid_popup_upgrade_your_dragon_stat", false, PrototypeHelper.FormatValueWithPoints((int)PrototypeHelper.GetCurrentValueRequirement(dragonOwnedById, levelById.DragonRequirements)));
		labelRecommendeHealth.SetKey("tid_popup_upgrade_your_dragon_stat", false, levelById.DragonRequirements.Value.ToString());
		labelDragonStat.SetKey(PrototypeHelper.GetYourLabelGivenRequirement(levelById.DragonRequirements));
		statSprite.gameObject.SetActive(true);
		levelDragon.gameObject.SetActive(false);
		statSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(levelById.DragonRequirements, dragonOwnedById);
		statSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
		statSprite.width = statSprite.atlas.GetSprite(statSprite.spriteName).width * statSprite.height / statSprite.atlas.GetSprite(statSprite.spriteName).height;
		playButton.SetActive(!levelById.DragonRequirements.IsStatRequirementMandatory());
		upgradeButton.SetActive(!levelById.DragonRequirements.IsStatRequirementMandatory());
		upgradeCenteredButton.SetActive(levelById.DragonRequirements.IsStatRequirementMandatory());
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpUpgradeYourDragon);
	}

	public void ClickButtonPlay()
	{
		SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = false;
		if (UserState.Instance.OnPlayLevel(_currentLevel) && (!UserState.Instance.HasNoLives || GameData.Instance.IsInfiniteLivesEnabled()))
		{
			LoadLevel();
		}
	}

	private void LoadLevel()
	{
		updateColliders(false);
		string levelName = GameData.Instance.GetLevelById(_currentLevel).SceneName;
		if (GameData.Instance.HeartSpentOnFail)
		{
			TransitionScreenController.GoToScene(levelName);
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.StartLoseHeartAnimation(labelPlay.transform, delegate
			{
				TransitionScreenController.GoToScene(levelName);
			});
		}
		UserState.Instance.LoadingLevel(_currentLevel);
		SharedDataDragon.Instance.ShowItemsInSpecificLevel = false;
		ServiceLocator.Instance.SocialPictureReference.ClearTextures();
	}

	public void OpenUpgradeDragon()
	{
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		SharedDataDragon.Instance.OpenPopupPlayOnBack = true;
		SharedDataDragon.Instance.dragonToUpgrade = UserState.Instance.CurrentDragonID;
		NodemapScenesController.Instance.OpenUpgradeDragon();
		EventTrackerHelper.PopupAction("upgrade");
	}

	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
	}

	public override void ReloadData()
	{
	}

	public void OnEnable()
	{
	}

	public override void OnClose()
	{
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		EventTrackerHelper.PopupAction("close");
		base.OnClose();
	}
}
