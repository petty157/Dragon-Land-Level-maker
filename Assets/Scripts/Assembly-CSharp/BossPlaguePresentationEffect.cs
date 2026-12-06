using System.Collections;
using UnityEngine;

public class BossPlaguePresentationEffect : MonoBehaviour
{
	public IEnemy BossPlague;

	public void DisappearBossPlague()
	{
		StartCoroutine(DisappearBossPlagueAfter(0.2f));
	}

	public void ActivateBossPlague()
	{
		BossPlague.GetComponent<AngryShooterBOSSPlagueBehavior>().SetPaused(false);
	}

	private IEnumerator DisappearBossPlagueAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		BossPlague._behaviorController.BlockAllStates = false;
		BossPlague.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		BossPlague.GetComponent<AngryShooterBOSSPlagueBehavior>().SetPaused(true);
	}
}
