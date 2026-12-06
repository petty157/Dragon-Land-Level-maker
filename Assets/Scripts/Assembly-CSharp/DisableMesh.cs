using UnityEngine;

public class DisableMesh : MonoBehaviour
{
	public bool disableCollider = true;

	private void Start()
	{
		if (disableCollider && (bool)base.transform.GetComponent<Collider>())
		{
			base.transform.GetComponent<Collider>().enabled = false;
		}
		if ((bool)base.transform.GetComponent<MeshRenderer>())
		{
			base.transform.GetComponent<MeshRenderer>().enabled = false;
		}
	}
}
