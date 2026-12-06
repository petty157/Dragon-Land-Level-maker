using DarkTonic.MasterAudio;
using UnityEngine;

public class AnimationEventsBoss : MonoBehaviour
{
	private MoonBossActive _bossActive;

	private void Start()
	{
		_bossActive = GetComponentInParent<MoonBossActive>();
	}

	public void AttachHand()
	{
		if (_bossActive != null)
		{
			_bossActive.PutWeaponInHand();
		}
	}

	public void AttachHead()
	{
		if (_bossActive != null)
		{
			_bossActive.PutWeaponInHead();
		}
	}

	public void SoundShield()
	{
		MasterAudio.PlaySoundAndForget("BossEp10Shield");
	}

	public void BossSoundHit()
	{
		MasterAudio.PlaySoundAndForget("BossEp10StickHit");
	}

	public void BossSoundRoll()
	{
		MasterAudio.PlaySoundAndForget("BossEP10StickRoll");
	}

	public void SetFastSpeed()
	{
		_bossActive.SetSpeed();
	}

	public void SetInitSpeed()
	{
		_bossActive.SetInitSpeed();
	}

	public void CheckFinishState()
	{
		if (_bossActive.CanFinishAnimation())
		{
			_bossActive.FinishAnimation();
		}
	}

	public void IncrementDash()
	{
		_bossActive.IncrementDash();
	}

	public void DisableCollider()
	{
		_bossActive.DisableCollider();
	}

	public void EnableCollider()
	{
		_bossActive.EnableCollider();
	}
}
