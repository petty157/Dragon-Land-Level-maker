using UnityEngine;

public class BallLightningNetwork : MonoBehaviour
{
	private bool _godMode;

	private bool _firstEnter = true;

	public void destroyBall(float time)
	{
		Object.Destroy(base.gameObject, time);
	}

	public void setGodMode(bool godMode)
	{
		_godMode = godMode;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _firstEnter && !other.GetComponent<LifePlayer>().Dead)
		{
			_firstEnter = false;
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.SetAnimatorTrigger("Hit");
			component.GetCollisionController().HitByEnemyProjectile(component.transform.position - base.transform.position, base.gameObject, 10);
			Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("explosionElectric", ResourcesFolderPathHelper.ENEMY_PARTICLES)), component.transform.position + Vector3.up, Quaternion.identity);
		}
		if (other.tag != "Enemy" && other.gameObject.layer != 10 && !_godMode)
		{
			iTween.Stop(base.gameObject);
			Object.Destroy(base.gameObject);
		}
	}
}
