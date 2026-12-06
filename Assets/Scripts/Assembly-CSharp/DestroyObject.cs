using UnityEngine;

public class DestroyObject : MonoBehaviour
{
	public void DestroyParticle()
	{
		Object.Destroy(base.gameObject);
	}
}
