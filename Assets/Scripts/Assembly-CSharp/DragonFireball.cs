using System.Collections.Generic;
using UnityEngine;

public class DragonFireball : MonoBehaviour
{
	public int AttackPower = 10;

	private List<GameObject> _enemyDeaths = new List<GameObject>();

	private void OnEnable()
	{
		_enemyDeaths.Clear();
	}

	public void OnFlameEnemy(Collider other)
	{
		IEnemy enemy = null;
		enemy = ((!other.GetComponent<EnemyCollision>()) ? other.GetComponent<IEnemy>() : other.transform.parent.GetComponent<IEnemy>());
		if (enemy != null && enemy.GetEnemyType() != EnemyType.KICKING_BOMB && !_enemyDeaths.Contains(enemy.gameObject))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.LookRotation(Vector3.up), other.transform);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME_BIG, other.transform.position - Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
			enemy.TakesDamage(AttackPower);
			enemy.StunEnemy(1f);
			_enemyDeaths.Add(other.gameObject);
		}
	}

	public void OnFlameBoxes(Collider other)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.LookRotation(Vector3.up), other.transform);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME_BIG, other.transform.position - Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
		if ((bool)other.GetComponentInChildren<Box>())
		{
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	public void OnFlameDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up), destroyableElement.transform);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME_BIG, destroyableElement.transform.position - Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up));
		destroyableElement.OnHit(base.gameObject);
	}
}
