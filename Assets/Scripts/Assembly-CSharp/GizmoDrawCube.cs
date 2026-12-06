using UnityEngine;

public class GizmoDrawCube : MonoBehaviour
{
	public Color c = new Color(0f, 0f, 1f, 0.5f);

	public float radius = 0.25f;

	private void OnDrawGizmos()
	{
		Gizmos.color = c;
		BoxCollider component = GetComponent<BoxCollider>();
		Vector3 one = Vector3.one;
		Vector3 worldScale = GetWorldScale(base.transform);
		one.x = worldScale.x * ((!(component != null)) ? 1f : component.size.x);
		one.y = worldScale.y * ((!(component != null)) ? 1f : component.size.y);
		one.z = worldScale.z * ((!(component != null)) ? 1f : component.size.z);
		Vector3 vector = Vector3.zero;
		if (component != null)
		{
			vector = base.transform.right * component.center.x + base.transform.up * component.center.y + base.transform.forward * component.center.z;
		}
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(base.transform.position + vector, base.transform.rotation, one);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	private Vector3 GetWorldScale(Transform transfor)
	{
		Vector3 vector = base.transform.localScale;
		Transform parent = base.transform.parent;
		while (parent != null)
		{
			vector = Vector3.Scale(vector, parent.localScale);
			parent = parent.parent;
		}
		return vector;
	}
}
