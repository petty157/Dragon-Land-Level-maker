using DarkTonic.MasterAudio;
using UnityEngine;

public class Datanode : MonoBehaviour
{
	private const float kScaleNode = 1.4f;

	protected const string nameBackgroundNode = "BackgroundNode";

	protected const string labelNode = "LabelNode";

	protected const string labelContainerStar = "ContainerStars";

	protected int _idLevel = -1;

	protected bool _nodemapBlocked;

	protected NodeMapController.canTouch _canTouch;

	protected bool _isNodeOpened;

	protected GameObject _locker;

	private GameObject _panel;

	private GameObject _bossTipNodemap;

	protected FriendPortrait _friendPortrait;

	private void Start()
	{
		Init();
	}

	private void OnDisable()
	{
		if (_friendPortrait != null)
		{
			Object.Destroy(_friendPortrait.gameObject);
			_friendPortrait = null;
		}
		if (_bossTipNodemap != null)
		{
			Object.Destroy(_bossTipNodemap);
		}
	}

	public void ChangeColor(LevelUserState levelUser)
	{
		if (levelUser.IsComplete)
		{
			LevelData levelById = GameData.Instance.GetLevelById(_idLevel);
			if (levelById != null)
			{
				if (levelById.LevelGameType == LevelData.GameType.BOSS)
				{
					GetComponent<UISprite>().spriteName = "gr-node-red";
				}
				else
				{
					GetComponent<UISprite>().spriteName = "gr-node-green-activated";
				}
			}
			else
			{
				GetComponent<UISprite>().spriteName = "gr-node-green-activated";
			}
		}
		else if (levelUser.IsUnlocked)
		{
			GetComponent<UISprite>().spriteName = "gr-node";
		}
	}

	public void ChangeColorBossNode(LevelUserState levelUser)
	{
		if (!GameData.Instance.UseDefeatBossFeature() || !NodeMapHelper.IsBossNode(GameData.Instance.GameMode, _idLevel))
		{
			return;
		}
		if (levelUser.IsComplete)
		{
			LevelData levelById = GameData.Instance.GetLevelById(_idLevel);
			if (levelById != null && NodeMapHelper.IsBossNode(GameData.Instance.GameMode, _idLevel))
			{
				GetComponent<UISprite>().spriteName = "gr-node-red";
			}
		}
		else if (levelUser.IsUnlocked)
		{
			GetComponent<UISprite>().spriteName = "gr-node-yellow-locked";
			ShowBackNode();
		}
		else
		{
			GetComponent<UISprite>().spriteName = "gr-node-grey-locked";
			ShowBackNode();
		}
	}

	private void ShowBackNode()
	{
		_locker = Object.Instantiate(Resources.Load("NodeMaps/BaseNode")) as GameObject;
		_locker.transform.SetParent(base.transform.parent);
		_locker.GetComponent<UISprite>().depth = GetComponent<UISprite>().depth - 1;
		_locker.transform.position = base.transform.position;
		_locker.transform.localPosition -= Vector3.up * 3f;
		_locker.transform.localScale = Vector3.one;
		_locker.layer = base.gameObject.layer;
	}

	public void UnlockedLevel()
	{
		_isNodeOpened = true;
	}

	public void LoadLevel()
	{
		if (!_nodemapBlocked && _isNodeOpened && _canTouch())
		{
			MasterAudio.PlaySoundAndForget("UIMapNodeButton");
			SharedDataDragon.Instance.nodeMapController.nodeClicked = base.gameObject;
			LoadPopUpStart();
		}
	}

	private void Init()
	{
		Transform transform = base.transform.Find("ContainerTouch");
		if ((bool)transform && (bool)transform.GetComponent<Collider>())
		{
			transform.GetComponent<BoxCollider>().size *= 1.5f;
		}
		CheckIfOpen();
	}

	private void LoadPopUpStart()
	{
		LevelData levelById = GameData.Instance.GetLevelById(_idLevel);
		if (levelById.CanBeLoadedByVersion())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickLoadNodeLevel(_idLevel);
		}
		else
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowUpgradeLevelPopup();
		}
	}

	public void SetIdLevel(int idLevel, bool nodemapBlocked)
	{
		_idLevel = idLevel;
		_nodemapBlocked = nodemapBlocked;
	}

	public bool NodeIsOpen()
	{
		return _isNodeOpened;
	}

	public void SetCanTouch(NodeMapController.canTouch canTouch)
	{
		_canTouch = canTouch;
	}

	public int GetCurrentLevel()
	{
		return _idLevel;
	}

	public int GetCurrentLevelLabel()
	{
		UILabel componentInChildren = GetComponentInChildren<UILabel>();
		if (componentInChildren != null)
		{
			return int.Parse(componentInChildren.text);
		}
		return 0;
	}

	public void CheckIfOpen()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(_idLevel);
		if (levelUserStateById != null)
		{
			_isNodeOpened = !levelUserStateById.IsLocked;
			if (_isNodeOpened && !_nodemapBlocked)
			{
				ChangeColor(levelUserStateById);
			}
			if (!levelUserStateById.IsUnlocked)
			{
				DrawPath();
			}
			DrawLocker();
			ChangeColorBossNode(levelUserStateById);
			DrawBossTip();
			DrawElement3D();
		}
	}

	protected void DrawPath()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(_idLevel);
		if (!levelUserStateById.IsComplete)
		{
			return;
		}
		PathSpriteReference componentInChildren = GetComponentInChildren<PathSpriteReference>();
		if (componentInChildren != null)
		{
			if (UserState.Instance.IsCompletedLevelAnimationRequired(_idLevel))
			{
				UserState.Instance.ProcessNextLevelUnlocked();
				componentInChildren.AnimatePath();
			}
			else
			{
				componentInChildren.DrawPath();
			}
		}
	}

	protected void DrawLocker()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(_idLevel);
		if (levelUserStateById != null && NodeMapHelper.IsRequiredToSpendKeys(_idLevel))
		{
			if (levelUserStateById.IsUnlocked)
			{
				GetComponent<UISprite>().spriteName = "gr-node-yellow-locked";
			}
			else
			{
				GetComponent<UISprite>().spriteName = "gr-node-grey-locked";
			}
			ShowBackNode();
		}
	}

	public void DrawElement3D()
	{
		LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(_idLevel);
		if (levelUserStateById == null || levelUserStateById.IsComplete)
		{
			return;
		}
		LevelData levelById = GameData.Instance.GetLevelById(_idLevel);
		if (levelById == null || levelById.Elements3D.Count == 0)
		{
			return;
		}
		Transform transform = base.transform.Find("Container3D");
		if (!(transform != null))
		{
			return;
		}
		if (transform.childCount == 0)
		{
			string text = levelById.Elements3D[0];
			if (!string.IsNullOrEmpty(text))
			{
				InstantiateElement3D(transform, text);
			}
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child == null || child.childCount != 0)
			{
				continue;
			}
			string text2 = ((levelById.Elements3D.Count <= i) ? null : levelById.Elements3D[i]);
			if (!string.IsNullOrEmpty(text2))
			{
				if (i == 0)
				{
					text2 = ResourcesFolderPathHelper.GetFullPath(text2, ResourcesFolderPathHelper.ENEMY);
				}
				GameObject gameObject = InstantiateElement3D(child, text2);
				if (child.name.Contains("Cage") && GameData.Instance.GetDragonToUnlockInGameMode(GameData.Instance.GameMode, -1, true) && GameData.Instance.HasDragonToUnlockInCampaign(GameData.Instance.GetCurrentCampaign()) && GameData.Instance.GetGlobalByKey("show_introduction") != null && GameData.Instance.GetGlobalByKey("show_introduction").AsBool && !_panel)
				{
					GameObject gameObject2 = Object.Instantiate(Resources.Load("DialogNodeMapCage")) as GameObject;
					_panel = new GameObject("Panel");
					UIPanel uIPanel = _panel.AddComponent<UIPanel>();
					uIPanel.depth = 42;
					_panel.transform.SetParent(gameObject.transform);
					_panel.transform.localPosition = Vector3.zero;
					_panel.transform.localScale = Vector3.one;
					gameObject2.transform.SetParent(_panel.transform);
					gameObject2.transform.localPosition = Vector3.zero;
					gameObject2.transform.localScale = Vector3.one;
					gameObject2.transform.position = child.transform.position + Vector3.up * 0.1f - Vector3.forward * 0.25f;
					gameObject2.transform.localScale = Vector3.one;
					_panel.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2Dynamic"));
					gameObject2.GetComponentInChildren<UILabel>().SetKey("tid_nodemap_dragon_in_cage");
				}
			}
		}
	}

	public void DrawBossTip()
	{
		if (!GameData.Instance.UseDefeatBossFeature() || !NodeMapHelper.IsBossNode(GameData.Instance.GameMode, _idLevel))
		{
			return;
		}
		CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
		if (!currentCampaign.BossUnlocked)
		{
			Transform transform = base.transform.Find("Container3DResourceTip");
			if (!(transform != null))
			{
				return;
			}
			_bossTipNodemap = Object.Instantiate(Resources.Load("BossTipNodemap")) as GameObject;
			if (_bossTipNodemap != null)
			{
				_bossTipNodemap.transform.parent = transform.transform;
				_bossTipNodemap.transform.localPosition = Vector3.zero;
				_bossTipNodemap.transform.localScale = Vector3.one * 0.8f;
				NodemapBossTip component = _bossTipNodemap.GetComponent<NodemapBossTip>();
				if (component != null)
				{
					component.Initialize(_idLevel);
				}
			}
		}
		else if (_bossTipNodemap != null)
		{
			Object.Destroy(_bossTipNodemap);
		}
	}

	public bool CanShowMostValuableNotPickedResource()
	{
		LevelData levelById = GameData.Instance.GetLevelById(_idLevel);
		if (levelById != null)
		{
			if (levelById.LevelGameType == LevelData.GameType.BOSS || levelById.LevelGameType == LevelData.GameType.REWARD)
			{
				LevelUserState levelUserStateById = UserState.Instance.GetLevelUserStateById(_idLevel);
				return levelUserStateById != null && levelUserStateById.IsComplete;
			}
			return true;
		}
		return false;
	}

	public GameObject ShowMostValuableNotPickedResource(GameResourcesManager.ResourceType type)
	{
		GameObject result = null;
		Transform transform = base.transform.Find("Container3DResource");
		if (transform != null)
		{
			result = InstantiateElement3DMovingFromNode(transform, GameResourcesManager.GetUIPrefab(type), Vector3.forward * 1f + Vector3.up * 1f, 0.1f, true);
		}
		return result;
	}

	private GameObject InstantiateElement3D(Transform parentTransform, string prefabName)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		if (gameObject != null)
		{
			if (gameObject.name.Contains("Dragon"))
			{
				SkinEffect componentInChildren = gameObject.GetComponentInChildren<SkinEffect>();
				if ((bool)componentInChildren)
				{
					componentInChildren.LoadDefaultShader = true;
				}
			}
			gameObject.transform.parent = parentTransform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
		}
		return gameObject;
	}

	private GameObject InstantiateElement3DMovingFromNode(Transform parentTransform, string prefabName, Vector3 offset, float scale, bool addRotation = false, bool originalRotation = true)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		if (gameObject != null)
		{
			gameObject.transform.parent = parentTransform;
			gameObject.transform.localPosition = Vector3.zero + Vector3.forward * 1f;
			if (!originalRotation)
			{
				gameObject.transform.localRotation = Quaternion.identity;
			}
			gameObject.transform.localScale = Vector3.one * scale;
			gameObject.transform.ChangeLayerAndChildrens(parentTransform.gameObject.layer);
			if (addRotation)
			{
				RotateCollectable rotateCollectable = gameObject.AddComponent<RotateCollectable>();
				if (rotateCollectable != null)
				{
					rotateCollectable.AngularSpeed = 60f;
				}
			}
			iTween.MoveTo(gameObject, iTween.Hash("position", Vector3.zero + offset, "islocal", true, "time", 0.2f, "easetype", "easeOutCubic"));
			iTween.ScaleTo(gameObject, iTween.Hash("scale", Vector3.one, "time", 0.2f, "easetype", "easeOutCubic"));
		}
		return gameObject;
	}

	public virtual void Reload()
	{
		if (!NodeMapHelper.IsRequiredToSpendKeys(_idLevel))
		{
			GetComponent<UISprite>().spriteName = "gr-node";
			if ((bool)_locker)
			{
				Object.Destroy(_locker);
			}
		}
	}

	public bool AddFriendInNode(UserState.SocialFriend friend)
	{
		if (!friend.isFake() && _friendPortrait != null)
		{
			Object.Destroy(_friendPortrait.gameObject);
			_friendPortrait = null;
		}
		if (_friendPortrait == null)
		{
			_friendPortrait = ((GameObject)Object.Instantiate(Resources.Load("FriendPortrait"))).GetComponent<FriendPortrait>();
			_friendPortrait.name = "FriendPortrait" + friend.name;
			_friendPortrait.transform.parent = base.transform;
			_friendPortrait.transform.localScale = Vector3.one;
			_friendPortrait.transform.position = base.transform.position + Vector3.right * 0.05f;
			_friendPortrait.SetFriend(friend);
			return true;
		}
		return false;
	}
}
