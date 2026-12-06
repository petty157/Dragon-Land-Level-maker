using UnityEngine;

public class PlatformDynamicRadialParameters : MonoBehaviour
{
	public bool HaveTriggerAsigned;

	public float time = 2f;

	public Transform ParentPath;

	public bool PlayerCanPositioned = true;

	public bool UpOrForward = true;

	public float Radius = 3f;

	public float StartDegrees;

	public float Speed = 0.75f;

	private void OnDrawGizmos()
	{
		PlatformDynamicRadial componentInChildren = base.transform.GetComponentInChildren<PlatformDynamicRadial>();
		if ((bool)componentInChildren && ParentPath != null)
		{
			componentInChildren.parentPath = ParentPath;
		}
	}
}
