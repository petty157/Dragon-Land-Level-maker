using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonComboController : MonoBehaviour
{
	private int _comboEnemiesKilled;

	private DragonCharacterController _dragonCharacterController;

	private bool _killEnemy;

	[HideInInspector]
	public int MaxComboDone;

	public bool HaveACombo
	{
		get
		{
			return _comboEnemiesKilled > 1;
		}
	}

	private void Awake()
	{
		_dragonCharacterController = GetComponent<DragonCharacterController>();
	}

	private void Start()
	{
		_comboEnemiesKilled = 0;
	}

	public void CheckBonusCombo()
	{
		if (IGameController.IGCInstance != null && !IGameController.IGCInstance.IsMicroLevel() && !_killEnemy && _comboEnemiesKilled > 0)
		{
			AchievementController.Instance.MakeCombo(_comboEnemiesKilled);
			GetBonusCombo();
		}
	}

	private void GetBonusCombo()
	{
		if (HaveACombo)
		{
			GetComboReward(_comboEnemiesKilled);
			MaxComboDone = Mathf.Max(_comboEnemiesKilled, MaxComboDone);
		}
		_comboEnemiesKilled = 0;
	}

	public void GetComboReward(int comboPoints)
	{
		GUIManager.instance.ShowCombo(comboPoints);
		IGameController.IGCInstance.ComboRewards.transform.position = _dragonCharacterController.transform.position + Vector3.up * 2.5f;
		IGameController.IGCInstance.ComboRewards.Coins = comboPoints * 2 - 1;
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(_dragonCharacterController);
		IGameController.IGCInstance.ComboRewards.ThrowCoins(proxyPlayer);
		MasterAudio.PlaySoundAndForget("GPCombo");
	}

	public void EggDestroyed()
	{
		IncreaseCombo();
	}

	public void IncreaseCombo()
	{
		if (_killEnemy)
		{
			StopCoroutine(OnKillEnemy());
		}
		_comboEnemiesKilled++;
		StartCoroutine(OnKillEnemy());
	}

	private IEnumerator OnKillEnemy()
	{
		_killEnemy = true;
		yield return new WaitForSeconds(0.5f);
		_killEnemy = false;
	}
}
