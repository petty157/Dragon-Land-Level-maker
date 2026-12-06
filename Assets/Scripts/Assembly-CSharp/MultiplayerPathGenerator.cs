using UnityEngine;

public class MultiplayerPathGenerator : MonoBehaviour
{
	private BothPath _botPath;

	private BotPathPoint _lastNode;

	private void Start()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = Vector3.zero;
		gameObject.name = "New Bot Path";
		gameObject.transform.parent = base.transform;
		_botPath = gameObject.AddComponent<BothPath>();
	}

	public void AddNode(Vector3 position)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = position;
		gameObject.name = "BotPathPoint";
		gameObject.transform.parent = _botPath.transform;
		BotPathPoint botPathPoint = gameObject.AddComponent<BotPathPoint>();
		if (_lastNode != null)
		{
			_lastNode.NextPoint = botPathPoint;
		}
		else
		{
			botPathPoint.TheFirst = true;
		}
		RaycastHit hitInfo;
		if (Physics.Raycast(position, Vector3.down, out hitInfo, 2f, PhysicsHelper.GetDefaultCollisionLayer()) && !hitInfo.collider.isTrigger)
		{
			gameObject.transform.position = hitInfo.point;
		}
		_lastNode = botPathPoint;
	}
}
