using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkThunder : NetworkAttackObject
{
	private Vector3 _startPosition;

	private Vector3 _endPosition;

	private float _currentTime;

	private float _totalTime;

	private List<ProxyPlayer> _targets;

	private string _tid_key = "tid_struck_by_lightning";

	private float _timeToStop = 1.5f;

	private void Update()
	{
		if (!(_totalTime > 0f))
		{
			return;
		}
		_currentTime += Time.deltaTime;
		float num = _currentTime / _totalTime;
		Vector3 vector = Vector3.Lerp(_startPosition, _endPosition, num);
		base.transform.LookAt(vector, Vector3.up);
		base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
		base.transform.position = vector;
		if (!(num > 1f))
		{
			return;
		}
		for (int i = 0; i < _targets.Count; i++)
		{
			ProxyPlayer proxyPlayer = _targets[i];
			if (proxyPlayer != null && proxyPlayer.IsValidDragon())
			{
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_STORM, proxyPlayer.GetDragon().transform.position, Quaternion.identity);
				if (proxyPlayer.GetDragon().PowerUpDragonController.IsShielded)
				{
					proxyPlayer.GetDragon().PowerUpDragonController.DisableShieldPowerUp();
				}
				else
				{
					MultiplayerGameController.instance.SlowPlayer(proxyPlayer, _timeToStop);
				}
				if (proxyPlayer == IGameController.IGCInstance.PlayerControllerProxyRef)
				{
					GUIMultiplayerMessages.instance.ShowBadNotification(_tid_key);
					MultiplayerGameController.instance.Hit("Storm");
				}
			}
		}
		if (_targets.Contains(IGameController.IGCInstance.PlayerControllerProxyRef))
		{
			GUIMultiplayerMessages.instance.HideAttackWarning(this);
		}
		MasterAudio.PlaySoundAndForget("MPBoosterStorm");
		Object.Destroy(base.gameObject);
	}

	public void Configure(Vector3 position, List<ProxyPlayer> targetsdest, double serverTime)
	{
		_targets = targetsdest;
		base.transform.position = (_startPosition = position);
		_endPosition = _startPosition + Vector3.up * 20f;
		_currentTime = 0f;
		_totalTime = ((!MultiplayerGameController.instance.IsNetWorkedGame()) ? ((float)serverTime) : ((float)(serverTime - PhotonNetwork.time)));
		base.transform.LookAt(_endPosition, Vector3.up);
		base.transform.rotation = base.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
		if (_targets.Contains(IGameController.IGCInstance.PlayerControllerProxyRef))
		{
			GUIMultiplayerMessages.instance.ShowAttackWarning(this);
		}
	}

	public override string GetIconName()
	{
		return "ic-nb-storm";
	}
}
