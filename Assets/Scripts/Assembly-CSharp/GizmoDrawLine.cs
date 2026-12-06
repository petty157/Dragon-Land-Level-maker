using UnityEngine;

public class GizmoDrawLine : GizmoDraw
{
	private void OnDrawGizmosSelected()
	{
		Vector3 zero = Vector3.zero;
		Gizmos.DrawSphere(base.transform.position + zero, 0.1f);
		for (int i = 1; i < numPoints; i++)
		{
			Vector3 center = base.transform.position + (float)i / (float)numPoints * distance * base.transform.forward;
			Gizmos.DrawSphere(center, 0.1f);
		}
	}
}
