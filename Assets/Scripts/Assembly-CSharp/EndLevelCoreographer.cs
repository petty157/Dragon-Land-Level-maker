using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class EndLevelCoreographer : MonoBehaviour
{
	public GameObject wellDoneParent;

	public GameObject wellDoneLabel;

	public GameObject leftCard;

	public GameObject rightCard;

	public GameObject particleWellDone;

	public GameObject particleExplosion;

	public List<GameObject> rewards;

	public CountController gemsLabel;

	public CountController goldLabel;

	public CountController expLabel;

	public GameObject gold;

	public GameObject gems;

	public ParticleSystem confettiBoom1;

	public ParticleSystem confettiBoom2;

	public ParticleSystem gemBounce;

	public ParticleSystem gemExplosion;

	public ParticleSystem goldBounce;

	public ParticleSystem goldExplosion;

	public ParticleSystem xpParticle;

	public GUILevelWinController levelWinController;

	public UIButton infoButtonSprite;

	private float kWaitAndBounceTime = 0.4f;

	private float kAnimCollectTime = 0.4f;

	private float kWaitAndStopBounce = 0.3f;

	private float kWaitAndExplosion = 0.1f;

	private float kWaitAndContinue = 0.2f;

	private void Reset()
	{
		rightCard.GetComponent<TweenRelativePosition>().SetInfo();
		leftCard.GetComponent<TweenRelativePosition>().SetInfo();
		confettiBoom1.Stop();
		confettiBoom2.Stop();
		wellDoneLabel.GetComponent<TweenPosition>().ResetToBeginning();
		wellDoneLabel.GetComponent<TweenScale>().ResetToBeginning();
		particleExplosion.GetComponent<ParticleSystem>().Stop();
		particleWellDone.GetComponent<ParticleSystem>().Stop();
		leftCard.GetComponent<TweenPosition>().ResetToBeginning();
		rightCard.GetComponent<TweenPosition>().ResetToBeginning();
		infoButtonSprite.isEnabled = false;
		infoButtonSprite.tweenTarget.GetComponent<TweenAlpha>().ResetToBeginning();
		for (int i = 0; i < rewards.Count; i++)
		{
			if (rewards[i] != null)
			{
				rewards[i].GetComponent<TweenScale>().ResetToBeginning();
			}
		}
		goldLabel.GetComponent<ParticleThrower>().Stop();
		gemsLabel.GetComponent<ParticleThrower>().Stop();
		gold.GetComponent<TweenScale>().ResetToBeginning();
		xpParticle.Stop();
		gemBounce.Stop();
		gemExplosion.Stop();
		goldBounce.Stop();
		goldExplosion.Stop();
		StartCoroutine(WaitAndStart());
	}

	private void Awake()
	{
		UIController.Instance.LockBackButton();
		Reset();
	}

	private IEnumerator WaitAndStart()
	{
		confettiBoom1.gameObject.SetActive(true);
		confettiBoom1.Play();
		confettiBoom2.gameObject.SetActive(true);
		confettiBoom2.Play();
		yield return new WaitForSeconds(0.4f);
		OnWellDoneDownAppearFinish();
	}

	public void OnWellDoneDownAppearFinish()
	{
		particleWellDone.SetActive(true);
		wellDoneLabel.GetComponent<TweenScale>().PlayForward();
		particleWellDone.GetComponent<ParticleSystem>().Play();
		OnWellDoneFinish();
	}

	public void OnWellDoneFinish()
	{
		leftCard.GetComponent<TweenRelativePosition>().SetInfo();
		leftCard.GetComponent<TweenPosition>().PlayForward();
		rightCard.GetComponent<TweenRelativePosition>().SetInfo();
		rightCard.GetComponent<TweenPosition>().PlayForward();
		StartCoroutine(WaitAndExplode());
	}

	private IEnumerator WaitAndExplode()
	{
		yield return new WaitForSeconds(0.3f);
		particleExplosion.gameObject.SetActive(true);
		particleExplosion.GetComponent<ParticleSystem>().Play();
	}

	public void OnSidesFinish()
	{
		StartCoroutine(WaitAndPopReward());
	}

	private IEnumerator WaitAndPopReward()
	{
		yield return new WaitForSeconds(0.3f);
		for (int i = 0; i < rewards.Count; i++)
		{
			if (rewards[i] != null)
			{
				rewards[i].GetComponent<TweenScale>().PlayForward();
				yield return new WaitForSeconds(rewards[i].GetComponent<TweenScale>().duration / 2f);
			}
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(levelWinController.Next);
		}
		StartCoroutine(WaitAndCountGems());
	}

	private IEnumerator WaitAndCountGems()
	{
		yield return new WaitForSeconds(0.3f);
		if (this != null && base.gameObject != null)
		{
			StartCountGems();
		}
	}

	private void StartCountGems()
	{
		if (levelWinController == null)
		{
			return;
		}
		int gemsAmount = ((!levelWinController.fake) ? levelWinController._rewardsData.GemsCollected : 5);
		if (gemsAmount > 0)
		{
			MasterAudio.PlaySoundAndForget("EarnGems");
			gemsLabel.Init(gemsAmount, delegate
			{
				gemsLabel.GetComponent<ParticleThrower>().InitDragonStadium(gemsAmount, false);
				gems.GetComponent<TweenScale>().PlayForward();
				StartCoroutine(WaitAndcountMoney());
			});
		}
		else
		{
			StartCountMoney();
		}
	}

	private void StartCountMoney()
	{
		if (!(levelWinController == null))
		{
			MasterAudio.PlaySoundAndForget("EarnCoins");
			int coinAmount = ((!levelWinController.fake) ? EndLevelInfo.Instance.Coins : 130);
			goldLabel.Init(coinAmount, delegate
			{
				goldLabel.GetComponent<ParticleThrower>().InitDragonStadium(coinAmount / 10, true);
				gold.GetComponent<TweenScale>().PlayForward();
				StartCoroutine(WaitAndcountExp());
			});
			levelWinController.ButtonContainer.updateAnchors = UIRect.AnchorUpdate.OnEnable;
		}
	}

	private IEnumerator WaitAndcountMoney()
	{
		yield return new WaitForSeconds(kWaitAndBounceTime);
		gemBounce.gameObject.SetActive(true);
		gemBounce.Play();
		levelWinController.GetGemsCollected(levelWinController._rewardsData, 0f, kAnimCollectTime);
		yield return new WaitForSeconds(kWaitAndStopBounce);
		gemBounce.Stop();
		yield return new WaitForSeconds(kWaitAndExplosion);
		gemBounce.gameObject.SetActive(true);
		gemExplosion.Play();
		yield return new WaitForSeconds(kWaitAndContinue);
		StartCountMoney();
	}

	private IEnumerator WaitAndcountExp()
	{
		yield return new WaitForSeconds(kWaitAndBounceTime);
		goldBounce.gameObject.SetActive(true);
		goldBounce.Play();
		levelWinController.GetCoinsCollected(levelWinController._rewardsData.PlayerCoins, levelWinController._rewardsData.PlayerCoins + levelWinController._rewardsData.TotalCoinsEarned, 0f, kAnimCollectTime);
		yield return new WaitForSeconds(kWaitAndStopBounce);
		goldBounce.Stop();
		yield return new WaitForSeconds(kWaitAndExplosion);
		goldExplosion.gameObject.SetActive(true);
		goldExplosion.Play();
		yield return new WaitForSeconds(kWaitAndContinue);
		StartCountExp();
	}

	private void StartCountExp()
	{
		if (levelWinController == null)
		{
			return;
		}
		if (!UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID).MaxLevel)
		{
			int toValue = ((!levelWinController.fake) ? EndLevelInfo.Instance.GamePlayeExperienceController.GetAllExp() : 230);
			MasterAudio.PlaySoundAndForget("EarnXP");
			expLabel.Init(toValue, delegate
			{
				StartCoroutine(WaitAndStopXPParticles());
				infoButtonSprite.tweenTarget.GetComponent<TweenAlpha>().PlayForward();
				EndAlfaButtonInfo();
			});
		}
		else
		{
			levelWinController.XpAnimation();
			infoButtonSprite.tweenTarget.GetComponent<TweenAlpha>().PlayForward();
			EndAlfaButtonInfo();
		}
	}

	private IEnumerator WaitAndStopXPParticles()
	{
		xpParticle.Play();
		yield return new WaitForSeconds(0.3f);
		xpParticle.Stop();
		levelWinController.XpAnimation();
	}

	private void EndAlfaButtonInfo()
	{
		infoButtonSprite.GetComponent<UIButton>().isEnabled = true;
	}

	public void CountMoreMoney(int fromCoin, int toCoin, int userInitCoins, int endUserCoins)
	{
		if (!(levelWinController == null))
		{
			MasterAudio.PlaySoundAndForget("EarnCoins");
			goldLabel.Init(fromCoin, toCoin, delegate
			{
				goldLabel.GetComponent<ParticleThrower>().InitDragonStadium((toCoin - fromCoin) / 10, true);
				gold.GetComponent<TweenScale>().PlayForward();
				StartCoroutine(IncreaseGold(userInitCoins, endUserCoins));
			});
			levelWinController.ButtonContainer.updateAnchors = UIRect.AnchorUpdate.OnEnable;
		}
	}

	private IEnumerator IncreaseGold(int fromCoin, int toCoin)
	{
		yield return new WaitForSeconds(kWaitAndBounceTime);
		goldBounce.gameObject.SetActive(true);
		goldBounce.Play();
		levelWinController.GetCoinsCollected(fromCoin, toCoin, 0f, kAnimCollectTime);
		yield return new WaitForSeconds(kWaitAndStopBounce);
		goldBounce.Stop();
		yield return new WaitForSeconds(kWaitAndExplosion);
		goldExplosion.gameObject.SetActive(true);
		goldExplosion.Play();
	}
}
