using UnityEngine;

public class MobilePlatform : MonoBehaviour
{
	public enum typeDirection
	{
		Forward = 0,
		Right = 1,
		Up = 2
	}

	public typeDirection directionType;

	public float movement = 5f;

	public float time = 3f;

	private GameObject _player;

	private bool _firstEnter = true;

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
		Vector3 direction = getDirection();
		iTween.MoveTo(base.gameObject, iTween.Hash("position", direction * movement + base.transform.position, "time", time, "delay", 3f, "looptype", "pingPong", "easetype", "easeInOutQuart"));
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && _firstEnter)
		{
			_firstEnter = false;
			_player.transform.parent = base.transform;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((bool)_player.transform.parent)
		{
			_firstEnter = true;
			_player.transform.parent = null;
		}
	}

	private Vector3 getDirection()
	{
		Vector3 result = Vector3.zero;
		switch (directionType)
		{
		case typeDirection.Forward:
			result = base.transform.forward;
			break;
		case typeDirection.Right:
			result = base.transform.right;
			break;
		case typeDirection.Up:
			result = base.transform.up;
			break;
		}
		return result;
	}
}
