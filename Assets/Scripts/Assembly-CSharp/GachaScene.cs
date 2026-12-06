using SocialPoint.ObjectPool;
using UnityEngine;

public class GachaScene : MonoBehaviour
{
	public GameObject rootGO;

	public ParticleSystem FreeWellParticleSystem;

	private void Awake()
	{
		if (rootGO == null)
		{
			rootGO = base.gameObject;
		}
		ServiceLocator.Instance.LoadingManager.LoadedLevelBc("gatcha_scene_02");
		NodemapScenesController.Instance.Gachascene = this;
		NodemapScenesController.Instance.LoadGachaUI();
	}

	private void Start()
	{
		DL_RuntimeVisualFix.FixAll();
		// Ensure gacha presentation timers (delta/unscaled) are not left paused by a prior popup.
		if (Time.timeScale <= 0f)
		{
			Time.timeScale = 1f;
		}
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.GIFT_CONTROLLER_CONSTANT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.GIFT_CONTROLLER).CreatePool(1);
		SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked = false;
		UIController.Instance.HideTopBlockScreen();
	}

	public void StopWellEffects()
	{
		if (FreeWellParticleSystem != null)
		{
			FreeWellParticleSystem.Stop();
		}
	}

	public void StartWellEffects()
	{
		if (FreeWellParticleSystem != null)
		{
			FreeWellParticleSystem.gameObject.SetActive(true);
			FreeWellParticleSystem.Play();
		}
	}
}
