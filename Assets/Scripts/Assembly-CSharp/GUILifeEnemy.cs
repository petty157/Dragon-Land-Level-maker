using UnityEngine;

public class GUILifeEnemy : MonoBehaviour
{
	public static bool LifeParticlesEnemies = true;

	public IEnemy Enemy;

	public UISprite HealthBarSprite;

	public UILabel HealthBarLabel;

	public UIProgressBar progressBar;

	private float _currentLifePercent;

	private int _currentLives;

	private float _hsbHGreen;

	private float _hsbHRed;

	private void Start()
	{
		_hsbHGreen = HSBColor.FromColor(Color.green).h;
		_hsbHRed = HSBColor.FromColor(Color.red).h;
		_currentLives = Enemy.HP;
		_currentLifePercent = 1f;
		progressBar.value = 1f;
		HealthBarSprite.color = GetColorForLifePercent(_currentLifePercent);
		HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, _currentLives.ToString(), Enemy.MaxHP.ToString());
		FaceToScreen(Camera.main);
		int lastDamageTaken = Enemy.GetLastDamageTaken();
		if (lastDamageTaken > 0)
		{
			ThrowLifeCHangeParticle(-lastDamageTaken);
			Enemy.ResetLastDamageTaken();
		}
	}

	private void FaceToScreen(Camera cam)
	{
		if (cam != null)
		{
			base.transform.LookAt(base.transform.position + cam.transform.forward * 2f);
		}
	}

	private void Update()
	{
		FaceToScreen(Camera.main);
		float lifePercent = Enemy.GetLifePercent();
		if (lifePercent != _currentLifePercent)
		{
			if (Mathf.Abs(lifePercent - _currentLifePercent) < 0.01f)
			{
				_currentLifePercent = lifePercent;
			}
			else
			{
				_currentLifePercent = Mathf.Lerp(_currentLifePercent, lifePercent, 0.1f);
			}
			progressBar.value = Mathf.Clamp(_currentLifePercent, 0f, 1f);
			HealthBarSprite.color = GetColorForLifePercent(_currentLifePercent);
		}
		if (_currentLives != Enemy.HP)
		{
			_currentLives = Enemy.HP;
			HealthBarLabel.SetKey("tid_powerup_remaining_uses", false, _currentLives.ToString(), Enemy.MaxHP.ToString());
		}
		int lastDamageTaken = Enemy.GetLastDamageTaken();
		if (lastDamageTaken > 0)
		{
			ThrowLifeCHangeParticle(-lastDamageTaken);
			Enemy.ResetLastDamageTaken();
		}
	}

	private void ThrowLifeCHangeParticle(int damage)
	{
		if (LifeParticlesEnemies)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("DamageLabelPanel"), base.transform.position, base.transform.rotation) as GameObject;
			gameObject.GetComponent<GUILifeChange>().Init(damage, 1.5f, false);
		}
	}

	private Color GetColorForLifePercent(float percent)
	{
		float h = Mathf.Lerp(_hsbHRed, _hsbHGreen, percent);
		return new HSBColor(h, 1f, 1f).ToColor();
	}
}
