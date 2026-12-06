using UnityEngine;

public class GizmoDrawPolygon : GizmoDraw
{
	private const int kCicle = 5;

	private void OnDrawGizmosSelected()
	{
		float num = 360f / (float)numPoints;
		float num2 = ((numPoints % 2 != 0) ? 0f : (num / 2f));
		for (int i = 0; i < numPoints; i++)
		{
			Vector3 forward = base.transform.forward;
			forward = Quaternion.Euler(Vector3.up * (num * (float)i + num2)) * forward;
			Vector3 center = base.transform.position + distance * forward;
			Gizmos.DrawSphere(center, 0.1f);
		}
	}
}
