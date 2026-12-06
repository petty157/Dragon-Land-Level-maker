using Photon;
using UnityEngine;

public class NetworkEnemy : Photon.MonoBehaviour
{
	private PhotonView _photonView;

	private IEnemy _iEnemy;

	private RoamBehavior _roamBehavior;

	private void Start()
	{
		_photonView = GetComponent<PhotonView>();
	}

	private void OnEnable()
	{
		_iEnemy = GetComponent<IEnemy>();
		_iEnemy.EventDeath += OnDeath;
		_roamBehavior = GetComponent<RoamBehavior>();
		if ((bool)_roamBehavior && PhotonNetwork.isMasterClient)
		{
			_roamBehavior.EventNewRandomPos += OnNewRoamPosition;
		}
	}

	public void OnDeath(object sender, HitInfo info)
	{
		Debug.Log("Calling Death");
		_iEnemy.EventDeath -= OnDeath;
		_photonView.RPC("InstantDeath", PhotonTargets.Others);
	}

	public void OnNewRoamPosition(object sender, RoamRandomPos pos)
	{
		_photonView.RPC("NewRoamPosition", PhotonTargets.Others, pos.Position);
	}

	[PunRPC]
	private void InstantDeath()
	{
		Debug.Log("Recieving Death");
		_iEnemy.EventDeath -= OnDeath;
		_iEnemy.InstantDeath();
	}

	[PunRPC]
	private void NewRoamPosition(Vector3 newPos)
	{
		_roamBehavior.SetRoamPointToFollow(newPos);
	}

	private void OnDisable()
	{
		_iEnemy.EventDeath -= OnDeath;
		if ((bool)_roamBehavior && PhotonNetwork.isMasterClient)
		{
			_roamBehavior.EventNewRandomPos -= OnNewRoamPosition;
		}
	}
}
