using System.Collections.Generic;
using UnityEngine;

public class DebugEnemyPanel : IDebugPanel
{
	private enum TypeEnemy
	{
		WALKER_TIER1 = 0,
		WALKER_TIER2 = 1,
		SHOOTER_TIER1 = 2,
		SHOOTER_TIER2 = 3,
		WALKER_CHAIN = 4,
		FLYER_TIER1 = 5,
		FLYER_BOMB = 6,
		KAMIKAZE = 7,
		WALKER_SPIKES = 8
	}

	private const string WalkerTier1 = "Enemy_Walker_Tier1";

	private const string WalkerTier2 = "Enemy_Walker_Tier2";

	private const string ShooterTier1 = "Enemy_Shooter_Tier1";

	private const string ShooterTier2 = "Enemy_Shooter_Tier2";

	private const string WalkerChain = "Enemy_Chained_Tier1";

	private const string FlyerTier1 = "Enemy_Fly_Bomb_Tier1_Path";

	private const string FlyerBomb = "Enemy_Fly_Bomb_Tier1";

	private const string Kamikaze = "Enemy_Walker_Bomb_Tier1";

	private const string WalkerSpikes = "Enemy_Spiky_Tier1";

	private List<DebugButtonInfo> _buttons;

	public DebugEnemyPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Spawn Walker Tier1", Color.white, SpawnEnemyEarth));
		_buttons.Add(new DebugButtonInfo("Spawn Walker Tier2", Color.white, SpawnEnemyEarth, 1));
		_buttons.Add(new DebugButtonInfo("Spawn Shooter Tier1", Color.white, SpawnEnemyEarth, 2));
		_buttons.Add(new DebugButtonInfo("Spawn Shooter Tier2", Color.white, SpawnEnemyEarth, 3));
		_buttons.Add(new DebugButtonInfo("Spawn Chain", Color.white, SpawnEnemyEarth, 4));
		_buttons.Add(new DebugButtonInfo("Spawn Fly", Color.white, SpawnEnemyFly, 5));
		_buttons.Add(new DebugButtonInfo("Spawn Fly Bomb", Color.white, SpawnEnemyFly, 6));
		_buttons.Add(new DebugButtonInfo("Spawn Kamikaze", Color.white, SpawnEnemyEarth, 7));
		_buttons.Add(new DebugButtonInfo("Spawn Walker Spikes", Color.white, SpawnEnemyEarth, 8));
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

	private string GetNameByEnemy(TypeEnemy enemy)
	{
		switch (enemy)
		{
		case TypeEnemy.WALKER_TIER2:
			return "Enemy_Walker_Tier1";
		case TypeEnemy.WALKER_TIER1:
			return "Enemy_Walker_Tier2";
		case TypeEnemy.SHOOTER_TIER1:
			return "Enemy_Shooter_Tier1";
		case TypeEnemy.SHOOTER_TIER2:
			return "Enemy_Shooter_Tier2";
		case TypeEnemy.WALKER_CHAIN:
			return "Enemy_Chained_Tier1";
		case TypeEnemy.FLYER_TIER1:
			return "Enemy_Fly_Bomb_Tier1_Path";
		case TypeEnemy.FLYER_BOMB:
			return "Enemy_Fly_Bomb_Tier1";
		case TypeEnemy.KAMIKAZE:
			return "Enemy_Walker_Bomb_Tier1";
		case TypeEnemy.WALKER_SPIKES:
			return "Enemy_Spiky_Tier1";
		default:
			return string.Empty;
		}
	}

	private void SpawnEnemy(string name, float height)
	{
		Quaternion rotation = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.rotation;
		rotation.SetLookRotation(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, Vector3.up);
		Object.Instantiate(Resources.Load(name), IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.forward * 10f + Vector3.up * height, rotation);
	}

	private void SpawnEnemyFly(DebugButtonInfo buttonInfo)
	{
		if ((bool)IGameController.IGCInstance)
		{
			SpawnEnemy(GetNameByEnemy((TypeEnemy)buttonInfo.IntParam), 3f);
		}
	}

	private void SpawnEnemyEarth(DebugButtonInfo buttonInfo)
	{
		SpawnEnemy(GetNameByEnemy((TypeEnemy)buttonInfo.IntParam), 0f);
	}
}
