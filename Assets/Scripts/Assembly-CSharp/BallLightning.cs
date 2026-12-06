using UnityEngine;

public class BallLightning : MonoBehaviour
{
	private bool _firstEnter = true;

	public void destroyBall(float time)
	{
		Object.Destroy(base.gameObject, time);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _firstEnter)
		{
			_firstEnter = false;
			GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>().GetCollisionController()
				.HitByEnemyProjectile(other.transform.position - base.transform.position, base.gameObject, 10);
		}
		if (other.tag != "Enemy" && other.gameObject.layer != 10)
		{
			iTween.Stop(base.gameObject);
			Object.Destroy(base.gameObject);
		}
	}
}
