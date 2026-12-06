using UnityEngine;

public class InvisibleShader : MonoBehaviour
{
	private void Start()
	{
		Renderer component = base.transform.GetComponent<Renderer>();
		if ((bool)component)
		{
			base.transform.GetComponent<Renderer>().enabled = false;
			return;
		}
		MeshRenderer componentInChildren = base.transform.GetComponentInChildren<MeshRenderer>();
		if ((bool)componentInChildren)
		{
			componentInChildren.enabled = false;
		}
	}

	private void OnDrawGizmos()
	{
		if ((bool)base.transform.GetComponent<Renderer>())
		{
			if (!base.transform.GetComponent<Renderer>().sharedMaterial.name.Contains("invisible"))
			{
				base.transform.GetComponent<Renderer>().sharedMaterial = Resources.Load("Default_invisible") as Material;
			}
			return;
		}
		MeshRenderer componentInChildren = base.transform.GetComponentInChildren<MeshRenderer>();
		if ((bool)componentInChildren && !componentInChildren.sharedMaterial.name.Contains("invisible"))
		{
			componentInChildren.sharedMaterial = Resources.Load("Default_invisible") as Material;
		}
	}
}
