using UnityEngine;

public class SpikeStickTrigger : MonoBehaviour
{
	private const int kDamage = 20;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && !other.GetComponent<DragonCharacterController>().GetLifePlayer().Dead && !other.GetComponent<DragonCharacterController>().GetCollisionController().IsInmune)
		{
			Vector3 vector = base.transform.position - IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
			vector.x = 0f;
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(-vector.normalized, 20, "SpikeStickTrigger");
		}
		else if (other.tag == "Enemy" && (bool)other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().TakesDamage(20);
		}
	}
}
