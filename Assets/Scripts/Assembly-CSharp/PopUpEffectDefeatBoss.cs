using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PopUpEffectDefeatBoss : ViewController
{
	public UILabel levelTitleLabel;

	public UILabel labelInfoBasic;

	public UILabel labelInfoLeft;

	public UIWidget BossInstantiatePoint;

	public UIWidget ContainerFound;

	public UILabel ContainerFoundCrystalsLabel;

	public UIWidget ContainerNotFound;

	public UILabel ContainerNotFoundCrystalsLabel;

	public GameObject ButtonDefeat;

	public GameObject CenterContainer;

	public UIFlare Flare;

	private int _currentLevel;

	private int _crystalsCollected;

	private int _crystalsNeeded;

	private int _crystalsRest;

	private LevelData _levelData;

	private bool _closeByDefeating;

	private float _timeToClose = 1f;

	private float _actualTime;

	public static PopUpEffectDefeatBoss Create()
	{
		GameObject original = Resources.Load("Popups/PopupDefeatBoss") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectDefeatBoss component = gameObject.GetComponent<PopUpEffectDefeatBoss>();
		component.Init();
		return component;
	}

	public void Initialize(int levelID)
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpDefeatBoss);
		_currentLevel = levelID;
		_levelData = GameData.Instance.GetLevelById(_currentLevel);
		SetupCrystalNumber();
		SetupFoundOrNotFoundCrystals();
		SetupTitle();
		SetupFoundOrNotFoundContainers();
		InstantiateBoss();
	}

	private void SetupCrystalNumber()
	{
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode();
		_crystalsCollected = allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(GAMEMODE.EPISODE, _levelData.CampaignId);
		if (campaign != null)
		{
			_crystalsNeeded = campaign.DefeatBossCrystals;
		}
		_crystalsRest = _crystalsNeeded - _crystalsCollected;
	}

	private void SetupFoundOrNotFoundCrystals()
	{
		ContainerFound.gameObject.SetActive(CanDefeatBoss());
		ContainerNotFound.gameObject.SetActive(!CanDefeatBoss());
	}

	private void SetupTitle()
	{
		if (_currentLevel >= 0)
		{
			if (_levelData != null)
			{
				levelTitleLabel.SetKey("tid_nodeinfo_level__title", false, _levelData.lvlworld.ToString(), _levelData.NodeId.ToString(), _levelData.Name);
			}
			labelInfoBasic.SetKey("tid_defeat_boss_popup_info_basic", false, _crystalsNeeded.ToString(), _levelData.lvlworld.ToString());
		}
	}

	private bool CanDefeatBoss()
	{
		return _crystalsRest <= 0;
	}

	private void SetupFoundOrNotFoundContainers()
	{
		if (CanDefeatBoss())
		{
			ContainerFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, _crystalsNeeded.ToString(), _crystalsNeeded.ToString());
		}
		else
		{
			labelInfoLeft.SetKey("tid_defeat_boss_popup_info_crystals_rest", false, _crystalsRest.ToString());
			ContainerNotFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, _crystalsCollected.ToString(), _crystalsNeeded.ToString());
		}
	}

	private void InstantiateBoss()
	{
		if (_levelData != null && _levelData.Elements3D.Count != 0 && BossInstantiatePoint != null)
		{
			string text = _levelData.Elements3D[0];
			if (!string.IsNullOrEmpty(text))
			{
				Instantiate3DBoss(BossInstantiatePoint.transform, text);
			}
		}
	}

	private GameObject Instantiate3DBoss(Transform parentTransform, string prefabName)
	{
		prefabName = ResourcesFolderPathHelper.GetFullPath(prefabName, ResourcesFolderPathHelper.ENEMY);
		GameObject gameObject = Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		if (gameObject != null)
		{
			gameObject.transform.parent = parentTransform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(150f, 150f, 150f);
			gameObject.transform.ChangeLayerAndChildrens(parentTransform.gameObject.layer);
		}
		return gameObject;
	}

	public void PlayLevel()
	{
		_closeByDefeating = true;
		if (UIController.Instance != null)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		SpwanEffectsUnlockDefeatButton();
	}

	private void Update()
	{
		if (_closeByDefeating)
		{
			_actualTime += Time.deltaTime;
			if (_actualTime >= _timeToClose)
			{
				FinishEffectsAndClose();
			}
		}
	}

	private void FinishEffectsAndClose()
	{
		UserState.Instance.UnlockDefeatBosscurrentCampaign();
		SharedDataDragon.Instance.nodeMapController.RefreshBossTip();
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		SharedDataDragon.Instance.nodeMapPopUpController.OpenPlay(_currentLevel);
	}

	private void SpwanEffectsUnlockDefeatButton()
	{
		MasterAudio.PlaySoundAndForget("UIUnlockBoss");
		Flare.Show(0.16f);
		CenterContainer.SetRecursiveActive(true);
		GameObject gameObject = Object.Instantiate(Resources.Load("GUI/Particle Item_take_GUI")) as GameObject;
		gameObject.transform.parent = CenterContainer.transform;
		gameObject.transform.ChangeLayerAndChildrens(CenterContainer.layer);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
	}

	public override void Close()
	{
		if (!_closeByDefeating)
		{
			NodeMapHelper.OverrideCurrentLevel = -1;
		}
		EventTrackerHelper.UnlockBoss(_closeByDefeating, _crystalsCollected, _crystalsNeeded, _levelData.Name, _levelData.Id, _levelData.lvlworld, _levelData.NodeId, GameData.Instance.GameModeString, _levelData.CampaignId);
		base.Close();
	}
}
