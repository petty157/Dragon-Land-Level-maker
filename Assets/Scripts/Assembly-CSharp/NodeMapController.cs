using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NodeMapController : MonoBehaviour
{
	public delegate bool canTouch();

	public GameObject nodemapContainer;

	public GameObject containerPlayer;

	public GameObject nodeClicked;

	public GameObject containerArrows;

	public Dictionary<int, Datanode> nodesNormalData = new Dictionary<int, Datanode>();

	public List<GameObject> treasures = new List<GameObject>();

	private GameObject currentNodeMap;

	private int _indexCurrentLevel;

	private bool _moving;

	private Animator _animator;

	private Vector3 _dragonMapPosition;

	private GameObject _player;

	private Dictionary<int, GameResourcesManager.ResourceType> _mostValuableResourcesNotPicked;

	private List<GameObject> _mostValuableResourcesNotPickedObjects = new List<GameObject>();

	private List<GameObject> _aFriendNodes;

	public GameObject Player
	{
		get
		{
			return _player;
		}
		set
		{
			_player = value;
		}
	}

	public bool NodemapUnlocked
	{
		get
		{
			CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
			return currentCampaign != null && currentCampaign.IsAvailable;
		}
	}

	public bool NodeMapCompleted
	{
		get
		{
			CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
			return currentCampaign != null && currentCampaign.IsComplete;
		}
	}

	private void OnEnable()
	{
		if (GameData.Instance.GetCurrentCampaign() != null)
		{
			ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(GameData.Instance.GetCurrentCampaign().Id);
		}
	}

	public void RefreshBossTip()
	{
		foreach (KeyValuePair<int, Datanode> nodesNormalDatum in nodesNormalData)
		{
			nodesNormalDatum.Value.DrawBossTip();
		}
	}

	private void Awake()
	{
		SharedDataDragon.Instance.nodeMapController = this;
	}

	private static bool NodemapInstanceNameEquals(string instanceName, string nodemapId)
	{
		if (string.IsNullOrEmpty(instanceName) || string.IsNullOrEmpty(nodemapId))
		{
			return false;
		}
		if (instanceName.Equals(nodemapId))
		{
			return true;
		}
		// NGUITools.AddChild / Instantiate append "(Clone)".
		return instanceName.Equals(nodemapId + "(Clone)");
	}

	public void Init(CampaignPhaseData campaign)
	{
		if (campaign == null)
		{
			Debug.LogError("[NodeMapController] campaign is null in Init!");
			return;
		}
		// APK used name.Equals(Nodemap). Instantiated objects may be named "Nodemap_x(Clone)".
		// Exact match only — do not use Contains (episode1 vs episode10 ambiguity).
		if (currentNodeMap == null || !NodemapInstanceNameEquals(currentNodeMap.name, campaign.Nodemap))
		{
			if (currentNodeMap != null)
			{
				NGUITools.Destroy(currentNodeMap);
			}
			GameObject prefab = Resources.Load("Nodemaps/" + campaign.Nodemap) as GameObject;
			if (prefab == null)
			{
				prefab = Resources.Load("nodemaps/" + campaign.Nodemap) as GameObject;
			}
			if (prefab == null)
			{
				prefab = Resources.Load(campaign.Nodemap) as GameObject;
			}
			if (prefab != null)
			{
				currentNodeMap = NGUITools.AddChild(nodemapContainer, prefab);
				UIWidget widget = (currentNodeMap != null) ? currentNodeMap.GetComponent<UIWidget>() : null;
				if (widget != null)
				{
					widget.SetAnchor(currentNodeMap.transform.parent);
				}
			}
			else
			{
				Debug.LogError("[NodeMapController] Failed to load nodemap prefab for: " + campaign.Nodemap);
			}
		}
		if (DownloadManager.Instance.IsInBundle(DownloadManager.Instance.GetDefinititionImage(campaign.Image)))
		{
			Texture cachedTexture = TextureReferenceController.Instance.GetCachedTexture(DownloadManager.Instance.GetDefinititionImage(campaign.Image));
			if (cachedTexture != null)
			{
				SetUpNodemapTexture(TextureReferenceController.Instance.GetCachedTexture(DownloadManager.Instance.GetDefinititionImage(campaign.Image)));
			}
		}
		else
		{
			TextureReferenceController.Instance.RemoveTexture();
		}
		UpdateInfoLevelToNodes();
		if (NodemapUnlocked)
		{
			Transform cpT = (currentNodeMap != null) ? currentNodeMap.transform.Find("ContainerPlayer") : null;
			containerPlayer = (cpT != null) ? cpT.gameObject : null;
			Transform caT = (currentNodeMap != null) ? currentNodeMap.transform.Find("ContainerArrows") : null;
			containerArrows = (caT != null) ? caT.gameObject : null;
			if (containerPlayer != null && containerPlayer.transform.childCount > 0)
			{
				containerPlayer.transform.GetChild(0).transform.Rotate(Vector3.up * 90f);
			}
			_indexCurrentLevel = GetPlayerLevel();
			CheckStartMovementDragonAnimation();
			UpdateStartPositionAndRotation();
			if (UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId))
			{
				ShowEpisodeRewardsSelector(false);
				ShowArrows(false, true);
			}
		}
		else
		{
			ProxyPadController.Instance.PadNavigation.SetDragonFocus(null);
			ShowArrows(false);
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			SendFunnelsOpenNodeMap();
		}
		DownloadScenesInBackgroundManager.Instance.Setup(GameData.Instance.GameMode, GameData.Instance.CurrentCampaignId, UserState.Instance.EpisodeMaxLevelReached);
		if (currentNodeMap != null && currentNodeMap.GetComponent<CameraLimitsAssign>() != null) { currentNodeMap.GetComponent<CameraLimitsAssign>().Copy(); }
		InitFriendPictures();
	}

	private void InitFriendPictures()
	{
		int asInt = GameData.Instance.GetGlobalByKey("friends_per_episode").AsInt;
		int num = 0;
		List<int> list = new List<int>();
		foreach (int key in nodesNormalData.Keys)
		{
			list.Add(key);
		}
		List<UserState.SocialFriend> friends = (UserState.Instance != null) ? UserState.Instance.getFriends() : null;
		if (friends == null)
		{
			return;
		}
		friends.Sort(delegate(UserState.SocialFriend a, UserState.SocialFriend b)
		{
			int platform = (int)a.Platform;
			return platform.CompareTo((int)b.Platform);
		});
		{
			return;
		}
		for (int num2 = 0; num2 < friends.Count; num2++)
		{
			if (num >= asInt)
			{
				break;
			}
			UserState.SocialFriend socialFriend = friends[num2];
			if (nodesNormalData.ContainsKey(socialFriend.currentNode) && list.Contains(socialFriend.currentNode) && nodesNormalData[socialFriend.currentNode].AddFriendInNode(socialFriend))
			{
				num++;
				list.Remove(socialFriend.currentNode);
			}
		}
	}

	private void SetUpNodemapTexture(Texture texture)
	{
		currentNodeMap.GetComponent<UITexture>().mainTexture = texture;
	}

	private void SendFunnelsOpenNodeMap()
	{
		switch (UserState.Instance.EpisodeMaxLevelReached)
		{
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowNodeMapLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowNodeMapLevel4);
			break;
		}
	}

	private int GetPlayerLevel()
	{
		CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
		if (currentCampaign == null)
		{
			return -1;
		}
		if (currentCampaign.CompletedLevel != -1)
		{
			LevelData anyLevelById = GameData.Instance.GetAnyLevelById(currentCampaign.CompletedLevel);
			if (anyLevelById == null)
			{
				return -1;
			}
			LevelData anyLevelById2 = GameData.Instance.GetAnyLevelById(anyLevelById.LvlNext);
			if (anyLevelById2 != null && anyLevelById.CampaignId == anyLevelById2.CampaignId)
			{
				return anyLevelById.LvlNext;
			}
		}
		return currentCampaign.CurrentLevel;
	}

	public void ShowMostValuableNotPickedResources()
	{
		_mostValuableResourcesNotPickedObjects.Clear();
		_mostValuableResourcesNotPicked = GameData.Instance.GetMostValuableNotPickedItemPerEpisode();
		foreach (KeyValuePair<int, Datanode> nodesNormalDatum in nodesNormalData)
		{
			if (!nodesNormalDatum.Value.CanShowMostValuableNotPickedResource())
			{
				continue;
			}
			GameResourcesManager.ResourceType value = GameResourcesManager.ResourceType.NONE;
			if (_mostValuableResourcesNotPicked.TryGetValue(nodesNormalDatum.Value.GetCurrentLevel(), out value))
			{
				GameObject gameObject = nodesNormalDatum.Value.ShowMostValuableNotPickedResource(value);
				if (gameObject != null)
				{
					_mostValuableResourcesNotPickedObjects.Add(gameObject);
				}
			}
		}
	}

	public void HideMostValuableNotPickedResources()
	{
		for (int i = 0; i < _mostValuableResourcesNotPickedObjects.Count; i++)
		{
			if (_mostValuableResourcesNotPickedObjects[i] != null)
			{
				iTween.MoveTo(_mostValuableResourcesNotPickedObjects[i], iTween.Hash("position", -Vector3.up * 0.1f, "islocal", true, "time", 0.2f, "easetype", "easeOutCubic"));
				iTween.ScaleTo(_mostValuableResourcesNotPickedObjects[i], iTween.Hash("scale", Vector3.zero, "time", 0.2f, "easetype", "easeOutCubic", "oncomplete", "DestroyGameObject", "oncompletetarget", base.gameObject, "oncompleteparams", _mostValuableResourcesNotPickedObjects[i]));
			}
		}
	}

	private void DestroyGameObject(GameObject go)
	{
		UnityEngine.Object.Destroy(go);
	}

	private void UpdateInfoLevelToNode(GameObject node, LevelData levelData)
	{
		Datanode datanode = node.GetComponent<Datanode>();
		bool flag = datanode != null;
		if (datanode == null)
		{
			datanode = node.AddComponent<Datanode>();
		}
		datanode.SetIdLevel(levelData.Id, !NodemapUnlocked);
		if (flag)
		{
			datanode.CheckIfOpen();
		}
		if (!datanode)
		{
			return;
		}
		Transform transform = datanode.transform.Find("ContainerTouch");
		if ((bool)transform)
		{
			transform.name += levelData.NodeId;
			UIButton component = transform.GetComponent<UIButton>();
			if (component.onClick.Count > 1)
			{
				component.onClick.RemoveAt(component.onClick.Count - 1);
			}
			component.onClick.Add(new EventDelegate(datanode, "LoadLevel"));
		}
		nodesNormalData[levelData.Id] = datanode;
		nodesNormalData[levelData.Id].SetCanTouch(MoveOn);
	}

	public void ReloadNode(int levelId)
	{
		if (nodesNormalData.ContainsKey(levelId))
		{
			nodesNormalData[levelId].GetComponent<Datanode>().Reload();
		}
	}

	private void UpdateInfoLevelToNodes()
	{
		nodesNormalData.Clear();
		Transform transform = currentNodeMap.transform.Find("ContainerNodes");
		if (transform != null)
		{
			Dictionary<int, LevelData> currentLevels = GameData.Instance.GetCurrentLevels();
			{
				foreach (KeyValuePair<int, LevelData> item in currentLevels)
				{
					Transform transform2 = transform.Find(item.Value.NodeId.ToString());
					if (transform2 != null)
					{
						UpdateInfoLevelToNode(transform2.gameObject, item.Value);
					}
					else
					{
						Debug.LogWarning("UpdateInfoLevelToNodes : could not find node with name " + item.Value.NodeId);
					}
				}
				return;
			}
		}
		Debug.LogError("NodeMapController : Could not find ContainerNodes");
	}

	public bool MoveOn()
	{
		return !_moving;
	}

	public bool MovingPlayer()
	{
		return _moving;
	}

	public void OnReloadDragon()
	{
		if (!(containerPlayer == null))
		{
			Transform dragonHolder = containerPlayer.transform.GetChild(0);
			while (dragonHolder.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(dragonHolder.GetChild(0).gameObject);
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).PrefabGUIName)) as GameObject;
			if (gameObject != null)
			{
				SkinEffect se = gameObject.GetComponent<SkinEffect>() ?? gameObject.GetComponentInChildren<SkinEffect>();
				if (se != null) se.LoadDefaultShader = true;
			}
			gameObject.tag = "PlayerNodemap";
			gameObject.transform.parent = containerPlayer.transform.GetChild(0);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
			_player = gameObject;
			PrefabReferenceComponent componentInChildren = gameObject.GetComponentInChildren<PrefabReferenceComponent>();
			if (componentInChildren != null)
			{
				componentInChildren.PrefabInstantiateEvent += LoadAnimator;
			}
		}
	}

	private void LoadAnimator()
	{
		if (_player != null)
		{
			_animator = _player.GetComponentInChildren<Animator>();
		}
	}

	private void CheckStartMovementDragonAnimation()
	{
		OnReloadDragon();
	}

	private IEnumerator ThrowParticle(float time)
	{
		if (SharedDataDragon.Instance.IdLevelBonusUnlocked != -1 && nodesNormalData.ContainsKey(SharedDataDragon.Instance.IdLevelBonusUnlocked))
		{
			GameObject particle = UnityEngine.Object.Instantiate(Resources.Load("ParticleBonus"), nodesNormalData[SharedDataDragon.Instance.IdLevelBonusUnlocked].transform.position, Quaternion.identity) as GameObject;
			particle.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
			particle.transform.localScale /= 4f;
		}
		yield return new WaitForSeconds(time);
		_moving = true;
		SharedDataDragon.Instance.IdLevelBonusUnlocked = -1;
		OnStartWalk();
		EnableArrows(false);
		if (_animator != null)
		{
			_animator.SetFloat("Speed", 1f);
		}
	}

	private void OnStartWalkDragon()
	{
		UIController.Instance.LockBackButton();
		UIController.Instance.EnableBlockScreen(true, PopUpNewWorld.isActive);
		UIController.Instance.LockCamera(true);
		UIController.Instance.ShowTopBlockScreen();
		if (SharedDataDragon.Instance.IdLevelBonusUnlocked != -1)
		{
			StartCoroutine(ThrowParticle(2f));
		}
		else
		{
			StartCoroutine(ThrowParticle(0f));
		}
	}

	public void ExecuteCinematic(Action endCallback)
	{
		StartCoroutine(OnExecuteCinematic(endCallback));
	}

	private void ShowEpisodeRewardsSelector(bool show, bool animate = false)
	{
		if (SharedDataDragon.Instance.nodeMapGUI != null)
		{
			SharedDataDragon.Instance.nodeMapGUI.ShowTreasuresPanel(show, animate);
		}
	}

	private IEnumerator OnExecuteCinematic(Action endCallback)
	{
		NodeMapCameraEffects nmCE = Camera.main.GetComponent<NodeMapCameraEffects>();
		nmCE.SetZoom(1f);
		nmCE.FreezeCameraInCinematic();
		nmCE.transform.position = _player.transform.position + Vector3.up;
		nmCE.LimitsCamera();
		UIController.Instance.ShowBlockScreen(false);
		yield return null;
		UserState.Instance.DisableCinematic(GameData.Instance.CurrentEpisodeId);
		GameObject gO = GameObject.Find("Container3DCage");
		GameObject dragonC = GameObject.Find("Container3DDragon");
		if (gO.transform.childCount > 0 && dragonC.transform.childCount > 0)
		{
			gO.transform.parent.GetComponentInChildren<UIPanel>().alpha = 0f;
			string borgborgPrefab = "CHR_BorgborgMesh_GUI";
			borgborgPrefab = ResourcesFolderPathHelper.GetFullPath(borgborgPrefab, ResourcesFolderPathHelper.ENEMY);
			GameObject boss = UnityEngine.Object.Instantiate(Resources.Load(borgborgPrefab), _player.transform.position + Vector3.up, Quaternion.identity) as GameObject;
			boss.transform.SetParent(_player.transform.parent);
			boss.transform.ChangeLayerAndChildrens(_player.layer);
			boss.transform.Rotate(Vector3.up * 180f);
			boss.transform.localScale = Vector3.one * 0.5f;
			CoreographyBossNodeMap cBNM = boss.AddComponent<CoreographyBossNodeMap>();
			Transform cage = gO.transform.GetChild(0);
			Transform dragonCage = dragonC.transform.GetChild(0);
			cage.ChangeLayerAndChildrens(boss.layer);
			dragonCage.ChangeLayerAndChildrens(boss.layer);
			cage.SetParent(boss.transform);
			cage.localPosition = Vector3.forward * 50f - Vector3.up * 6f;
			dragonCage.SetParent(boss.transform);
			dragonCage.localPosition = Vector3.forward * 50.32f - Vector3.up * 5.76f;
			nmCE.SetBoss(boss);
			endCallback = (Action)Delegate.Combine(endCallback, (Action)delegate
			{
				UIController.Instance.HideBlockScreen();
				UnityEngine.Object.Destroy(boss);
				ShowArrows(true);
				ShowEpisodeRewardsSelector(true, true);
			});
			cBNM.Init(_player.transform.position, gO.transform.position + Vector3.up * 0.2f, 10f, endCallback, _player, cage.gameObject, delegate
			{
				cage.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
				cage.GetComponentInChildren<UIPanel>().alpha = 1f;
				cage.GetComponentInChildren<UIPanel>().transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2Dynamic"));
				dragonCage.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
				cage.SetParent(gO.transform);
				dragonCage.SetParent(cage.transform);
			});
		}
		else
		{
			endCallback();
		}
	}

	public void StartWalkDragon()
	{
		if (UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId))
		{
			ExecuteCinematic(OnStartWalkDragon);
		}
		else
		{
			OnStartWalkDragon();
		}
	}

	private int FromLevelIdToNodeId(int levelId, bool requirement)
	{
		LevelData levelData = GameData.Instance.GetLevelById(levelId);
		if (levelData == null)
		{
			Debug.LogError("NodeMapController : Level " + _indexCurrentLevel + " not in game data");
			return -1;
		}
		if (requirement)
		{
			LevelData levelById = GameData.Instance.GetLevelById(levelData.lvlRequirement);
			if (levelById == null)
			{
				Debug.LogError("NodeMapController : Level " + levelData.lvlRequirement + " not in game data");
				return -1;
			}
			levelData = levelById;
		}
		return levelData.Id;
	}

	private void UpdateStartPositionAndRotation()
	{
		int num = FromLevelIdToNodeId(_indexCurrentLevel, SharedDataDragon.Instance.HasMoveOn);
		if (!nodesNormalData.ContainsKey(num))
		{
			Debug.LogError("NodeMapController : Node " + num + " not found");
			return;
		}
		containerPlayer.transform.position = GetNode(num).position;
		containerPlayer.transform.GetChild(0).rotation = GetNode(num).rotation;
		GameObject gameObject = nodesNormalData[num].gameObject;
		ProxyPadController.Instance.PadNavigation.SetDragonFocus(gameObject.GetComponentInChildren<UIButton>().gameObject);
	}

	private Transform GetNode(int levelId)
	{
		return GetNodeTransform(levelId);
	}

	private Transform GetNodeTransform(int levelId)
	{
		return GetNodeTransform(nodesNormalData[levelId].transform);
	}

	private Transform GetNodeTransform(Transform nodeTransform)
	{
		return nodeTransform.Find("ContainerPlayer3D");
	}

	private Transform GetNodePath(int levelId)
	{
		return GetNodePath(nodesNormalData[levelId].transform);
	}

	private Transform GetNodePath(Transform nodeTransform)
	{
		return nodeTransform.Find("Path");
	}

	private Transform GetNodePoint(Transform root, int index)
	{
		return root.GetChild(index);
	}

	private void OnStartWalk()
	{
		int num = 0;
		int levelId = FromLevelIdToNodeId(_indexCurrentLevel, false);
		int levelId2 = FromLevelIdToNodeId(_indexCurrentLevel, true);
		containerPlayer.transform.position = GetNode(levelId2).position;
		Transform nodePath = GetNodePath(levelId);
		iTween.RotateTo(containerPlayer.transform.GetChild(0).gameObject, iTween.Hash("rotation", GetNodePoint(nodePath, num).rotation.eulerAngles, "time", 0.5f, "easetype", "linear"));
		iTween.MoveTo(containerPlayer, iTween.Hash("position", GetNodePoint(nodePath, num).position, "time", 0.5f, "easetype", "linear", "oncomplete", "NextPoint", "oncompletetarget", base.gameObject, "oncompleteparams", ++num));
	}

	private void NextPoint(int indexPoint)
	{
		int levelId = FromLevelIdToNodeId(_indexCurrentLevel, false);
		Transform nodePath = GetNodePath(levelId);
		if (nodePath.childCount == indexPoint)
		{
			iTween.RotateTo(containerPlayer.transform.GetChild(0).gameObject, iTween.Hash("rotation", GetNode(levelId).rotation.eulerAngles, "time", 0.5f, "easetype", "linear"));
			iTween.MoveTo(containerPlayer, iTween.Hash("position", GetNode(levelId).position, "time", 0.5f, "easetype", "linear", "oncomplete", "EndWalk", "oncompletetarget", base.gameObject));
		}
		else
		{
			iTween.RotateTo(containerPlayer.transform.GetChild(0).gameObject, iTween.Hash("rotation", GetNodePoint(nodePath, indexPoint).rotation.eulerAngles, "time", 0.5f, "easetype", "linear"));
			iTween.MoveTo(containerPlayer, iTween.Hash("position", GetNodePoint(nodePath, indexPoint).position, "time", 0.5f, "easetype", "linear", "oncomplete", "NextPoint", "oncompletetarget", base.gameObject, "oncompleteparams", ++indexPoint));
		}
	}

	private void OpenPopUpAfterWalk(bool showPopUpNextLevel)
	{
		if (showPopUpNextLevel)
		{
			Camera c = (Camera.main != null) ? Camera.main : Camera.current;
			if (c != null)
			{
				NodeMapCameraEffects component = c.GetComponent<NodeMapCameraEffects>();
				if (component != null) component.OpenedPlay();
			}
			if (SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapPopUpController != null)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlayAfterEvent(_indexCurrentLevel);
			}
		}
	}

	private IEnumerator DisableScreenBlocked()
	{
		yield return new WaitForSeconds(0.3f);
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			UIController.Instance.HideTopBlockScreen();
		}
	}

	private void EnableArrows(bool enable)
	{
	}

	private void ShowArrows(bool enable, bool animated = false)
	{
		if (!(containerArrows != null))
		{
			return;
		}
		Transform transform = containerArrows.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			if (enable)
			{
				transform.GetChild(i).GetComponent<Arrow>().Reload();
				transform.GetChild(i).GetComponent<Arrow>().Enable(animated);
			}
			else
			{
				transform.GetChild(i).GetComponent<Arrow>().Disable(animated);
			}
		}
	}

	private void EndWalk()
	{
		if (!PopUpNewWorld.isActive && !NodemapScenesController.Instance.AutoShownPopup)
		{
			UIController.Instance.EnableBlockScreen(false, false);
			UIController.Instance.UnlockCamera(false);
			UIController.Instance.UnLockBackButton();
		}
		StartCoroutine(DisableScreenBlocked());
		_moving = false;
		SharedDataDragon.Instance.HasMoveOn = false;
		EnableArrows(NodemapUnlocked && !NodeMapCompleted);
		bool showPopUpNextLevel = true;
		if (NodeMapHelper.IsNormalNode(GameData.Instance.GameMode, _indexCurrentLevel))
		{
			showPopUpNextLevel = false;
		}
		if (!PopUpNewWorld.isActive)
		{
			OpenPopUpAfterWalk(showPopUpNextLevel);
		}
		if (_animator != null)
		{
			_animator.SetFloat("Speed", 0f);
		}
	}

	public GameObject GetTargetAuxiliarArrow(Arrow.TypeArrow type)
	{
		int maxNormalLevel = NodeMapHelper.GetMaxNormalLevel();
		if (nodesNormalData != null && nodesNormalData.ContainsKey(maxNormalLevel) && nodesNormalData[maxNormalLevel] != null && nodesNormalData[maxNormalLevel].gameObject != null)
		{
			return nodesNormalData[maxNormalLevel].gameObject;
		}
		return null;
	}

	public void CheckUnlockedDragon()
	{
		for (int i = 0; i < treasures.Count; i++)
		{
			GameObject gameObject = treasures[i];
			ContainerBlockedDragon component = gameObject.GetComponent<ContainerBlockedDragon>();
			if ((bool)component)
			{
				int iDDragonUnlocked = component.IDDragonUnlocked;
				if (UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(iDDragonUnlocked)))
				{
					UnityEngine.Object.Destroy(component.gameObject);
				}
			}
		}
	}

	public int GetClickedLevel()
	{
		if (NodeMapHelper.OverrideCurrentLevel != -1)
		{
			return NodeMapHelper.OverrideCurrentLevel;
		}
		int result = 1;
		GameObject gameObject = nodeClicked;
		if (gameObject != null)
		{
			Datanode component = gameObject.GetComponent<Datanode>();
			if (component != null)
			{
				result = component.GetCurrentLevel();
			}
			return result;
		}
		return _indexCurrentLevel;
	}

	public void SetCurrentLevel(int idLevel)
	{
		_indexCurrentLevel = idLevel;
		nodeClicked = null;
	}
}
