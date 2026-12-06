using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkBomb : MonoBehaviour
{
	private const float kExplodeTime = 3f;

	private const float kExplosionTime = 1f;

	private const float kShakeMult = 7f;

	public GameObject BombGameObject;

	public MeshRenderer BombRender;

	private float _explosionRadius = 12f;

	private float _explodeCounter;

	private Vector3 _initialPosition;

	private bool _exploded;

	private List<ProxyPlayer> _targetsHit;

	private string _tid_key = "tid_struck_by_bomb";

	private float _timeToStop = 2f;

	private PhotonView _photonView;

	private void Start()
	{
		_photonView = GetComponent<PhotonView>();
		_initialPosition = base.transform.position;
		_targetsHit = new List<ProxyPlayer>();
		MasterAudio.PlaySound3DAtVector3("MPBoosterBomb", base.transform.position);
	}

	private void Update()
	{
		_explodeCounter += Time.deltaTime;
		if (!_exploded)
		{
			BombRender.material.SetFloat("_MMultiplier", Mathf.Lerp(0f, 5f, _explodeCounter / 3f));
			float max = _explodeCounter / 7f;
			base.transform.position = Vector3.Lerp(_initialPosition, _initialPosition + new Vector3(Random.Range(0f, max), Random.Range(0f, max), Random.Range(0f, max)), _explodeCounter / 3f);
		}
		if (_explodeCounter > 3f && _explodeCounter < 4f)
		{
			if (!_exploded)
			{
				MasterAudio.PlaySound3DAtVector3("MPBoosterMissileExplosion", base.transform.position);
				BombGameObject.gameObject.SetActive(false);
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_BOMB_EXPLOSION_BIG, base.transform.position, base.transform.rotation);
				_exploded = true;
			}
			for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
				if (MultiplayerGameController.instance.IsNetWorkedGame())
				{
					if (proxyPlayer != null && proxyPlayer.IsValidDragon() && !proxyPlayer.GetDragon().GetInputController().IsSlowed() && !_targetsHit.Contains(proxyPlayer) && proxyPlayer.GetDragon().DragonPhotonView.isMine && Vector3.Distance(base.transform.position, proxyPlayer.GetDragon().transform.position) < _explosionRadius)
					{
						if (!proxyPlayer.GetDragon().IsBot)
						{
							GUIMultiplayerMessages.instance.ShowBadNotification(_tid_key);
						}
						MultiplayerGameController.instance.SlowPlayer(proxyPlayer, _timeToStop);
						_targetsHit.Add(proxyPlayer);
					}
				}
				else if (proxyPlayer != null && proxyPlayer.IsValidDragon() && !proxyPlayer.GetDragon().GetInputController().IsSlowed() && !_targetsHit.Contains(proxyPlayer) && Vector3.Distance(base.transform.position, proxyPlayer.GetDragon().transform.position) < _explosionRadius)
				{
					if (!proxyPlayer.GetDragon().IsBot)
					{
						GUIMultiplayerMessages.instance.ShowBadNotification(_tid_key);
					}
					MultiplayerGameController.instance.SlowPlayer(proxyPlayer, _timeToStop);
					_targetsHit.Add(proxyPlayer);
				}
			}
		}
		else
		{
			if (!(_explodeCounter > 4f))
			{
				return;
			}
			if (MultiplayerGameController.instance.IsNetWorkedGame())
			{
				if (_photonView.isMine)
				{
					PhotonNetwork.Destroy(base.gameObject);
				}
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
