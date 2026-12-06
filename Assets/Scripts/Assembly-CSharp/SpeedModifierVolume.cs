using UnityEngine;

public class SpeedModifierVolume : MonoBehaviour
{
	public float SpeedFactor = 1f;

	[Tooltip("If two Speed Modifier Volumes have the same ID they will just act as the same (They Won't overlap)")]
	public int ModifierId;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.AddSpeedModifier(this);
		}
		else if (other.CompareTag("Enemy"))
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if ((bool)component)
			{
				component.AddSpeedModifier(this);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.RemoveSpeedModifier(this);
		}
		else if (other.CompareTag("Enemy"))
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if ((bool)component)
			{
				component.RemoveSpeedModifier(this);
			}
		}
	}
}
