using UnityEngine;

public class ParticleStart : MonoBehaviour
{
	private void Start()
	{
		base.gameObject.GetComponent<ParticleSystem>().Play();
		Object.Destroy(base.gameObject, 4f);
	}
}
