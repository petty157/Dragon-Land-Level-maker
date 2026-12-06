using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class BouncingFireball : MonoBehaviour
{
	private const float kMaxDistanceVisiblity = 50f;

	private const float kMaxHeight = 2f;

	private const float kMaxAngle = 60f;

	private const float kAngleRotate = 35f;

	private const float kMinAngleToStartRotate = 5f;

	private const float kDistanceBySecond = 20f;

	private const float kBounceSpeedLoss = 0.8f;

	private const float _horizontalSpeed = 10f;

	private const float CustomGravity = -20f;

	public int AttackPower = 10;

	private ParticleSystem[] m_particleSystems;

	private MeshRenderer[] m_rendererers;

	public GameObject ParticleFireball;

	private float _currentVerticalAccel = 8f;

	private float _deltaTimeFireball;

	private float _maxTimeFireball = 3f;

	private bool _exploded;

	private GameObject _targetEnemy;

	private void OnEnable()
	{
		m_particleSystems = GetComponentsInChildren<ParticleSystem>();
		m_rendererers = GetComponentsInChildren<MeshRenderer>();
		ParticleManager.Instance.ShowRenderers(true, m_rendererers);
		_exploded = false;
		_currentVerticalAccel = 8f;
		_deltaTimeFireball = 0f;
		GetComponent<Rigidbody>().freezeRotation = true;
		ParticleFireball.transform.localPosition = Vector3.zero;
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
		_targetEnemy = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
	}

	private void FixedUpdate()
	{
		if (!_exploded)
		{
			_deltaTimeFireball += Time.deltaTime;
			if (_deltaTimeFireball < _maxTimeFireball && !_exploded)
			{
				Vector3 position = base.transform.position;
				position += base.transform.forward * 10f * Time.deltaTime;
				position.y += _currentVerticalAccel * Time.deltaTime;
				PrototypeHelper.RotationProjectile(_targetEnemy, base.transform, 5f, 35f);
				PrototypeHelper.MovementProjectile(base.transform, position);
				_currentVerticalAccel += -20f * Time.deltaTime;
				ParticleFireball.transform.Rotate(ParticleFireball.transform.right * 20f);
			}
			else if (_deltaTimeFireball != -1f)
			{
				_deltaTimeFireball = -1f;
				onDesappear(base.transform.position);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (PhysicsHelper.IsProjectileCollisioning(other))
		{
			Vector3 forward = other.transform.position - base.transform.position;
			RaycastHit hit;
			if (PhysicsHelper.IsProjectileImpacted(forward, base.transform, out hit))
			{
				Vector3 zero = Vector3.zero;
				if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
				{
					ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.Euler(new Vector3(-90f, 0f, 0f)), other.transform);
					zero = other.transform.position - Vector3.up * 0.5f;
					GameObject gameObject = null;
					gameObject = ((!other.name.Contains("Magnet")) ? other.transform.gameObject : other.transform.parent.gameObject);
					IEnemy component = gameObject.GetComponent<IEnemy>();
					if ((bool)component && component.GetEnemyType() != EnemyType.KICKING_BOMB)
					{
						component.TakesDamage(AttackPower);
						component.StunEnemy(1f);
					}
				}
				else if (other.CompareTag("Boxes"))
				{
					zero = hit.point - Vector3.up * 0.5f;
					OnHitBox(other);
				}
				else
				{
					zero = hit.point - Vector3.up * 0.5f;
				}
				_exploded = true;
				onDesappear(zero);
			}
		}
		BreakableBlock component2 = other.GetComponent<BreakableBlock>();
		if ((bool)component2)
		{
			component2.Break();
		}
		DestroyableObject component3 = other.GetComponent<DestroyableObject>();
		if ((bool)component3)
		{
			component3.OnHit(base.transform.gameObject);
		}
	}

	private void OnHitBox(Collider other)
	{
		other.GetComponentInChildren<Box>().OnHitPlayer(false);
	}

	private void OnCollisionEnter(Collision collision)
	{
		ContactPoint[] contacts = collision.contacts;
		foreach (ContactPoint contactPoint in contacts)
		{
			if (collision.collider.tag != "Player")
			{
				if (Vector3.Angle(contactPoint.normal, Vector3.up) < 5f)
				{
					_currentVerticalAccel = Mathf.Abs(_currentVerticalAccel) * 0.8f;
					continue;
				}
				_exploded = true;
				onDesappear(base.transform.position);
			}
		}
	}

	private void onDesappear(Vector3 position)
	{
		ParticleManager.Instance.ShowRenderers(false, m_rendererers);
		ParticleManager.Instance.StopParticles(m_particleSystems);
		MasterAudio.PlaySoundAndForget("EFExplosion");
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION, position, Quaternion.identity);
	}
}
