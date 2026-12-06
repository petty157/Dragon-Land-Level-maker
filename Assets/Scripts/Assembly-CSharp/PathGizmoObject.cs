using UnityEngine;

public class PathGizmoObject : MonoBehaviour
{
	private const float kRadius = 0.25f;

	public Color PathColor;

	private void OnDrawGizmos()
	{
		Gizmos.color = PathColor;
		Gizmos.DrawSphere(base.transform.position, 0.25f);
	}
}
