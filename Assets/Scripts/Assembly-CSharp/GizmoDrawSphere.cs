using UnityEngine;

public class GizmoDrawSphere : MonoBehaviour
{
	public Color c = Color.blue;

	public float radius = 0.25f;

	private void OnDrawGizmos()
	{
		Gizmos.color = c;
		Gizmos.DrawSphere(base.transform.position, radius);
	}
}
