using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
	public delegate Vector3 GetDirection(ref bool updatedDirection);

	public bool CanHit = true;

	public bool CanBeHit = true;

	public bool ActivateStateAngry;

	private Collider _sphere;

	private bool _needsOverrideImpactForce;

	private float _overrideImpactForce = 5f;

	private GetDirection _getDirection;

	private void Awake()
	{
		base.gameObject.layer = LayerMask.NameToLayer("PlayerTrigger");
		_sphere = GetComponent<Collider>();
	}

	private void OnTriggerStay(Collider other)
	{
		if (!other.CompareTag("Player") && !other.CompareTag("PlayerBot"))
		{
			return;
		}
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if ((bool)component.DragonPhotonView && !component.DragonPhotonView.isMine)
		{
			return;
		}
		IEnemy component2 = base.transform.parent.gameObject.GetComponent<IEnemy>();
		if ((bool)component2 && component2.Tier == IEnemy.EnemyTier.TBOSS && _needsOverrideImpactForce)
		{
			component.DragonCollisionController.CollidedWithBoss(base.transform.parent.gameObject, CanHit, CanBeHit, ActivateStateAngry);
		}
		else
		{
			component.DragonCollisionController.CollidedWithEnemy(base.transform.parent.gameObject, CanHit, CanBeHit, ActivateStateAngry);
		}
		if (!_needsOverrideImpactForce || component.GetLifePlayer().Dead)
		{
			return;
		}
		Vector3 force = component.transform.position - base.transform.position;
		if (_getDirection != null)
		{
			bool updatedDirection = false;
			Vector3 vector = _getDirection(ref updatedDirection);
			if (updatedDirection)
			{
				force = vector;
			}
		}
		force.y = 0f;
		force.Normalize();
		force *= _overrideImpactForce;
		force.y = 1f;
		component.DragonMovementController.OverrideImpactForce(force);
	}

	public void SetGetDirectionCallback(GetDirection directionCallback)
	{
		_getDirection = directionCallback;
	}

	public void ReleaseGetDirectionCallback()
	{
		_getDirection = null;
	}

	public void SetOverrideImpactForce(float overrideImpactForce)
	{
		_needsOverrideImpactForce = true;
		_overrideImpactForce = overrideImpactForce;
	}

	public void EnableHit(bool enable)
	{
		CanHit = enable;
		_sphere.enabled = enable;
	}

	public void EnableBeHit(bool enable)
	{
		CanBeHit = enable;
		_sphere.enabled = enable;
	}

	private void OnDrawGizmosSelected()
	{
	}
}
