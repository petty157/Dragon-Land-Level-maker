using System.Collections.Generic;
using UnityEngine;

public class BandConveyor : MonoBehaviour
{
	public float UnitsPerSecond = 3f;

	private List<ProxyPlayer> _playerList = new List<ProxyPlayer>();

	private List<RoamBehavior> _enemyList = new List<RoamBehavior>();

	private Renderer[] _rendererList;

	private void Start()
	{
		ModifyMaterialBand(base.transform.parent);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			if (!_playerList.Contains(proxyPlayer))
			{
				_playerList.Add(proxyPlayer);
			}
		}
		else
		{
			if (!(other.tag == "Enemy"))
			{
				return;
			}
			RoamBehavior component = other.GetComponent<RoamBehavior>();
			if (component != null)
			{
				IEnemy component2 = other.GetComponent<IEnemy>();
				if (component2 != null)
				{
					component2.EventBeforeDestroyEnemy += OnEnemyBeforeDestroy;
				}
				if (!_enemyList.Contains(component))
				{
					_enemyList.Add(component);
				}
			}
		}
	}

	public void OnEnemyBeforeDestroy(object sender, BeforeDestroy info)
	{
		RoamBehavior component = info._enemy.GetComponent<RoamBehavior>();
		if (component != null && _enemyList.Contains(component))
		{
			_enemyList.Remove(component);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			if (_playerList.Contains(proxyPlayer))
			{
				_playerList.Remove(proxyPlayer);
			}
		}
		else if (other.tag == "Enemy")
		{
			RoamBehavior component = other.GetComponent<RoamBehavior>();
			if (component != null && _enemyList.Contains(component))
			{
				_enemyList.Remove(component);
			}
		}
	}

	private void FixedUpdate()
	{
		if (!(IGameController.IGCInstance != null) || !IGameController.IGCInstance.LevelStarted || IGameController.IGCInstance.LevelEnded)
		{
			return;
		}
		for (int i = 0; i < _playerList.Count; i++)
		{
			if (_playerList[i] != null && _playerList[i].GetDragon() != null && _playerList[i].GetDragon().GetComponent<CharacterController>() != null)
			{
				_playerList[i].GetDragon().GetComponent<CharacterController>().Move(base.transform.forward * UnitsPerSecond * Time.deltaTime);
			}
		}
		for (int j = 0; j < _enemyList.Count; j++)
		{
			if (_enemyList[j] != null)
			{
				_enemyList[j].GetComponent<Rigidbody>().MovePosition(_enemyList[j].GetComponent<Rigidbody>().position + base.transform.forward * UnitsPerSecond * Time.deltaTime);
			}
		}
	}

	private void ModifyMaterialBand(Transform parent)
	{
		_rendererList = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < _rendererList.Length; i++)
		{
			if ((bool)_rendererList[i].sharedMaterial)
			{
				Material sharedMaterial = new Material(_rendererList[i].sharedMaterial);
				_rendererList[i].sharedMaterial = sharedMaterial;
				ScrollingUVFixedUpdate component = _rendererList[i].GetComponent<ScrollingUVFixedUpdate>();
				if (component != null)
				{
					component.multiplier = UnitsPerSecond;
				}
			}
		}
	}
}
