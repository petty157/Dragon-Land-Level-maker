using UnityEngine;

public class GUILifeBoss : MonoBehaviour
{
	private const float EffectTime = 0.6f;

	private const float StayTime = 0.3f;

	public UITexture BossTexture;

	public UISprite HealthBarSprite;

	public UISprite HealthLostSprite;

	public UILabel HealthBarLabel;

	[HideInInspector]
	public string BossPortraitName;

	private IEnemy _enemyBoss;

	private float _lifePercent;

	private float _currentLifePercent;

	private float _previousLifePercent;

	private int _currentLives;

	private int _maxLives;

	private Vector3 _scale = Vector3.zero;

	private float _scaleFactor = 1.3f;

	private float _scaleTime = 0.25f;

	private float _time;

	public int StartWidth;

	public void SetBossEnemy(IEnemy boss)
	{
		_enemyBoss = boss;
	}

	private void Start()
	{
		BossTexture.mainTexture = Resources.Load(BossPortraitName) as Texture;
		_lifePercent = _enemyBoss.GetLifePercent();
		_currentLifePercent = _lifePercent;
		_previousLifePercent = _currentLifePercent;
		_currentLives = _enemyBoss.HP;
		HealthBarLabel.SetText(_currentLives + " / " + _enemyBoss.MaxHP);
		_scale = base.transform.localScale;
	}

	private void Update()
	{
		if (_enemyBoss == null)
		{
			base.gameObject.SetActive(false);
			return;
		}
		_time += Time.deltaTime;
		_lifePercent = _enemyBoss.GetLifePercent();
		if (_currentLives != _enemyBoss.HP)
		{
			int num = _enemyBoss.HP - _currentLives;
			GameObject gameObject = Object.Instantiate(Resources.Load("DamageLabelPanelUI"), HealthBarLabel.transform.position, base.transform.rotation) as GameObject;
			gameObject.transform.parent = HealthBarLabel.transform;
			gameObject.transform.localPosition = Vector3.zero;
			GUILifeChange component = gameObject.GetComponent<GUILifeChange>();
			component.Init(num, -60f, num > 0);
			component.LookAtCamera = false;
			_previousLifePercent = (float)_currentLives / (float)_enemyBoss.MaxHP;
			_time = 0f;
			_currentLives = _enemyBoss.HP;
			HealthBarLabel.SetText(_currentLives + " / " + _enemyBoss.MaxHP);
			HealthBarSprite.width = (int)Mathf.Lerp(HealthBarSprite.minWidth, StartWidth, _lifePercent);
			TakeDamageEffect();
		}
		if (_maxLives != _enemyBoss.MaxHP)
		{
			_maxLives = _enemyBoss.MaxHP;
			_previousLifePercent = (float)_currentLives / (float)_enemyBoss.MaxHP;
			HealthBarLabel.SetText(_currentLives + " / " + _enemyBoss.MaxHP);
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
			HealthLostSprite.width = (int)Mathf.Lerp(HealthLostSprite.minWidth, StartWidth, _currentLifePercent);
		}
	}

	public void Reload()
	{
		BossTexture.mainTexture = Resources.Load(BossPortraitName) as Texture;
		_lifePercent = _enemyBoss.GetLifePercent();
		_currentLifePercent = _lifePercent;
		_previousLifePercent = _currentLifePercent;
		HealthBarSprite.width = (int)Mathf.Lerp(HealthBarSprite.minWidth, StartWidth, _lifePercent);
		HealthLostSprite.width = (int)Mathf.Lerp(HealthLostSprite.minWidth, StartWidth, _currentLifePercent);
		_currentLives = _enemyBoss.HP;
		HealthBarLabel.SetText(_currentLives + " / " + _enemyBoss.MaxHP);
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
