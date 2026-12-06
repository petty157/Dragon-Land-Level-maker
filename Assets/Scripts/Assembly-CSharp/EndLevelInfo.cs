using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevelInfo
{
	private static EndLevelInfo _instance;

	private Dictionary<int, GamePlayDragonData> usedDragonIDs = new Dictionary<int, GamePlayDragonData>();

	private GamePlayExperienceController gpec;

	public bool LevelCompleted;

	public Dictionary<int, List<int>> collectedItemsCatched = new Dictionary<int, List<int>>();

	public Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>> collectedItemsGenericCatched = new Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>>();

	public IGameMode GameMode;

	public int Coins;

	public int ItemsCollected;

	public float TimeLevel;

	public int DragonsUsed;

	public int SkinsUsed;

	public int EnemyKilled;

	public int EnemyDamageAmount;

	public int ItemPicked;

	public int ItempPotionHpPicked;

	public int NumberOfItemsUsed;

	public int PiecesLost;

	public int CurrentLife;

	public int LifePicked;

	public Dictionary<int, int> CollectedBrick;

	public string lastScene;

	public int MultiplayerRacePosition;

	private static RenderTexture s_backGround;

	public static EndLevelInfo Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EndLevelInfo();
			}
			return _instance;
		}
		set
		{
			_instance = value;
		}
	}

	public Dictionary<int, GamePlayDragonData> UsedDragonIDs
	{
		get
		{
			return usedDragonIDs;
		}
	}

	public GamePlayExperienceController GamePlayeExperienceController
	{
		get
		{
			return gpec;
		}
	}

	public void Init(GameController gc)
	{
		usedDragonIDs = gc.GetUsedDragons();
		gpec = gc.GamePlayExperienceController;
		GameMode = gc.GameMode;
		Coins = gc.GetCoins();
		ItemsCollected = GameMode.GetItemsCollected();
		TimeLevel = gc.GetTime();
		collectedItemsGenericCatched = gc.collectedItemsGenericCatched;
		collectedItemsCatched = gc.collectedItemsCatched;
		DragonsUsed = gc.GetUsedDragonsCount();
		SkinsUsed = gc._skinsUsed;
		EnemyKilled = gc._enemyKilledCounter;
		EnemyDamageAmount = gc._enemyDamageAmount;
		ItemPicked = gc._itemPickedCounter;
		ItempPotionHpPicked = gc._itemPickedPotionHpCounter;
		NumberOfItemsUsed = gc.NumberOfItemsUsed;
		PiecesLost = gc._piecesLostCounter;
		CurrentLife = gc.CurrentLife;
		LifePicked = gc._lifePickedCounter;
		CollectedBrick = gc.collectedBrick;
		lastScene = SceneManager.GetActiveScene().name;
		MultiplayerRacePosition = ((!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(gc.PlayerControllerProxyRef.GetDragon().playerID) : 0);
		GenerateEndTexture();
	}

	private void UpdateQueueMaterial(Renderer[] arrend, int idQueue)
	{
		foreach (Renderer renderer in arrend)
		{
			for (int j = 0; j < renderer.sharedMaterials.Length; j++)
			{
				Material material = renderer.sharedMaterials[j];
				if (material != null && material.shader != null && material.shader.name.Contains("Custom/Diffuse Vertex Color"))
				{
					renderer.sharedMaterials[j].renderQueue = idQueue;
				}
			}
		}
	}

	public void GenerateEndTexture()
	{
		float num = 1f;
		num = RenderData.GetSettingUpdownSampleFactor();
		if (num == 0f)
		{
			num = 1f;
		}
		s_backGround = new RenderTexture((int)((float)Screen.width * num), (int)((float)Screen.height * num), 16);
		Renderer[] arrend = (Renderer[])Resources.FindObjectsOfTypeAll(typeof(Renderer));
		int num2 = 3000;
		UpdateQueueMaterial(arrend, num2 - 1);
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera in allCameras)
		{
			if (!camera.name.Contains("GUILevel") && camera.name != "UI")
			{
				camera.targetTexture = s_backGround;
				camera.Render();
				camera.targetTexture = null;
			}
		}
		UpdateQueueMaterial(arrend, -1);
	}

	private bool GenerateTextureShotPhoto(int width, int height, ref Texture2D screenShotPhoto)
	{
		Rect source = new Rect(0f, 0f, width, height);
		screenShotPhoto = new Texture2D(width, height, TextureFormat.RGB24, false);
		if (screenShotPhoto != null)
		{
			RenderTexture.active = s_backGround;
			screenShotPhoto.ReadPixels(source, 0, 0);
			screenShotPhoto.Apply();
			s_backGround.Destroy();
			s_backGround = null;
			RenderTexture.active = null;
		}
		return screenShotPhoto != null;
	}

	public Texture GetEndTexture(bool forceLoad = false)
	{
		Texture texture = null;
		if (forceLoad || s_backGround == null)
		{
			texture = s_backGround;
			s_backGround = null;
			return texture;
		}
		Texture2D screenShotPhoto = null;
		if (GenerateTextureShotPhoto(s_backGround.width, s_backGround.height, ref screenShotPhoto))
		{
			return screenShotPhoto;
		}
		texture = s_backGround;
		s_backGround = null;
		return texture;
	}

	public bool ApplyXpToDragons(int dragonId)
	{
		bool result = gpec.ApplyXpToDragons(dragonId);
		if (usedDragonIDs.ContainsKey(dragonId))
		{
			usedDragonIDs[dragonId].UpdateLevel(UserState.Instance.GetDragonLevel(dragonId));
		}
		return result;
	}
}
