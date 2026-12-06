using UnityEngine;

public class ParticleThrower : MonoBehaviour
{
	public UIWidget basePosition;

	public UIWidget destinyPosition;

	public ParticleLifeController particle;

	public int amountParticles = 5;

	private float timePassed;

	private int amountCreated;

	public float timeCreation = 0.2f;

	public float timePreparation = 0.3f;

	public float radius = 0.3f;

	public float timeMove = 0.3f;

	private bool initialized;

	public void Stop()
	{
		initialized = false;
	}

	public void Init()
	{
		timePassed = 0f;
		amountCreated = 0;
		initialized = true;
	}

	private void Update()
	{
		if (initialized)
		{
			timePassed += Time.deltaTime;
			if (amountCreated < amountParticles && timePassed > timeCreation)
			{
				amountCreated++;
				timePassed = 0f;
				GameObject gameObject = Object.Instantiate(particle.gameObject);
				gameObject.transform.parent = destinyPosition.transform.parent;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.position = basePosition.transform.position;
				gameObject.GetComponent<ParticleLifeController>().Init(CalculatePosAroundBase(), destinyPosition.transform.localPosition, timeCreation, timePreparation, timeMove);
			}
		}
	}

	private Vector3 CalculatePosAroundBase()
	{
		Vector3 zero = Vector3.zero;
		zero.x = Random.Range(0f - radius, radius);
		zero.y = Random.Range(0f - radius, radius);
		return zero;
	}

	public void InitDragonStadium(int amount, bool rotating)
	{
		amountParticles = amount;
		for (int i = 0; i < amount; i++)
		{
			GameObject gameObject = Object.Instantiate(particle.gameObject);
			gameObject.transform.parent = destinyPosition.transform.parent;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.position = basePosition.transform.position;
			gameObject.GetComponent<ParticleLifeController>().InitDragonStadiumType(Vector3.zero, destinyPosition.transform.position, timeCreation, timePreparation, timeMove, rotating);
		}
	}
}
