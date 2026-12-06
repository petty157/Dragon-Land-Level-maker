using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
	public GameObject _enemy;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - _enemy.transform.position, base.gameObject, _enemy.GetComponent<IEnemy>().AttackPower);
		}
	}
}
