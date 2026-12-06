using UnityEngine;

public class LifePlayer : MonoBehaviour
{
	public int Life = 50;

	private int _hp;

	private float _maxTimeAlpha;

	private float _maxDistanceToFloor = 100f;

	private float _distanceToFloor;

	private float _previousY;

	private float _deltaTimeMaxTimeAlpha;

	private bool _death;

	private bool _applyDistanceToFloor;

	private bool _applyAlphaDamage;

	private int _frameAlphaCounter;

	private DragonCharacterController _dCC;

	private CreatureBlink _creatureBlink;

	private bool _normalHeartLifeGame = true;

	private SkinnedMeshRenderer[] _renderers;

	private int _framesInAlpha = 6;

	public bool Dead
	{
		get
		{
			return _death;
		}
		set
		{
			_death = value;
		}
	}

	public bool IsDamaged
	{
		get
		{
			return GetHP() < Life;
		}
	}

	private void Awake()
	{
		PrefabReferenceComponent componentInChildren = GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += OnPrefabLoaded;
		}
		_dCC = GetComponent<DragonCharacterController>();
	}

	private void Start()
	{
		if (_dCC.IsLocalPlayer)
		{
			if (IGameController.IGCInstance.IsMicroLevel())
			{
				Life = ((GameModeMicro)GameController.instance.GameMode).HitsToRespawn;
			}
			else
			{
				DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(_dCC.DragonID);
				if (dragonOwnedById == null)
				{
					dragonOwnedById = UserState.Instance.GetDragonOwnedById(0);
				}
				Life = (int)dragonOwnedById.MaxHealth();
			}
			int hP = (int)Mathf.Max(1f, Mathf.Round((float)Life * IGameController.IGCInstance.CurrentLifePercent));
			SetHP(hP);
			if (Application.targetFrameRate > 0)
			{
				_framesInAlpha = (int)((float)_framesInAlpha * 30f / (float)Application.targetFrameRate);
			}
		}
		else
		{
			SetBotHP(Life);
		}
		_previousY = base.transform.position.y;
		_normalHeartLifeGame = GetHP() != 1;
		_creatureBlink = GetComponent<CreatureBlink>();
		LoadRenderers();
	}

	private void OnPrefabLoaded()
	{
		LoadRenderers();
	}

	private void LoadRenderers()
	{
		_renderers = GetComponentsInChildren<SkinnedMeshRenderer>();
	}

	public void ActiveAlphaDamage(float time = 1.5f)
	{
		_applyAlphaDamage = true;
		_deltaTimeMaxTimeAlpha = 0f;
		_frameAlphaCounter = 0;
		_maxTimeAlpha = time;
	}

	private void checkDistance()
	{
		if (_dCC.IsGrounded)
		{
			if (_distanceToFloor < _maxDistanceToFloor)
			{
				TakesDamage(1, "ApplyDistanceToFloor");
			}
			_distanceToFloor = 0f;
		}
		else
		{
			float num = base.transform.position.y - _previousY;
			if (num < 0f)
			{
				_distanceToFloor += num;
			}
		}
		_previousY = base.transform.position.y;
		IGameController.IGCInstance.CurrentLife = GetHP();
		IGameController.IGCInstance.CurrentLifePercent = GetLifePercent();
	}

	public void setAlphaDamageApply(bool apply)
	{
		_applyAlphaDamage = apply;
	}

	private void Update()
	{
		if (_applyDistanceToFloor && !_death)
		{
			checkDistance();
		}
		if (!_death)
		{
			if (_applyAlphaDamage)
			{
				_deltaTimeMaxTimeAlpha += Time.deltaTime;
				if (_deltaTimeMaxTimeAlpha >= _maxTimeAlpha)
				{
					_applyAlphaDamage = false;
					_deltaTimeMaxTimeAlpha = 0f;
					EnableRenderers(true);
				}
				else
				{
					_frameAlphaCounter++;
					if (_frameAlphaCounter > _framesInAlpha)
					{
						_frameAlphaCounter -= _framesInAlpha;
						SwitchRenderers();
					}
				}
			}
			if (GetHP() == 0 && !_dCC.IsBot)
			{
				_death = true;
				_dCC.GetInputController().GetJoystickController().FireButton.Disable();
				if (!IGameController.IGCInstance.IsMicroLevel())
				{
					GameController.instance.ThrowEventPMaker("Dead");
					GameController.instance.GameMode.GameLose(true);
				}
			}
		}
		else if (_applyAlphaDamage)
		{
			EnableRenderers(true);
			_applyAlphaDamage = false;
		}
	}

	private void EnableRenderers(bool enable)
	{
		if (_renderers == null)
		{
			return;
		}
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null)
			{
				_renderers[i].enabled = enable;
			}
		}
		if ((bool)_creatureBlink)
		{
			_creatureBlink.SetPaused(!base.enabled);
		}
	}

	private void SwitchRenderers()
	{
		if (_renderers == null || _renderers.Length <= 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _renderers.Length; i++)
		{
			if (_renderers[i] != null)
			{
				flag = _renderers[i].enabled;
				break;
			}
		}
		for (int j = 0; j < _renderers.Length; j++)
		{
			if (_renderers[j] != null)
			{
				_renderers[j].enabled = !flag;
			}
		}
		if ((bool)_creatureBlink)
		{
			_creatureBlink.SetPaused(flag);
		}
	}

	public bool HeartGained(int lives)
	{
		if (GetHP() >= Life)
		{
			return false;
		}
		SetHP(Mathf.Min(Life, GetHP() + lives));
		return true;
	}

	public int GetHP()
	{
		return _hp;
	}

	public bool AddHeart(int lives)
	{
		return HeartGained(lives);
	}

	public void TakesDamage(int damage, string source)
	{
		if (!GameController.instance || TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.RECOMMENDED_LIFE))
		{
			return;
		}
		bool flag = GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.RACE;
		bool flag2 = GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE;
		bool flag3 = IGameController.IGCInstance.IsMicroLevel();
		if (GetHP() > 0 && !flag && !flag2)
		{
			if (_normalHeartLifeGame && !flag3)
			{
				LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
				int a = 0;
				if (levelById != null && levelById.Inmortal)
				{
					a = 1;
				}
				SetHP(Mathf.Max(a, GetHP() - damage));
			}
			else if (flag3)
			{
				SetHP(GetHP() - 1);
			}
			ActiveAlphaDamage();
		}
		ProcessDamage(damage, source);
	}

	private void ProcessDamage(int damage, string source)
	{
		if (GameController.instance == null)
		{
			return;
		}
		GameController.instance._piecesLostCounter += damage;
		GameController.instance.AddDamageTaken(_dCC.DragonID, GetHP(), damage);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			int checkpoint = 0;
			FunnelController funnelController = Object.FindObjectOfType<FunnelController>();
			if ((bool)funnelController)
			{
				checkpoint = funnelController.FunnelsCompleted;
			}
			LevelUserState levelUserState = null;
			if (!IGameController.IGCInstance.IsMicroLevel())
			{
				levelUserState = UserState.Instance.GetLevelUserStateById(levelById.Id);
			}
			bool isReward = GameData.Instance.IsRewardRoom(levelById.Id);
			bool isKeysRequired = levelById.IsKeysRequired;
			bool isFirstUnlocked = levelUserState == null || !levelUserState.IsComplete;
			bool isExtra = !levelById.IsNormalNode;
			int usedDragonsCount = GameController.instance.GetUsedDragonsCount();
			int skinsUsed = GameController.instance._skinsUsed;
			int num = (int)GameData.Instance.GetGlobalSettingsByKey("scale_cube", 5f);
			Vector3 position = _dCC.transform.position;
			Vector3 position2 = new Vector3((int)position.x, (int)position.y, (int)position.z);
			int num2 = (int)position2.x / num;
			int num3 = (int)position2.y / num;
			int num4 = (int)position2.z / num;
			if (position.x < 0f)
			{
				num2--;
			}
			if (position.y < 0f)
			{
				num3--;
			}
			if (position.z < 0f)
			{
				num4--;
			}
			string coordCompacts = "S" + num + "X" + num2 + "Y" + num3 + "Z" + num4 + "F";
			EventTrackerHelper.LostHeartPiece(levelById.Name, levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, isReward, isKeysRequired, isFirstUnlocked, isExtra, usedDragonsCount, skinsUsed, checkpoint, source, damage, _dCC.DragonID, GetHP(), coordCompacts, position2, GetHP() <= 0);
		}
	}

	public void SetHP(int hp)
	{
		_hp = hp;
		IGameController.IGCInstance.CurrentLife = hp;
		IGameController.IGCInstance.CurrentLifePercent = GetLifePercent();
	}

	public void SetBotHP(int hp)
	{
		_hp = hp;
	}

	public void Restart()
	{
		SetHP(Life);
		Dead = false;
	}

	public float GetLifePercent()
	{
		return (float)GetHP() / (float)Life;
	}
}
