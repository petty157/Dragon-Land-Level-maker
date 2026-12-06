using UnityEngine;

public class ChangePositionReset : MonoBehaviour
{
	public int indexReset;

	private GameObject _mesh;

	private void OnTriggerEnter(Collider other)
	{
	}

	public void CreateMeshRespawnPoints()
	{
		if (!_mesh)
		{
			_mesh = Object.Instantiate(Resources.Load("SphereRespawnPoint")) as GameObject;
			_mesh.transform.parent = base.transform;
			_mesh.transform.localScale = base.transform.GetComponent<SphereCollider>().radius * 2f * Vector3.one;
			_mesh.transform.localPosition = Vector3.zero;
		}
		else
		{
			Object.Destroy(_mesh);
			_mesh = null;
		}
	}
}
