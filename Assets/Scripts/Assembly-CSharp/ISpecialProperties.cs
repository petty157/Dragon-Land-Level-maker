using DarkTonic.MasterAudio;
using UnityEngine;

public class ISpecialProperties : MonoBehaviour
{
	protected DragonCharacterController _dcc;

	protected int _attackPower = 10;

	public virtual void Start()
	{
		_dcc = GetComponent<DragonCharacterController>();
		if (_dcc.IsLocalPlayer && UserState.Instance.IsDragonOwned(_dcc.DragonID))
		{
			_attackPower = (int)UserState.Instance.GetDragonOwnedById(_dcc.DragonID).AttackDamage();
		}
	}

	public virtual void SetParticles()
	{
	}

	public virtual bool CanBeHitByEnemy(IEnemy enemy)
	{
		return true;
	}

	public virtual void EnemyHitSpecialAttack(IEnemy enemy)
	{
	}

	public virtual bool CanDestroyObject()
	{
		return false;
	}

	public virtual void PerformSpecialAttack()
	{
	}

	public virtual void ReleaseAttack()
	{
	}

	public virtual void PerformAttackFireball()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			Vector3 position = base.transform.position + (base.transform.up + base.transform.forward) * 0.5f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_SHOT, position, base.transform.rotation);
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL, position, base.transform.rotation, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponent<FireBall>().AttackPower = _attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackCommon");
		}
	}
}
