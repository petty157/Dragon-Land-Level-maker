using UnityEngine;

public class MiniMapCamera : MonoBehaviour
{
	private GameObject _player;

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
	}

	public void attachPlayer()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
		base.transform.parent = _player.transform;
		base.transform.localPosition = Vector3.zero + Vector3.up * 40f;
		base.transform.localRotation = Quaternion.Euler(Vector3.right * 90f);
		base.transform.parent = null;
	}

	private void Update()
	{
		Vector3 position = base.transform.position;
		position.x = _player.transform.position.x;
		position.z = _player.transform.position.z;
		base.transform.position = position;
	}
}
