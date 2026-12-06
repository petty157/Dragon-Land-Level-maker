using UnityEngine;

public class ItemTemplate : MonoBehaviour
{
	protected delegate void PlaceElement(GameObject goParent, Vector3 v3);

	public GameObject goItem;

	protected void PlaceItem(GameObject goParent, Vector3 v3)
	{
		GameObject gameObject = (GameObject)Object.Instantiate(goItem, v3, goItem.transform.rotation);
		gameObject.transform.parent = goParent.transform;
	}

	protected void PlaceGizmo(GameObject goParent, Vector3 v3)
	{
		Vector3 size = ((!(goItem != null)) ? new Vector3(1f, 1f, 1f) : goItem.GetComponent<Renderer>().bounds.size);
		Gizmos.DrawCube(v3, size);
	}
}
