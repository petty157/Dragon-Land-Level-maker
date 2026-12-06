using System;
using UnityEngine;

public class GUILifeDragon : MonoBehaviour
{
	private const string TIdPowerUpRemainingUses = "tid_powerup_remaining_uses";

	private const float EffectTime = 0.6f;

	private const float StayTime = 0.3f;

	public static bool LifeParticlesPlayer = true;

	public UISprite HealthBarSprite;

	public UISprite HealthLostSprite;

	public UILabel HealthBarLabel;

	public UISprite DragonBackgroundSprite;

	public GUILifeDragonLowHealthEffect LowHealthEffect;

	private LifePlayer _lifePlayer;

	private float _lifePercent;

	private float _currentLifePercent;

	private float _previousLifePercent;

	private int _currentLives;

	private int _maxLives;

	private Vector3 _scale = Vector3.zero;

	private float _scaleFactor = 1.35f;

	private float _scaleTime = 0.25f;

	private float _time;

	private int _startWidth;

	private int _defaultWidth;

	private float _warning_health_percent = -1f;

	private float _recommendBoosterHealth = 0.3f;

	private void Awake()
	{
		_defaultWidth = HealthBarSprite.width;
	}

	public void Reset()
	{
		LifeParticlesPlayer = true;
		_lifePercent = 0f;
		_currentLifePercent = 0f;
		_previousLifePercent = 0f;
		_currentLives = 1;
		_maxLives = 1;
		_scale = Vector3.zero;
		_scaleFactor = 1.35f;
		_scaleTime = 0.25f;
		_time = 0f;
		_startWidth = 0;
		_warning_health_percent = -1f;
		_recommendBoosterHealth = 0.3f;
		HealthBarSprite.width = _defaultWidth;
		HealthLostSprite.width = _defaultWidth;
		Init();
		SetupLifeData();
	}

	private void Init()
	{
		_startWidth = HealthBarSprite.width;
		_scale = base.transform.localScale;
		_warning_health_percent = GameData.Instance.GetGlobalByKey("warning_health_percent").AsFloat;
		_recommendBoosterHealth = GameData.Instance.GetGlobalByKey("booster_recommend_health").AsFloat;
	}

	private void SetupLifeData()
	{
		if (IGameController.IGCInstance != null)
		{
			_lifePlayer = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<LifePlayer>();
			_previousLifePercent = _lifePlayer.GetLifePercent();
			_currentLifePercent = _lifePlayer.GetLifePercent();
			_currentLives = _lifePlayer.GetHP();
			HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, _currentLives.ToString(), _lifePlayer.Life.ToString());
		}
		else
		{
			Debug.LogException(new Exception("IGameController.IGCInstance is null"), this);
		}
	}

	private void Update()
	{
		if (_lifePlayer == null)
		{
			return;
		}
		_time += Time.deltaTime;
		_lifePercent = _lifePlayer.GetLifePercent();
		if (_currentLives != _lifePlayer.GetHP())
		{
			if (LifeParticlesPlayer)
			{
				int num = _lifePlayer.GetHP() - _currentLives;
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("DamageLabelPanelUI"), HealthBarLabel.transform.position, base.transform.rotation) as GameObject;
				gameObject.transform.parent = HealthBarLabel.transform;
				gameObject.transform.localPosition = Vector3.zero;
				GUILifeChange component = gameObject.GetComponent<GUILifeChange>();
				component.Init(num, -50f, num > 0, true);
				component.LookAtCamera = false;
			}
			_previousLifePercent = (float)_currentLives / (float)_lifePlayer.Life;
			_time = 0f;
			_currentLives = _lifePlayer.GetHP();
			ApplyHealth();
			TakeDamageEffect();
		}
		if (_maxLives != _lifePlayer.Life)
		{
			_maxLives = _lifePlayer.Life;
			_previousLifePercent = (float)_currentLives / (float)_lifePlayer.Life;
			HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, _currentLives.ToString(), _lifePlayer.Life.ToString());
		}
		if (_currentLifePercent != _lifePercent)
		{
			if (Mathf.Abs(_lifePercent - _currentLifePercent) < 0.01f)
			{
				_currentLifePercent = _lifePercent;
			}
			else if (_lifePercent < _currentLifePercent)
			{
				_currentLifePercent = Mathf.Lerp(_previousLifePercent, _lifePercent, (_time - 0.3f) / 0.6f);
			}
			else
			{
				_currentLifePercent = _lifePercent;
			}
			CheckRecommended();
			HealthLostSprite.width = (int)Mathf.Lerp(HealthLostSprite.minWidth, _startWidth, _currentLifePercent);
		}
		if (_lifePercent <= _warning_health_percent)
		{
			if (!LowHealthEffect.enabled)
			{
				LowHealthEffect.enabled = true;
			}
		}
		else if (LowHealthEffect.enabled)
		{
			LowHealthEffect.enabled = false;
		}
	}

	private void ApplyHealth()
	{
		HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, _currentLives.ToString(), _lifePlayer.Life.ToString());
		HealthBarSprite.width = (int)Mathf.Lerp(HealthBarSprite.minWidth, _startWidth, _lifePercent);
	}

	private void CheckRecommended()
	{
		if (!_lifePlayer.Dead && _currentLifePercent <= _recommendBoosterHealth && GameController.instance.CanPlayerUseItems() && !NodeMapHelper.IsBossNode(GAMEMODE.EPISODE, UserState.Instance.CurrentLevel))
		{
			ItemData itemById = GameData.Instance.GetItemById(8);
			GUIMain.Instance.RecommendBooster(itemById);
		}
		else
		{
			ItemData itemById2 = GameData.Instance.GetItemById(8);
			GUIMain.Instance.RemoveRecommendBooster(itemById2);
		}
	}

	public void Reload()
	{
		SetupLifeData();
		HealthBarSprite.width = (int)Mathf.Lerp(HealthBarSprite.minWidth, _startWidth, _lifePercent);
		HealthLostSprite.width = (int)Mathf.Lerp(HealthLostSprite.minWidth, _startWidth, _currentLifePercent);
	}

	private void TakeDamageEffect()
	{
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", _scale * _scaleFactor, "time", _scaleTime, "oncomplete", "RestoreScale", "oncompletetarget", base.gameObject, "easetype", "linear", "ignoretimescale", true));
	}

	private void RestoreScale()
	{
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", _scale, "time", _scaleTime, "easetype", "linear", "ignoretimescale", true));
	}
}
