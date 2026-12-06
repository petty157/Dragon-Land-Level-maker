using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyBomb : MonoBehaviour
{
	public float Acceleration = -9.81f;

	public float ExplosionArea = 3f;

	public float ScaleMeshShadow = 4f;

	[HideInInspector]
	public bool expensiveShadow;

	private float _velocity;

	private float _deltaTime;

	private Shadow _s;

	private Vector3 _localScale;

	public IEnemy Owner { get; set; }

	private void Start()
	{
		base.transform.rotation = Quaternion.identity;
		_s = base.gameObject.AddComponent<Shadow>();
		_s.AttachToParent = true;
		_s.HaveToUpdateFloor = expensiveShadow;
		_s.OnReload();
	}

	public void DetachShadow()
	{
		if ((bool)_s && (bool)_s.MyShadow)
		{
			_s.MyShadow.transform.parent = null;
			_localScale = _s.MyShadow.transform.localScale;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up));
			if ((bool)Owner)
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, Owner.gameObject, 10);
			}
			Object.Destroy(base.gameObject);
		}
		else if (PhysicsHelper.ImpactBomb(other))
		{
			CheckPlayer();
			CheckEnemy();
			CheckBoxes();
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up));
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position);
			Object.Destroy(base.gameObject);
		}
	}

	private void CheckPlayer()
	{
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			DragonCharacterController dragon = IGameController.IGCInstance.ProxyPlayers[i].GetDragon();
			if (Vector3.SqrMagnitude(dragon.transform.position - base.transform.position) < ExplosionArea * ExplosionArea)
			{
				dragon.GetCollisionController().HitByEnemyProjectile(dragon.transform.position - base.transform.position, (!(Owner != null)) ? base.gameObject : Owner.gameObject, 10);
			}
		}
	}

	private void CheckEnemy()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		for (int i = 0; i < array.Length; i++)
		{
			if ((bool)array[i].GetComponent<IEnemy>() && Vector3.SqrMagnitude(array[i].transform.position - base.transform.position) < ExplosionArea * ExplosionArea)
			{
				array[i].GetComponent<IEnemy>().InstantDeath();
			}
		}
	}

	private void CheckBoxes()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Boxes");
		for (int i = 0; i < array.Length; i++)
		{
			if (Vector3.SqrMagnitude(array[i].transform.position - base.transform.position) < ExplosionArea * ExplosionArea)
			{
				array[i].GetComponent<Box>().OnHitInBox(false);
			}
		}
	}

	private void FixedUpdate()
	{
		if (!base.transform.parent)
		{
			_velocity += Acceleration * Time.deltaTime * Time.deltaTime;
			_deltaTime += Time.deltaTime;
			GetComponent<Rigidbody>().MovePosition(base.transform.position + _velocity * _velocity * Mathf.Sign(Acceleration) * Vector3.up * Owner.GetSpeedModifierFactor());
			if ((bool)_s && (bool)_s.MyShadow)
			{
				_s.MyShadow.transform.localScale = Vector3.Lerp(_localScale, _localScale * ScaleMeshShadow, _deltaTime);
			}
		}
		base.transform.rotation = Quaternion.identity;
	}

	private void OnDrawGizmosSelected()
	{
		if (ExplosionArea > 0f)
		{
			Gizmos.DrawWireSphere(base.transform.position, ExplosionArea);
		}
	}
}
