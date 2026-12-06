using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkSpikeBall : MonoBehaviour
{
	private bool _exploded;

	private string _tid_key = "tid_struck_by_spikeball";

	private float _timeToStop = 1.5f;

	private ProxyPlayer _pP;

	private DragonCharacterController _dragon;

	private PhotonView _photonView;

	private void Start()
	{
		_photonView = GetComponent<PhotonView>();
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterSpikeBall", base.transform.position);
	}

	[PunRPC]
	private void Explode()
	{
		if (_exploded)
		{
			return;
		}
		_exploded = true;
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up));
		if (!(base.gameObject != null))
		{
			return;
		}
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			if (_photonView != null && _photonView.isMine)
			{
				PhotonNetwork.Destroy(base.gameObject);
			}
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.tag.Contains("Player"))
		{
			return;
		}
		_dragon = other.GetComponent<DragonCharacterController>();
		_pP = IGameController.IGCInstance.GetProxyPlayer(_dragon);
		if (!(_dragon != null) || _pP == null || !(MultiplayerGameController.instance != null))
		{
			return;
		}
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			if (_pP.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
			{
				if (GUIMultiplayerMessages.instance != null && !_dragon.IsBot)
				{
					GUIMultiplayerMessages.instance.ShowBadNotification(_tid_key);
				}
				MultiplayerGameController.instance.SlowPlayer(_pP, _timeToStop);
				_photonView.RPC("Explode", PhotonTargets.All, null);
			}
		}
		else
		{
			if (GUIMultiplayerMessages.instance != null && !_dragon.IsBot)
			{
				GUIMultiplayerMessages.instance.ShowBadNotification(_tid_key);
			}
			MultiplayerGameController.instance.SlowPlayer(_pP, _timeToStop);
			Explode();
		}
	}
}
