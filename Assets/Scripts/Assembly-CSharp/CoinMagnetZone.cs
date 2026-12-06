using UnityEngine;

public class CoinMagnetZone : MagnetBehavior
{
	private void Start()
	{
		MagnetRadius = GetComponent<SphereCollider>().radius;
	}
}
