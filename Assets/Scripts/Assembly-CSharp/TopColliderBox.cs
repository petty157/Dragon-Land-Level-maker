using UnityEngine;

public class TopColliderBox : MonoBehaviour
{
	public BoxCollider _collider;

	public Box box;

	private CharacterController _character;

	private Vector3 _lastPosition;

	private bool _isOnBox;

	private void FixedUpdate()
	{
		_collider.enabled = box.CanMoveOver();
		if (_isOnBox)
		{
			Vector3 position = base.transform.parent.GetComponent<Rigidbody>().position;
			_character.Move(position - _lastPosition);
			_lastPosition = position;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (box.CanMoveOver() && !_isOnBox && other.CompareTag("Player"))
		{
			_isOnBox = true;
			_character = other.GetComponent<CharacterController>();
			_lastPosition = base.transform.parent.GetComponent<Rigidbody>().position;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (box.CanMoveOver() && _isOnBox && other.CompareTag("Player"))
		{
			_isOnBox = false;
			_character = null;
		}
	}
}
