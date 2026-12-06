using System.Collections.Generic;
using UnityEngine;

public class DebugGFXPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	private GameObject[] _gameplayStacks;

	private GameObject[] _enemies;

	private GameObject[] _coins;

	private GameObject[] _damageObjects;

	private GameObject[] _wallCannons;

	private GameObject _gameUI;

	public DebugGFXPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Toogle Shadows", Color.white, ToogleShadows));
		_buttons.Add(new DebugButtonInfo("Toogle Projector", Color.white, ToogleProjector));
		_buttons.Add(new DebugButtonInfo("Toogle Particles", Color.white, ToogleParticles));
		_buttons.Add(new DebugButtonInfo("Toogle Skinned Meshes", Color.white, ToogleSkinnedMeshes));
		_buttons.Add(new DebugButtonInfo("Toogle Ground", Color.white, ToogleGround));
		_buttons.Add(new DebugButtonInfo("Toogle Ground Off", Color.white, ToogleGroundOff));
		_buttons.Add(new DebugButtonInfo("Toogle Wall", Color.white, ToogleWall));
		_buttons.Add(new DebugButtonInfo("Toogle Mesh Combine", Color.white, ToogleMeshCombine));
		_buttons.Add(new DebugButtonInfo("Toogle Platforms", Color.white, TooglePlatforms));
		_buttons.Add(new DebugButtonInfo("Toogle Platforms Off", Color.white, TooglePlatformsOff));
		_buttons.Add(new DebugButtonInfo("Toogle Water", Color.white, ToogleWater));
		_buttons.Add(new DebugButtonInfo("Toogle Skybox", Color.white, ToogleSkybox));
		_buttons.Add(new DebugButtonInfo("Toogle Clouds", Color.white, ToogleClouds));
		_buttons.Add(new DebugButtonInfo("Toogle Fog", Color.white, ToogleFog));
		_buttons.Add(new DebugButtonInfo("Toogle Enemies", Color.white, ToogleEnemies));
		_buttons.Add(new DebugButtonInfo("Toogle Damage Object", Color.white, ToogleDameObjects));
		_buttons.Add(new DebugButtonInfo("Toogle Coins", Color.white, ToogleCoins));
		_buttons.Add(new DebugButtonInfo("Toogle UI", Color.white, ToogleUI));
		_buttons.Add(new DebugButtonInfo("Toogle All Renderers On", Color.white, ToogleRenderersOn));
		_buttons.Add(new DebugButtonInfo("Toogle All Renderers Off", Color.white, ToogleRenderersOff));
		_buttons.Add(new DebugButtonInfo("Set default shader", Color.white, SetDefaultShader));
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

	private void ToogleShadows(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Shadow");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			gameObject.SetActive(!gameObject.GetActive());
		}
		Shadow[] array3 = Object.FindObjectsOfType<Shadow>();
		Shadow[] array4 = array3;
		foreach (Shadow shadow in array4)
		{
			shadow.enabled = !shadow.enabled;
		}
	}

	private void ToogleProjector(DebugButtonInfo buttonInfo)
	{
		if (!IGameController.IGCInstance)
		{
			return;
		}
		foreach (ProxyPlayer proxyPlayer in IGameController.IGCInstance.ProxyPlayers)
		{
			if (proxyPlayer.GetDragon().IsEnabledShadow())
			{
				proxyPlayer.GetDragon().DisableShadow();
			}
			else
			{
				proxyPlayer.GetDragon().EnableShadow();
			}
		}
	}

	private void ToogleParticles(DebugButtonInfo buttonInfo)
	{
		ParticleSystemRenderer[] array = Object.FindObjectsOfType<ParticleSystemRenderer>();
		ParticleSystemRenderer[] array2 = array;
		foreach (ParticleSystemRenderer particleSystemRenderer in array2)
		{
			particleSystemRenderer.enabled = !particleSystemRenderer.enabled;
		}
	}

	private void ToogleSkinnedMeshes(DebugButtonInfo buttonInfo)
	{
		SkinnedMeshRenderer[] array = Object.FindObjectsOfType<SkinnedMeshRenderer>();
		SkinnedMeshRenderer[] array2 = array;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array2)
		{
			skinnedMeshRenderer.enabled = !skinnedMeshRenderer.enabled;
		}
	}

	private void ToogleGround(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithLayer(LayerMask.NameToLayer("Ground"));
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	private void ToogleGroundOff(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithLayer(LayerMask.NameToLayer("Ground"));
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	private void ToogleWall(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithLayer(LayerMask.NameToLayer("Wall"));
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	private void ToogleMeshCombine(DebugButtonInfo buttonInfo)
	{
		MeshBatcher[] array = Object.FindObjectsOfType<MeshBatcher>();
		MeshBatcher[] array2 = array;
		foreach (MeshBatcher meshBatcher in array2)
		{
			for (int j = 0; j < meshBatcher.transform.childCount; j++)
			{
				meshBatcher.transform.GetChild(j).gameObject.SetActive(!meshBatcher.transform.GetChild(j).gameObject.GetActive());
			}
		}
	}

	private void TooglePlatforms(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithLayer(LayerMask.NameToLayer("Platform"));
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	private void TooglePlatformsOff(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithLayer(LayerMask.NameToLayer("Platform"));
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
	}

	private void ToogleWater(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithName("sea");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	private void ToogleSkybox(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithName("sky");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	private void ToogleClouds(DebugButtonInfo buttonInfo)
	{
		GameObject[] array = FindGameObjectsWithName("cloud");
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			Renderer component = gameObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	private void ToogleFog(DebugButtonInfo buttonInfo)
	{
		RenderSettings.fog = !RenderSettings.fog;
	}

	private void ToogleEnemies(DebugButtonInfo buttonInfo)
	{
		if (_gameplayStacks == null)
		{
			List<GameObject> list = new List<GameObject>();
			StackableEnemy[] array = Object.FindObjectsOfType<StackableEnemy>();
			StackableEnemy[] array2 = array;
			foreach (StackableEnemy stackableEnemy in array2)
			{
				list.Add(stackableEnemy.gameObject);
			}
			_gameplayStacks = list.ToArray();
		}
		GameObject[] gameplayStacks = _gameplayStacks;
		foreach (GameObject gameObject in gameplayStacks)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(!gameObject.GetActive());
			}
		}
		if (_enemies == null)
		{
			List<GameObject> list2 = new List<GameObject>();
			EnemyBehavior[] array3 = Object.FindObjectsOfType<EnemyBehavior>();
			EnemyBehavior[] array4 = array3;
			foreach (EnemyBehavior enemyBehavior in array4)
			{
				list2.Add(enemyBehavior.gameObject);
			}
			_enemies = list2.ToArray();
		}
		GameObject[] enemies = _enemies;
		foreach (GameObject gameObject2 in enemies)
		{
			if (gameObject2 != null)
			{
				gameObject2.SetActive(!gameObject2.GetActive());
			}
		}
	}

	private void ToogleDameObjects(DebugButtonInfo buttonInfo)
	{
		if (_damageObjects == null)
		{
			List<GameObject> list = new List<GameObject>();
			DamageObject[] array = Object.FindObjectsOfType<DamageObject>();
			DamageObject[] array2 = array;
			foreach (DamageObject damageObject in array2)
			{
				list.Add(damageObject.gameObject);
			}
			_damageObjects = list.ToArray();
		}
		GameObject[] damageObjects = _damageObjects;
		foreach (GameObject gameObject in damageObjects)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(!gameObject.GetActive());
			}
		}
		if (_wallCannons == null)
		{
			List<GameObject> list2 = new List<GameObject>();
			WallCannonTrap[] array3 = Object.FindObjectsOfType<WallCannonTrap>();
			WallCannonTrap[] array4 = array3;
			foreach (WallCannonTrap wallCannonTrap in array4)
			{
				list2.Add(wallCannonTrap.gameObject);
			}
			_wallCannons = list2.ToArray();
		}
		GameObject[] wallCannons = _wallCannons;
		foreach (GameObject gameObject2 in wallCannons)
		{
			if (gameObject2 != null)
			{
				gameObject2.SetActive(!gameObject2.GetActive());
			}
		}
	}

	private void ToogleCoins(DebugButtonInfo buttonInfo)
	{
		if (_coins == null)
		{
			List<GameObject> list = new List<GameObject>();
			CherryPrefab[] array = Object.FindObjectsOfType<CherryPrefab>();
			CherryPrefab[] array2 = array;
			foreach (CherryPrefab cherryPrefab in array2)
			{
				list.Add(cherryPrefab.gameObject);
			}
			_coins = list.ToArray();
		}
		GameObject[] coins = _coins;
		foreach (GameObject gameObject in coins)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(!gameObject.GetActive());
			}
		}
	}

	private void ToogleUI(DebugButtonInfo buttonInfo)
	{
		if (_gameUI == null)
		{
			GUIGameSceneController gUIGameSceneController = Object.FindObjectOfType<GUIGameSceneController>();
			if (gUIGameSceneController != null)
			{
				_gameUI = gUIGameSceneController.gameObject;
			}
		}
		if (_gameUI != null)
		{
			_gameUI.gameObject.SetActive(!_gameUI.gameObject.GetActive());
		}
	}

	private void ToogleRenderersOn(DebugButtonInfo buttonInfo)
	{
		ToogleRenderers(true);
	}

	private void ToogleRenderersOff(DebugButtonInfo buttonInfo)
	{
		ToogleRenderers(false);
	}

	private void SetDefaultShader(DebugButtonInfo buttonInfo)
	{
		SetShader("Unlit/Color");
	}

	private void Reset()
	{
		_gameplayStacks = null;
		_enemies = null;
		_coins = null;
		_gameUI = null;
	}

	private GameObject[] FindGameObjectsWithLayer(int layer)
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] array = Object.FindObjectsOfType<GameObject>();
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			if (gameObject.layer == layer)
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	private GameObject[] FindGameObjectsWithName(string name)
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] array = Object.FindObjectsOfType<GameObject>();
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			if (gameObject.name.ToLower().Contains(name))
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	private void ToogleRenderers(bool enable)
	{
		Renderer[] array = Object.FindObjectsOfType<Renderer>();
		Renderer[] array2 = array;
		foreach (Renderer renderer in array2)
		{
			renderer.enabled = enable;
		}
	}

	private void SetShader(string name)
	{
		Material material = new Material(Shader.Find(name));
		Renderer[] array = Object.FindObjectsOfType<Renderer>();
		Renderer[] array2 = array;
		foreach (Renderer renderer in array2)
		{
			renderer.material = material;
			for (int j = 0; j < renderer.materials.Length; j++)
			{
				renderer.materials[j] = material;
			}
		}
	}

	public void OnLevelWasLoaded()
	{
		Reset();
	}
}
