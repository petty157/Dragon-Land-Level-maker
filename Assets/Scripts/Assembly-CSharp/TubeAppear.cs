using System.Collections;
using UnityEngine;

public class TubeAppear : MonoBehaviour
{
	public GameObject Tube;

	private bool _isEntry;

	private bool _applyForce;

	private Vector3 _movement;

	private Vector3 _desired;

	private ProxyPlayer _player;

	private void Update()
	{
		if (_applyForce)
		{
			_movement = Vector3.Lerp(_movement, _desired, 0.1f);
			_player.GetDragon().GetComponent<CharacterController>().Move(_movement * Time.deltaTime);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !_isEntry)
		{
			_isEntry = true;
			_player = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			_player.GetDragon().GetInputController().IgnoreInput = true;
			StartCoroutine(AppearInTube());
		}
	}

	public void AppearTube()
	{
		_player.GetDragon().SetAnimatorTrigger("Jump");
		_applyForce = true;
	}

	private IEnumerator AppearInTube()
	{
		yield return new WaitForSeconds(1f);
		Tube.GetComponent<BoxCollider>().enabled = false;
		_player.GetDragon().transform.position = Tube.transform.position;
		yield return new WaitForSeconds(1f);
		_player.GetDragon().transform.position = Tube.transform.position;
		AppearTube();
		_movement = base.transform.forward * 10f + Vector3.up * 10f;
		_desired = _movement;
		_isEntry = false;
		_player.GetDragon().GetInputController().IgnoreInput = false;
		yield return new WaitForSeconds(1f);
		Tube.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		_applyForce = false;
	}
}
