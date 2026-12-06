using UnityEngine;

public class ParticleTurbo : MonoBehaviour
{
	[HideInInspector]
	public ProxyPlayer Dragon;

	private Material _cloneMaterial;

	private void Update()
	{
		if (Dragon != null)
		{
			Vector3 movementVector = Dragon.GetDragon().DragonMovementController.GetMovementVector();
			Vector2 vector = new Vector2(movementVector.x, movementVector.z);
			_cloneMaterial = new Material(GetComponentInChildren<MeshRenderer>().sharedMaterial);
			GetComponentInChildren<MeshRenderer>().sharedMaterial = _cloneMaterial;
			CheckMaxVelocity(vector.magnitude);
		}
	}

	public void CheckMaxVelocity(float perctMovementMax)
	{
		Color startColor = GetComponent<ParticleSystem>().startColor;
		startColor.a = Mathf.Min(perctMovementMax, 1f);
		GetComponent<ParticleSystem>().startColor = startColor;
		startColor = _cloneMaterial.color;
		startColor.a = Mathf.Lerp(startColor.a, 0.23529412f * perctMovementMax, 0.1f);
		_cloneMaterial.color = startColor;
	}
}
