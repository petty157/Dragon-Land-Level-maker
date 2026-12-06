using UnityEngine;

public class PathGizmos : MonoBehaviour
{
	public float TimeToDraw = 0.2f;

	private float counter;

	private int _objectCounter;

	private Vector3 _lastDrawPos = Vector3.zero;

	private GameObject parent;

	private Color PathColor;

	private void Start()
	{
		parent = new GameObject();
		parent.name = "Dragon Path";
		parent.transform.position = Vector3.zero;
		PathColor = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
	}

	private void FixedUpdate()
	{
		if (Vector3.Distance(_lastDrawPos, base.transform.position) > 2f)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.position = base.transform.position + Vector3.up * 1f;
			gameObject.AddComponent<PathGizmoObject>();
			gameObject.transform.parent = parent.transform;
			gameObject.name = "PathPoint_" + _objectCounter;
			gameObject.GetComponent<PathGizmoObject>().PathColor = PathColor;
			_objectCounter++;
			counter -= TimeToDraw;
			_lastDrawPos = gameObject.transform.position;
		}
	}
}
