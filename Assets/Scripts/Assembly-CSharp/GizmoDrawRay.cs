using UnityEngine;

public class GizmoDrawRay : MonoBehaviour
{
	private void OnDrawGizmos()
	{
		if (base.transform.childCount >= 2)
		{
			PrototypeHelper.DrawGizmos(base.transform);
		}
	}
}
