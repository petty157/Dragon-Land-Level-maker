using DarkTonic.MasterAudio;
using UnityEngine;

public class GameModeRace : IGameMode
{
	private bool _isPlayerFirst = true;

	private GameObject checkPoints;

	public int checkPointPlayer;

	public int checkPointBot;

	public int botDragonId;

	public int botDragonSkinId;

	public float DistanceBetweenDragons { get; set; }

	public override void PrepareLevel()
	{
		base.PrepareLevel();
		base.CanContinue = false;
		SpawnBot();
		SpawnEndLevelItem();
	}

	public override void UpdateGUI()
	{
		Vector3 vector = checkPoints.transform.GetChild(checkPointPlayer).InverseTransformPoint(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
		Vector3 vector2 = checkPoints.transform.GetChild(checkPointPlayer).InverseTransformPoint(GameController.instance.PlayerControllerProxyBotRef.GetDragon().transform.position);
		if (_isPlayerFirst != (checkPointPlayer > checkPointBot || (checkPointPlayer == checkPointBot && vector.z >= vector2.z)))
		{
			_isPlayerFirst = !_isPlayerFirst;
			GUI.SetRacePosition(_isPlayerFirst);
		}
		float num = ((!_isPlayerFirst) ? (-1f) : 1f);
		DistanceBetweenDragons = Mathf.Floor(Vector3.Distance(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, GameController.instance.PlayerControllerProxyBotRef.GetDragon().transform.position)) * num;
		GUI.SetRaceMetersDistance(DistanceBetweenDragons);
		GUI.SetCoins(GameController.instance.GetCoins());
	}

	public override void GameStarts()
	{
		base.GameStarts();
		checkPoints = GameObject.FindGameObjectWithTag("CheckPoints");
		if (checkPoints == null)
		{
			checkPoints = GameObject.FindGameObjectWithTag("TriggersCamera");
		}
		if (checkPoints == null)
		{
			Debug.LogError("Faltan asignar los checkPoints con su Tag CheckPoints o TriggersCamera");
		}
	}

	public override void GameLose(bool diePlayer)
	{
		if (diePlayer)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead = true;
		}
		GameController.instance.PlayerControllerProxyBotRef.GetDragon().DragonInputsController.IgnoreInput = true;
		base.GameLose(diePlayer);
	}

	public override GameModeType GetGameMode()
	{
		return GameModeType.RACE;
	}

	public override string GetTextLoseGUI()
	{
		return "tid_grinding_fail_race_message";
	}

	private void SpawnBot()
	{
		GameObject gameObject = GameObject.Find("SpawnBotPoint");
		if ((bool)gameObject)
		{
			SetupDragon(gameObject.GetComponent<SpawnBotInfo>());
			DragonData dragonById = GameData.Instance.GetDragonById(botDragonId);
			GameObject gameObject2 = Object.Instantiate(Resources.Load(dragonById.PrefabName)) as GameObject;
			gameObject2.transform.position = gameObject.transform.position;
			gameObject2.transform.rotation = gameObject.transform.rotation;
			GameController.instance.PlayerControllerProxyBotRef = new ProxyPlayer(gameObject2.GetComponent<DragonCharacterController>());
			GameController.instance.PlayerControllerProxyBotRef.GetDragon().IsBot = true;
			GameController.instance.PlayerControllerProxyBotRef.GetDragon().DragonInputsController.IgnoreInput = true;
			GameController.instance.ProxyPlayers.Add(GameController.instance.PlayerControllerProxyBotRef);
			SkinEffect component = gameObject2.GetComponent<SkinEffect>();
			component.ApplySkin(botDragonId, botDragonSkinId);
			gameObject2.tag = "PlayerBot";
		}
	}

	private void SetupDragon(SpawnBotInfo spawnBotInfo)
	{
		DragonPrefabReferenceHelper.SetupDefaultDragon(ref botDragonId, ref botDragonSkinId);
		if (spawnBotInfo != null)
		{
			botDragonId = spawnBotInfo.DragonPrefabId;
			botDragonSkinId = spawnBotInfo.SkinId;
			DragonPrefabReferenceHelper.SetupDragonAndSkin(ref botDragonId, ref botDragonSkinId);
		}
	}

	private void SpawnEndLevelItem()
	{
		GameObject gameObject = GameObject.Find("SpawnEndLevel");
		if ((bool)gameObject)
		{
			Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("RaceGoalZone", ResourcesFolderPathHelper.GAME_MODES)), gameObject.transform.position, Quaternion.identity);
		}
	}

	public override void PlayLevelMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
		base.PlayLevelMusic();
	}
}
