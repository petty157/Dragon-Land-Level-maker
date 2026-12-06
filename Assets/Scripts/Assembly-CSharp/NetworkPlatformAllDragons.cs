using Photon;
using UnityEngine;

public class NetworkPlatformAllDragons : Photon.MonoBehaviour
{
	private bool firstDragonInPlatform;

	private bool secondDragonInPlatform;

	private DragonCharacterController[] _dragons;

	private bool activatePlatform;

	private bool finishMovement;

	private Vector3 _finalDistance;

	private float _distance = 26.25f;

	private float _time = 10f;

	private void Start()
	{
		_dragons = Object.FindObjectsOfType<DragonCharacterController>();
	}

	private void Update()
	{
		if (_dragons.Length < 2)
		{
			_dragons = Object.FindObjectsOfType<DragonCharacterController>();
		}
	}

	private void FixedUpdate()
	{
		if (!activatePlatform || finishMovement)
		{
			return;
		}
		if (Vector3.Distance(base.transform.position, _finalDistance) < 0.5f)
		{
			finishMovement = true;
			DragonCharacterController[] dragons = _dragons;
			foreach (DragonCharacterController dragonCharacterController in dragons)
			{
				dragonCharacterController.GetInputController().IgnoreInput = false;
				dragonCharacterController.transform.parent = null;
			}
		}
		else
		{
			base.transform.position += Vector3.up * _distance * Time.fixedDeltaTime * (1f / _time);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !finishMovement)
		{
			if (other.name.Contains("Red"))
			{
				firstDragonInPlatform = true;
			}
			else
			{
				secondDragonInPlatform = true;
			}
		}
	}

	private void LateUpdate()
	{
		if (_dragons.Length == 2 && activatePlatform && !finishMovement)
		{
			int num = 0;
			if (!_dragons[num].name.Contains("Fire"))
			{
				num = 1;
			}
			Vector3 position = _dragons[num].transform.position;
			Vector3 position2 = _dragons[(num + 1) % 2].transform.position;
			if (position.y > position2.y)
			{
				position2.y = position.y;
			}
			else
			{
				position.y = position2.y;
			}
			_dragons[num].transform.position = position;
			_dragons[(num + 1) % 2].transform.position = position2;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			if (other.name.Contains("Red"))
			{
				firstDragonInPlatform = false;
			}
			else
			{
				secondDragonInPlatform = false;
			}
		}
	}

	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			if (firstDragonInPlatform && secondDragonInPlatform && !finishMovement)
			{
				stream.SendNext(true);
			}
			return;
		}
		activatePlatform = (bool)stream.ReceiveNext() && firstDragonInPlatform && secondDragonInPlatform;
		if (activatePlatform)
		{
			_finalDistance = base.transform.position + Vector3.up * _distance;
			GetComponent<PhotonView>().RPC("activatePlatformInClients", PhotonTargets.Others);
			DragonCharacterController[] dragons = _dragons;
			foreach (DragonCharacterController dragonCharacterController in dragons)
			{
				dragonCharacterController.GetInputController().IgnoreInput = true;
				dragonCharacterController.transform.parent = null;
				dragonCharacterController.transform.parent = base.transform;
			}
		}
	}

	[PunRPC]
	private void activatePlatformInClients()
	{
		activatePlatform = true;
		_finalDistance = base.transform.position + Vector3.up * _distance;
		DragonCharacterController[] dragons = _dragons;
		foreach (DragonCharacterController dragonCharacterController in dragons)
		{
			dragonCharacterController.GetInputController().IgnoreInput = true;
			dragonCharacterController.transform.parent = null;
			dragonCharacterController.transform.parent = base.transform;
		}
	}
}
