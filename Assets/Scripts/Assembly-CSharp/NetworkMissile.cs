using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkMissile : NetworkAttackObject
{
	private Vector3 startPosition;

	private Vector3 endPosition;

	private float currentTime;

	private float totalTime;

	private ProxyPlayer _target;

	private string _tid_key = "tid_struck_by_missile";

	private float _timeToStop = 1.5f;

	private void Start()
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterMissileLaunch", base.transform.position);
	}

	private void Update()
	{
		if (!(totalTime > 0f))
		{
			return;
		}
		currentTime += Time.deltaTime;
		float num = currentTime / totalTime;
		if (_target != null && _target.IsValidDragon())
		{
			endPosition = _target.GetDragon().transform.position;
		}
		Vector3 vector = Vector3.Lerp(startPosition, endPosition, num) + Mathf.Sin((float)Math.PI * num) * Vector3.up * 10f;
		base.transform.LookAt(vector, Vector3.up);
		base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
		base.transform.position = vector;
		if (!(num > 1f))
		{
			return;
		}
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up));
		if (_target != null && _target.IsValidDragon())
		{
			if (_target.GetDragon().PowerUpDragonController.IsShielded)
			{
				_target.GetDragon().PowerUpDragonController.DisableShieldPowerUp();
			}
			else if (MultiplayerGameController.instance != null)
			{
				MultiplayerGameController.instance.SlowPlayer(_target, _timeToStop);
			}
			if (_target == IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				GUIMultiplayerMessages.instance.ShowBadNotification(_tid_key);
				MultiplayerGameController.instance.Hit("Missile");
			}
			if (_target == IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				GUIMultiplayerMessages.instance.HideAttackWarning(this);
			}
		}
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterMissileExplosion", base.transform.position);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Configure(Vector3 position, ProxyPlayer target, double serverTime)
	{
		_target = target;
		Vector3 position2 = _target.GetDragon().transform.position;
		base.transform.position = (startPosition = position);
		endPosition = position2;
		currentTime = 0f;
		totalTime = ((!MultiplayerGameController.instance.IsNetWorkedGame()) ? ((float)serverTime) : ((float)(serverTime - PhotonNetwork.time)));
		base.transform.LookAt(position2, Vector3.up);
		base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
		if (_target == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			GUIMultiplayerMessages.instance.ShowAttackWarning(this);
		}
	}

	public override string GetIconName()
	{
		return "ic-nb-misile";
	}
}
