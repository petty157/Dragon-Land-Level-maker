using UnityEngine;

public class RepelZone : MonoBehaviour
{
	public GameObject RepelTo;

	public GameObject DisappearIfNull;

	private void Update()
	{
		if (DisappearIfNull == null)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Vector3 vector = RepelTo.transform.position - other.transform.position;
			vector.y = 0f;
			vector = vector.normalized * 20f;
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.DragonMovementController.AddRepelDirection(vector);
			component.DragonMovementController.SetYSpeed(1f);
			component.DragonMovementController.ResetSpecialAbilities();
			Object.Destroy(Object.Instantiate(Resources.Load("PFX_DiamondSplash"), component.transform.position, Quaternion.LookRotation(Vector3.up)), 2f);
		}
	}
}
