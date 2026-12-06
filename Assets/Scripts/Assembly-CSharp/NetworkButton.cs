using UnityEngine;

public class NetworkButton : MonoBehaviour
{
	private enum TypePressed
	{
		none = 0,
		up = 1,
		down = 2
	}

	private const float maxTimeDown = 0.25f;

	private const float maxDistance = 0.5f;

	public GameObject platformActivate;

	private float _distanceDefault;

	private TypePressed _typePressed;

	private void Start()
	{
		_distanceDefault = base.transform.position.y;
	}

	private void Update()
	{
		checkPositions();
	}

	private void checkPositions()
	{
		switch (_typePressed)
		{
		case TypePressed.down:
			updatePositionButton(true);
			break;
		case TypePressed.up:
			updatePositionButton(false);
			break;
		}
	}

	private void updatePositionButton(bool isDown)
	{
		if (isDown)
		{
			if (_distanceDefault - base.transform.parent.transform.position.y >= 0.5f)
			{
				_typePressed = TypePressed.none;
			}
			else
			{
				base.transform.parent.transform.position -= Vector3.up * Time.deltaTime * 0.5f * 4f;
			}
		}
		else if (_distanceDefault - base.transform.position.y < 0f)
		{
			_typePressed = TypePressed.none;
		}
		else
		{
			base.transform.parent.transform.position += Vector3.up * Time.deltaTime * 0.5f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			_typePressed = TypePressed.down;
			platformActivate.GetComponent<NetworkPlatform>().setPushedButton(NetworkPlatform.TypeMovement.Go);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			platformActivate.GetComponent<NetworkPlatform>().setPushedButton(NetworkPlatform.TypeMovement.ReturnToStart);
			_typePressed = TypePressed.up;
		}
	}
}
