using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class FireBall : MonoBehaviour
{
	private const float kMaxDistanceVisiblity = 50f;

	private const float kMaxHeight = 2f;

	private const float kMaxAngle = 60f;

	private const float kAngleRotate = 35f;

	private const float kMinAngleToStartRotate = 5f;

	private const float kDistanceBySecond = 20f;

	public int AttackPower = 10;

	private SphereCollider _ballcollider;

	private ParticleSystem[] m_particleSystems;

	private GameObject _targetEnemy;

	private float _deltaTimeFireball;

	private float _maxTimeFireball = 2f;

	private void OnEnable()
	{
		m_particleSystems = GetComponentsInChildren<ParticleSystem>();
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Boxes");
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			list.Add(array2[j]);
		}
		_deltaTimeFireball = 0f;
		_targetEnemy = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
		_ballcollider = GetComponent<SphereCollider>();
		if (_ballcollider != null)
		{
			_ballcollider.enabled = true;
		}
	}

	private void FixedUpdate()
	{
		_deltaTimeFireball += Time.fixedDeltaTime;
		if (_deltaTimeFireball < _maxTimeFireball && _deltaTimeFireball != -1f)
		{
			Vector3 position = base.transform.GetComponent<Rigidbody>().position + base.transform.forward * 20f * Time.fixedDeltaTime;
			PrototypeHelper.RotationProjectile(_targetEnemy, base.transform, 5f, 35f);
			PrototypeHelper.MovementProjectile(base.transform, position);
		}
		else if (_deltaTimeFireball != -1f)
		{
			_deltaTimeFireball = -1f;
			OnDesappearTimed();
		}
	}

	private void ThrowParticleAndHit(GameObject other, RaycastHit hit)
	{
		Vector3 zero = Vector3.zero;
		if (other.tag == "Enemy")
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.Euler(new Vector3(-90f, 0f, 0f)), other.transform);
			zero = other.transform.position - Vector3.up * 0.5f;
			if (!other.GetComponent<BallLightning>())
			{
				GameObject gameObject = null;
				if (PrototypeHelper.IsEnemy(other))
				{
					gameObject = other.gameObject;
				}
				else if ((bool)other.transform.parent)
				{
					gameObject = other.transform.parent.gameObject;
				}
				if ((bool)gameObject)
				{
					IEnemy component = gameObject.GetComponent<IEnemy>();
					if (component != null && component.GetEnemyType() != EnemyType.KICKING_BOMB)
					{
						component.TakesDamage(IGameController.IGCInstance.PlayerControllerProxyRef, IEnemy.Hit.PROJECTILE, AttackPower);
						component.StunEnemy(1f);
					}
				}
			}
		}
		else
		{
			zero = hit.point - Vector3.up * 0.5f;
		}
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_EXPLOSION, zero);
	}

	private void OnHitDragons(Collider other)
	{
		Vector3 forward = other.transform.position - base.transform.position;
		RaycastHit hit;
		if (PhysicsHelper.IsProjectileImpacted(forward, base.transform, out hit))
		{
			ThrowParticleAndHit(other.gameObject, hit);
		}
	}

	private void OnHitBoxes(Collider other)
	{
		other.GetComponentInChildren<Box>().OnHitPlayer(false);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_EXPLOSION, other.transform.position);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (PhysicsHelper.IsProjectileCollisioning(other))
		{
			if (other.tag != "Boxes")
			{
				OnHitDragons(other);
			}
			else
			{
				OnHitBoxes(other);
			}
			DestroyFireball();
		}
		else if (PhysicsHelper.IsProjectileFireballCollisioning(other))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_EXPLOSION, base.transform.position);
			DestroyFireball();
		}
		BreakableBlock component = other.GetComponent<BreakableBlock>();
		if ((bool)component)
		{
			component.Break();
		}
		DestroyableObject component2 = other.GetComponent<DestroyableObject>();
		if ((bool)component2)
		{
			component2.OnHit(base.gameObject);
			DestroyFireball();
		}
	}

	private void DestroyFireball()
	{
		MasterAudio.PlaySoundAndForget("EFExplosion");
		OnDesappearTimed();
	}

	private void OnDesappearTimed()
	{
		if (_ballcollider != null)
		{
			_ballcollider.enabled = false;
		}
		ParticleManager.Instance.StopParticles(m_particleSystems);
	}
}
