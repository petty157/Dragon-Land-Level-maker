using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.magenta;
		Gizmos.DrawCube(base.transform.position, Vector3.one);
	}
}
