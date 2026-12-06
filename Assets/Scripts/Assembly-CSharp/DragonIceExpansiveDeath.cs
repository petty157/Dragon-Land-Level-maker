using System.Collections.Generic;
using UnityEngine;

public class DragonIceExpansiveDeath : MonoBehaviour
{
	public int AttackPower = 10;

	private List<IEnemy> _enemyHits = new List<IEnemy>();

	private void OnEnable()
	{
		_enemyHits.Clear();
	}

	public void OnFlameEnemy(Collider other)
	{
		IEnemy enemy = null;
		enemy = ((!other.GetComponent<EnemyCollision>()) ? other.GetComponent<IEnemy>() : other.transform.parent.GetComponent<IEnemy>());
		if ((bool)enemy && !_enemyHits.Contains(enemy))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, other.transform.position, Quaternion.LookRotation(Vector3.up));
			enemy.TakesDamage(AttackPower);
			enemy.StunEnemy(2f);
			_enemyHits.Add(enemy);
		}
	}

	public void OnFlameBoxes(Collider other)
	{
		if (!other.GetComponentInChildren<Box>().IsHit())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, other.transform.position, Quaternion.LookRotation(Vector3.up));
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	public void OnIceDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICE, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up));
		destroyableElement.OnHit(base.gameObject);
	}
}
