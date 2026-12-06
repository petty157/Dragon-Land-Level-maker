using UnityEngine;

public class NetworkPlatform : MonoBehaviour
{
	public enum TypeMovement
	{
		None = 0,
		Go = 1,
		Wait = 2,
		Return = 3,
		ReturnToStart = 4
	}

	public Vector3 distance;

	public float time;

	public bool activateAutomatically;

	private float _deltaTime;

	private DragonCharacterController _dCC;

	private Vector3 _finalDistance;

	private Vector3 _startPosition;

	private TypeMovement _movement;

	private TypeMovement _previousMovement;

	private void Start()
	{
		_startPosition = Vector3.one * -1f;
	}

	public void setPushedButton(TypeMovement mov)
	{
		_movement = mov;
		if (_startPosition.x == -1f)
		{
			_startPosition = base.transform.position;
			_finalDistance = base.transform.position + distance * base.transform.right.x;
		}
	}

	private void FixedUpdate()
	{
		float num = Vector3.Distance(base.transform.position, _finalDistance);
		if (_movement == TypeMovement.None)
		{
			return;
		}
		if (_movement == TypeMovement.Go)
		{
			if (num < 0.3f)
			{
				_previousMovement = _movement;
				_movement = TypeMovement.Wait;
			}
			else
			{
				base.transform.position += distance * base.transform.right.x * Time.fixedDeltaTime * (1f / time);
			}
		}
		else if (_movement == TypeMovement.Wait)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime > 2f)
			{
				_deltaTime = 0f;
				if (_previousMovement == TypeMovement.Go)
				{
					_movement = TypeMovement.Return;
				}
				else
				{
					_movement = TypeMovement.Go;
				}
			}
		}
		else if (_movement == TypeMovement.ReturnToStart)
		{
			num = Vector3.Distance(base.transform.position, _startPosition);
			if (num < 0.3f)
			{
				_movement = TypeMovement.None;
			}
			else
			{
				base.transform.position -= distance * base.transform.right.x * Time.fixedDeltaTime * (1f / time);
			}
		}
		else
		{
			num = Vector3.Distance(base.transform.position, _startPosition);
			if (num < 0.3f)
			{
				_previousMovement = _movement;
				_movement = TypeMovement.Wait;
			}
			else
			{
				base.transform.position -= distance * base.transform.right.x * Time.fixedDeltaTime * (1f / time);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			_dCC = other.GetComponent<DragonCharacterController>();
			_dCC.transform.parent = base.transform;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			_dCC.transform.parent = null;
		}
	}
}
