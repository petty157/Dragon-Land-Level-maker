using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyShooterProjectile : MonoBehaviour
{
	public float ProjectileSpeed = 1f;

	public float LifeTime = 10f;

	public string SoundOnExplode = string.Empty;

	public string DestroyParticle;

	public int AttackDamage = 10;

	private float _timeCounter;

	public IEnemy Owner { get; set; }

	private void FixedUpdate()
	{
		_timeCounter += Time.fixedDeltaTime;
		GetComponent<Rigidbody>().MovePosition(base.transform.position + base.transform.forward * ProjectileSpeed * Time.fixedDeltaTime);
		if (_timeCounter > LifeTime)
		{
			DestroyProjectile();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.isTrigger)
		{
			if (other.tag == "Player" && Owner != null)
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, Owner.gameObject, AttackDamage);
				DestroyProjectile();
			}
			if ((!Owner || other.gameObject != Owner.gameObject) && other.tag != "Enemy")
			{
				DestroyProjectile();
			}
		}
	}

	private void DestroyProjectile()
	{
		if (DestroyParticle != null && DestroyParticle != string.Empty)
		{
			Object.Destroy(Object.Instantiate(Resources.Load(DestroyParticle), base.transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject, 2f);
		}
		if (!string.IsNullOrEmpty(SoundOnExplode))
		{
			MasterAudio.PlaySoundAndForget(SoundOnExplode);
		}
		Object.Destroy(base.gameObject);
	}
}
