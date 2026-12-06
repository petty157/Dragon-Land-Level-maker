using System.Collections.Generic;
using UnityEngine;

public class DragonDarkBreath : MonoBehaviour
{
	public int AttackPower = 10;

	private List<IEnemy> _enemyDeaths = new List<IEnemy>();

	private void OnEnable()
	{
		_enemyDeaths.Clear();
	}

	public void OnFlameEnemy(Collider other)
	{
		IEnemy enemy = null;
		enemy = ((!other.GetComponent<EnemyCollision>()) ? other.GetComponent<IEnemy>() : other.transform.parent.GetComponent<IEnemy>());
		if ((bool)enemy && !_enemyDeaths.Contains(enemy))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK, other.transform.position, Quaternion.LookRotation(Vector3.up));
			enemy.TakesDamage(AttackPower);
			enemy.StunEnemy(2f);
			_enemyDeaths.Add(enemy);
		}
	}

	public void OnFlameBoxes(Collider other)
	{
		if (!other.GetComponentInChildren<Box>().IsHit())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK, other.transform.position, Quaternion.LookRotation(Vector3.up));
			other.GetComponentInChildren<Box>().OnHitPlayer(false);
		}
	}

	public void OnDarkDestroyableElement(DestroyableObject destroyableElement)
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK, destroyableElement.transform.position, Quaternion.LookRotation(Vector3.up));
		destroyableElement.OnHit(base.gameObject);
	}
}
