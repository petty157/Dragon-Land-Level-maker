using UnityEngine;

public class ParticleSpeedDragon : MonoBehaviour
{
	[HideInInspector]
	public ProxyPlayer Dragon;

	[HideInInspector]
	public bool ForceMaxVelocity;

	private void Update()
	{
		if (Dragon != null && !ForceMaxVelocity)
		{
			Vector3 movementVector = Dragon.GetDragon().DragonMovementController.GetMovementVector();
			CheckMaxVelocity(new Vector2(movementVector.x, movementVector.z).magnitude);
		}
		else if (Dragon != null)
		{
			ForceMaxParticleVelocity();
		}
	}

	public void ForceMaxParticleVelocity()
	{
		Color startColor = GetComponent<ParticleSystem>().startColor;
		startColor.a = 1f;
		GetComponent<ParticleSystem>().startColor = startColor;
	}

	public void CheckMaxVelocity(float perctMovementMax)
	{
		Color startColor = GetComponent<ParticleSystem>().startColor;
		if ((double)perctMovementMax <= 0.94)
		{
			startColor.a = 0f;
		}
		else
		{
			startColor.a = Mathf.Lerp(startColor.a, Mathf.Min(perctMovementMax, 1f), 0.1f);
		}
		GetComponent<ParticleSystem>().startColor = startColor;
	}
}
