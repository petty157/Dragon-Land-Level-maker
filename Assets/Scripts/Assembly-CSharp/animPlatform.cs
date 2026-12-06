using System.Collections;
using UnityEngine;

public class animPlatform : MonoBehaviour
{
	private bool _firstEnter = true;

	private GameObject _player;

	private void Start()
	{
		_player = GameObject.FindGameObjectWithTag("Player");
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _firstEnter)
		{
			_firstEnter = false;
			_player.GetComponent<Animator>().SetFloat("Speed", 0f);
			_player.transform.parent = base.transform;
			StartCoroutine(activatePlatform());
		}
	}

	private IEnumerator activatePlatform()
	{
		yield return new WaitForSeconds(1f);
		base.transform.parent.GetComponent<Animator>().SetTrigger("movement");
	}

	private void OnRestoreBlocked()
	{
	}
}
