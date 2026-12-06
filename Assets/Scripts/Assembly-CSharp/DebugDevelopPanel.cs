using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugDevelopPanel : IDebugPanel
{
	private const string prefVersionExtra = "pref_versionExtra";

	private List<DebugButtonInfo> _buttons;

	private bool _saveUserStateForItems = true;

	public DebugDevelopPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Enable facebook gift", Color.white, EnableFacebookGift));
		_buttons.Add(new DebugButtonInfo("Show shop in game", Color.white, PushPopupInGameShop));
		_buttons.Add(new DebugButtonInfo("Thorw tuto", Color.white, ThrowRecommendedTuto));
		_buttons.Add(new DebugButtonInfo("Endless Energy", Color.white, EndlessEnergy));
		_buttons.Add(new DebugButtonInfo("Life Particles Player", Color.white, ShowLifeParticlesPlayer));
		_buttons.Add(new DebugButtonInfo("Life Particles Enemies", Color.white, ShowLifeParticlesEnemies));
		_buttons.Add(new DebugButtonInfo("Show LifeBar Always", Color.white, ShowLifeBarAlways));
		_buttons.Add(new DebugButtonInfo("Set Lifes To 0", Color.white, SetLifesToZero));
		_buttons.Add(new DebugButtonInfo("Set Lifes To 1", Color.white, SetLifesToOne));
		_buttons.Add(new DebugButtonInfo("Set Lifes To 4", Color.white, SetLifesToFour));
		_buttons.Add(new DebugButtonInfo("Set Lifes To 5", Color.white, SetLifesToFive));
		_buttons.Add(new DebugButtonInfo("Set Lifes To 10", Color.white, SetLifesToTen));
		_buttons.Add(new DebugButtonInfo("Set Lifes To 15", Color.white, SetLifesToFifteen));
		_buttons.Add(new DebugButtonInfo("Procedural 2D", Color.white, GoToProcedural2D));
		_buttons.Add(new DebugButtonInfo("Procedural 3D", Color.white, GoToProcedural3D));
		_buttons.Add(new DebugButtonInfo("Particles", Color.white, ToggleParticles));
		_buttons.Add(new DebugButtonInfo("Show NODEMAP notif", Color.white, ShowNodeMapNotifications));
		_buttons.Add(new DebugButtonInfo("Hide NODEMAP notif", Color.white, HideNodeMapNotifications));
		_buttons.Add(new DebugButtonInfo("Decrement Build Version", Color.white, DecrementAppVersion));
		_buttons.Add(new DebugButtonInfo("Set Correct Build Version", Color.white, CorrectAppVersion));
		_buttons.Add(new DebugButtonInfo("Increment Build Version", Color.white, IncrementAppVersion));
		_buttons.Add(new DebugButtonInfo(GetcorrectSaveName(), Color.white, DisableUserState));
		_buttons.Add(new DebugButtonInfo("Boss Plant", Color.white, BossPlant));
		_buttons.Add(new DebugButtonInfo("Boss Spiky", Color.white, BossSpiky));
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private void DisableUserState(DebugButtonInfo buttonInfo)
	{
		_saveUserStateForItems = !_saveUserStateForItems;
		int value = (_saveUserStateForItems ? 1 : 0);
		PlayerPrefs.SetInt("SaveUserStateForItems", value);
		buttonInfo.Text = GetcorrectSaveName();
	}

	private string GetcorrectSaveName()
	{
		bool flag = true;
		if (PlayerPrefs.HasKey("SaveUserStateForItems"))
		{
			flag = PlayerPrefs.GetInt("SaveUserStateForItems") == 1;
		}
		_saveUserStateForItems = flag;
		if (flag)
		{
			return "Disable Save State for items";
		}
		return "Enable Save State for items";
	}

	private void EnableFacebookGift(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminEnableFacebookGift();
	}

	private void ThrowRecommendedTuto(DebugButtonInfo buttonInfo)
	{
		ItemData itemById = GameData.Instance.GetItemById(8);
		Object.FindObjectOfType<BoosterInventoryController>().SetRecommendedBooster(itemById);
	}

	private void PushPopupInGameShop(DebugButtonInfo buttonInfo)
	{
		UIController.Instance.Push(POPUP_TYPE.INGAME_SHOP);
	}

	private void SetLifesToZero(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(0);
	}

	private void SetLifesToOne(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(1);
	}

	private void SetLifesToFour(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(4);
	}

	private void SetLifesToFive(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(5);
	}

	private void SetLifesToTen(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(10);
	}

	private void SetLifesToFifteen(DebugButtonInfo buttonInfo)
	{
		UserState.Instance.AdminGiveLives(15);
	}

	private void GoToProcedural2D(DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("scene2DProcedural");
	}

	private void GoToProcedural3D(DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("scene3DProceduralLevel");
	}

	private void ShowNodeMapNotifications(DebugButtonInfo buttonInfo)
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = true;
		}
	}

	private void HideNodeMapNotifications(DebugButtonInfo buttonInfo)
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = false;
		}
	}

	private void ToggleParticles(DebugButtonInfo buttonInfo)
	{
		bool flag = ((buttonInfo.Color == Color.red) ? true : false);
		buttonInfo.Color = ((!flag) ? Color.red : Color.green);
		ParticleSystem[] array = Object.FindObjectsOfType(typeof(ParticleSystem)) as ParticleSystem[];
		ParticleSystem[] array2 = array;
		foreach (ParticleSystem particleSystem in array2)
		{
			particleSystem.enableEmission = flag;
		}
	}

	private void CorrectAppVersion(DebugButtonInfo buttonInfo)
	{
		PlayerPrefs.SetInt("pref_versionExtra", 0);
	}

	private void DecrementAppVersion(DebugButtonInfo buttonInfo)
	{
		int num = PlayerPrefs.GetInt("pref_versionExtra");
		PlayerPrefs.SetInt("pref_versionExtra", num - 1);
	}

	private void IncrementAppVersion(DebugButtonInfo buttonInfo)
	{
		int num = PlayerPrefs.GetInt("pref_versionExtra");
		PlayerPrefs.SetInt("pref_versionExtra", num + 1);
	}

	private void ShowLifeParticlesPlayer(DebugButtonInfo buttonInfo)
	{
		GUILifeDragon.LifeParticlesPlayer = !GUILifeDragon.LifeParticlesPlayer;
	}

	private void ShowLifeParticlesEnemies(DebugButtonInfo buttonInfo)
	{
		GUILifeEnemy.LifeParticlesEnemies = !GUILifeEnemy.LifeParticlesEnemies;
	}

	private void ShowLifeBarAlways(DebugButtonInfo buttonInfo)
	{
		IEnemy.ShowLifeBar = !IEnemy.ShowLifeBar;
	}

	private void BossPlant(DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("level_boss_plant");
	}

	private void BossSpiky(DebugButtonInfo buttonInfo)
	{
		SceneManager.LoadScene("level_boss_spiky");
	}

	private void EndlessEnergy(DebugButtonInfo buttonInfo)
	{
		DragonMovementController.AdminEndlessEnergy = true;
	}
}
