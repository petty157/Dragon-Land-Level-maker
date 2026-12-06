using UnityEngine;

public class EnemyShooterProjectileBOSS : MonoBehaviour
{
	public float ProjectileSpeed = 1f;

	public float LifeTime = 10f;

	public string DestroyParticle;

	private float _timeCounter;

	private bool _grounded;

	public IEnemy Owner { get; set; }

	private void FixedUpdate()
	{
		_timeCounter += Time.fixedDeltaTime;
		if (!_grounded)
		{
			GetComponent<Rigidbody>().MovePosition(base.transform.position + base.transform.forward * ProjectileSpeed * Time.fixedDeltaTime);
			if (_timeCounter > LifeTime)
			{
				DestroyProjectile();
			}
		}
		else if (_timeCounter > 4f)
		{
			DestroyProjectile();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			if (_grounded)
			{
				AddBouncingEffect(other.gameObject);
				return;
			}
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, Owner.gameObject, 10);
			DestroyProjectile();
		}
		else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
		{
			if (!_grounded)
			{
				_grounded = true;
				_timeCounter = 0f;
			}
		}
		else if ((bool)other.GetComponent<IEnemy>() && _grounded)
		{
			other.GetComponent<IEnemy>().TakesDamage(10);
			DestroyProjectile();
		}
		else if (!other.isTrigger && (!Owner || other.gameObject != Owner.gameObject) && other.tag != "Enemy")
		{
			DestroyProjectile();
		}
	}

	private void AddBouncingEffect(GameObject source)
	{
		Vector3 direction = base.transform.position - source.transform.position;
		direction.y = 0f;
		direction.Normalize();
		direction *= 25f;
		direction.y = 12f;
		BouncingEffect bouncingEffect = base.gameObject.AddComponent<BouncingEffect>();
		bouncingEffect.Init(direction, -20f, 0.4f, 0.7f);
	}

	private void DestroyProjectile()
	{
		if (DestroyParticle != null && DestroyParticle != string.Empty)
		{
			Object.Destroy(Object.Instantiate(Resources.Load(DestroyParticle), base.transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject, 2f);
		}
		Object.Destroy(base.gameObject);
	}
}
