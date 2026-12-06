using System.Collections;
using UnityEngine;

public class EnemyElectrictAttackTrigger : MonoBehaviour
{
	private bool _dead;

	public int life = 2;

	public int damage = 10;

	public bool Dead
	{
		get
		{
			return _dead;
		}
		set
		{
			_dead = value;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !_dead)
		{
			onDeathByJumpOver(other);
		}
	}

	private void onHitSomething(Collider other)
	{
		if (!_dead && other.gameObject.tag == "Player")
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, other.gameObject, damage);
		}
	}

	public void onFireBallHit()
	{
		if (life == 0)
		{
			_dead = true;
			StartCoroutine(deathTrigger(true));
		}
		else
		{
			StartCoroutine(deathTrigger(false));
		}
	}

	public void onDeathByJumpOver(Collider other)
	{
		if (_dead || !(other.gameObject.tag == "Player"))
		{
			return;
		}
		Vector3 normalized = (other.transform.position - base.transform.parent.transform.position).normalized;
		float num = Vector2.Angle(new Vector2(normalized.y, normalized.z), new Vector2(base.transform.parent.transform.forward.y, base.transform.parent.transform.forward.z));
		if (num > 90f)
		{
			num = Vector2.Angle(new Vector2(normalized.y, normalized.z), new Vector2(0f - base.transform.parent.transform.forward.y, 0f - base.transform.parent.transform.forward.z));
		}
		float num2 = other.transform.position.y - base.transform.parent.transform.position.y;
		if (num < 35f && num2 < 0.5f)
		{
			onHitSomething(other);
			return;
		}
		life--;
		other.GetComponent<DragonCharacterController>().GetCollisionController().HitEnemy(null);
		if (life == 0)
		{
			_dead = true;
			StartCoroutine(deathTrigger(true));
		}
		else
		{
			StartCoroutine(deathTrigger(false));
		}
	}

	private IEnumerator deathTrigger(bool isDeath)
	{
		if (isDeath)
		{
			base.transform.parent.GetComponent<Animator>().SetTrigger("Death");
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f);
			yield return new WaitForSeconds(1f);
			GameObject parti = ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("dust", ResourcesFolderPathHelper.ENEMY_PARTICLES)) as GameObject;
			Object.Destroy(Object.Instantiate(parti, base.transform.position, parti.transform.rotation), 3f);
			GameObject coin = CherryPrefab.Spawn(base.transform.parent.position + Vector3.up / 3f, false, null);
			ChestItemThrowPhysics citp = coin.gameObject.AddComponent<ChestItemThrowPhysics>();
			citp.RewardRadius = 1f;
			Object.Destroy(base.transform.parent.gameObject);
		}
		else
		{
			base.transform.parent.GetComponent<Animator>().SetTrigger("Hurt");
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f);
		}
		yield return new WaitForSeconds(0f);
	}
}
