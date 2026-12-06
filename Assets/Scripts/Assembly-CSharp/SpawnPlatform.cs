using System.Collections;
using UnityEngine;

public class SpawnPlatform : ActivationItem
{
	public float timeSpawn = 2f;

	public float timeMovement = 2f;

	public GameObject platformSpawn;

	private void Start()
	{
		if (!HaveTriggerAsigned)
		{
			StartCoroutine(OnSpawnPlatform());
		}
	}

	private IEnumerator OnSpawnPlatform()
	{
		yield return new WaitForSeconds(timeSpawn);
		GameObject instanciatePlatform = Object.Instantiate(platformSpawn, base.transform.position, base.transform.rotation) as GameObject;
		PlatformDynamic platform = instanciatePlatform.GetComponentInChildren<PlatformDynamic>();
		platform.parentPath = base.transform;
		platform.DestroyPlatform = true;
		platform.time = timeMovement;
		StartCoroutine(OnSpawnPlatform());
	}

	protected override void OnStartAfterActivation()
	{
		StartCoroutine(OnSpawnPlatform());
	}
}
