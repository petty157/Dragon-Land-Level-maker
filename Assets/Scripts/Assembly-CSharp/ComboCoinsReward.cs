using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class ComboCoinsReward : MonoBehaviour
{
	private const float kMinCoinDelay = 0.02f;

	private const float kMaxCoinDelay = 0.2f;

	public int Coins = 1;

	private ProxyPlayer _owner;

	private IEnumerator CreateCoinsUpdate(float time)
	{
		yield return new WaitForSeconds(time);
		CreateCoin();
	}

	public void ThrowCoins(ProxyPlayer owner = null)
	{
		_owner = owner;
		for (int i = 0; i < Coins; i++)
		{
			float num = (float)i * 0.05f;
			StartCoroutine(CreateCoinsUpdate(Random.Range(0.02f + num, 0.2f + num)));
		}
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COMBO, base.transform.position);
		}
	}

	private void CreateCoin()
	{
		if (!PhotonNetwork.connected)
		{
			ProxyPlayer targetProxy = ((_owner == null) ? IGameController.IGCInstance.PlayerControllerProxyRef : _owner);
			CherryPrefab.Spawn(base.transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(1.5f, 2f), Random.Range(-1f, 1f)), true, null, targetProxy);
		}
		MasterAudio.PlaySoundAndForget("GPCoinSpawn");
	}
}
