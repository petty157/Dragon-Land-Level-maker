using UnityEngine;

public class PlatformDynamicParameters : MonoBehaviour
{
	public bool HaveTriggerAsigner;

	public float time = 2f;

	public Transform ParentPath;

	public bool PlayerCanPositioned = true;

	public bool DestroyPlatform;

	public float WaitingTime = 1f;

	public bool FirstTime;

	public float InitialDelay;

	private void OnDrawGizmos()
	{
		PlatformDynamic componentInChildren = base.transform.GetComponentInChildren<PlatformDynamic>();
		if ((bool)componentInChildren && ParentPath != null)
		{
			componentInChildren.parentPath = ParentPath;
		}
	}
}
