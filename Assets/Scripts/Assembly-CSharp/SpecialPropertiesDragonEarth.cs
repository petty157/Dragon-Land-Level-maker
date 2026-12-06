using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonEarth : ISpecialProperties
{
	private CharacterController _cc;

	private bool _active;

	private float Speed = 15f;

	private float Duration = 0.5f;

	private float _durationCounter;

	private GameObject _particle;

	private ParticleSystem[] m_particles;

	private EarthRollTrigger _ert;

	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.EARTH_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
	}

	public override void Start()
	{
		base.Start();
		if (_ert == null)
		{
			_ert = (Object.Instantiate(Resources.Load("EarthRollTrigger"), base.transform.position, base.transform.rotation) as GameObject).GetComponent<EarthRollTrigger>();
			_ert.transform.parent = base.transform;
			_ert.SPDE = this;
			_ert.gameObject.SetActive(false);
		}
	}

	private void OnEnable()
	{
		if (GameData.Instance != null)
		{
			Speed = GameData.Instance.GetGlobalSettingsByKey("speed_velocity_attack_earth", Speed);
			Duration = GameData.Instance.GetGlobalSettingsByKey("duration_velocity_attack_earth", Duration);
		}
		_cc = GetComponent<CharacterController>();
	}

	private void FixedUpdate()
	{
		if (_active)
		{
			_cc.Move(base.transform.forward * Speed * Time.fixedDeltaTime);
			_durationCounter += Time.fixedDeltaTime;
			if (_durationCounter >= Duration)
			{
				_active = false;
				ParticleManager.Instance.StopParticles(m_particles);
				_dcc.SetAnimatorTrigger("SpecialAttackEnd");
				_ert.gameObject.SetActive(false);
			}
		}
	}

	public override bool CanBeHitByEnemy(IEnemy enemy)
	{
		return !_active;
	}

	public override bool CanDestroyObject()
	{
		if (_active)
		{
			return true;
		}
		return false;
	}

	public override void EnemyHitSpecialAttack(IEnemy enemy)
	{
		if (enemy.IsStackEnemy())
		{
			enemy.RemoveFromStackableFormation();
		}
		if (!enemy.InmuneToForces)
		{
			enemy.TakesDamage(_attackPower);
			enemy.StunEnemy(2.5f);
			Vector3 impactForce = GetImpactForce(enemy);
			BouncingEffect bouncingEffect = enemy.gameObject.AddComponent<BouncingEffect>();
			bouncingEffect.Init(impactForce, -25f, 0.4f, 1f);
		}
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), enemy.gameObject.transform);
	}

	private Vector3 GetImpactForce(IEnemy enemy)
	{
		Vector3 zero = Vector3.zero;
		if (base.transform.InverseTransformPoint(enemy.transform.position).x < 0f)
		{
			zero = base.transform.forward * 10f + -base.transform.right * 5f;
			zero.y = 10f;
		}
		else
		{
			zero = base.transform.forward * 10f + base.transform.right * 5f;
			zero.y = 10f;
		}
		return zero;
	}

	public override void PerformSpecialAttack()
	{
		if (!_dcc.GetInputController().IgnoreInput || TutorialManager.Instance.IsTutorialActive())
		{
			_dcc.SetAnimatorTrigger("SpecialAttackBegin");
			_durationCounter = 0f;
			_active = true;
			_ert.gameObject.SetActive(true);
			_particle = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EARTH_SPECIALATTACK, base.transform.position);
			_particle.transform.parent = base.transform;
			_particle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
			_particle.transform.localPosition = Vector3.up * 0.5f;
			_particle.transform.localRotation = Quaternion.identity;
			_particle.transform.Rotate(Vector3.up * 180f);
			m_particles = _particle.GetComponentsInChildren<ParticleSystem>();
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonEarth");
		}
	}
}
