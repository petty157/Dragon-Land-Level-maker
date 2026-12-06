using System;
using UnityEngine;

public class GizmoDrawCircle : GizmoDraw
{
	private void OnDrawGizmosSelected()
	{
		float num = 0f;
		Gizmos.DrawSphere(base.transform.position + base.transform.right * distance, 0.1f);
		for (int i = 1; i < numPoints; i++)
		{
			float num2 = 360f * ((float)i / (float)numPoints);
			float num3 = distance * Mathf.Cos((float)Math.PI * num / 180f);
			float num4 = distance * Mathf.Sin((float)Math.PI * num / 180f);
			Vector3 position = base.transform.position;
			position += num3 * base.transform.right;
			position += num4 * base.transform.up;
			num3 = distance * Mathf.Cos((float)Math.PI * num2 / 180f);
			num4 = distance * Mathf.Sin((float)Math.PI * num2 / 180f);
			Vector3 position2 = base.transform.position;
			position2 += num3 * base.transform.right;
			position2 += num4 * base.transform.up;
			Gizmos.DrawSphere(position2, 0.1f);
			num = num2;
		}
	}
}
