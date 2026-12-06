using UnityEngine;

public class CameraTeleportGizmoCamera : MonoBehaviour
{
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.black;
		Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, Vector3.one);
		Gizmos.DrawFrustum(base.transform.position, Camera.main.fieldOfView, Camera.main.farClipPlane, Camera.main.nearClipPlane, Camera.main.aspect);
	}
}
