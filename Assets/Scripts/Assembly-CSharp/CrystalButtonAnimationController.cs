using UnityEngine;

public class CrystalButtonAnimationController : MonoBehaviour
{
	public UISprite badge;

	public UISprite buttonGacha;

	public ParticleSystem ParticlesButton;

	public GameObject GachaAvailable;

	public GameObject GachaNotAvailable;

	private void LateUpdate()
	{
		if (!UserState.IsValid) return;
		badge.gameObject.SetActive(false);
		if (UserState.Instance.FreeGachaIsUnlocked && (UserState.Instance.FreeGachaAvailable || UserState.Instance.ViralGachaAvailable))
		{
			ParticlesButton.gameObject.SetActive(true);
			ParticlesButton.Play();
			buttonGacha.spriteName = "bt-orange_50";
			GachaAvailable.SetActive(true);
			GachaNotAvailable.SetActive(false);
			buttonGacha.GetComponent<TweenRotation>().enabled = true;
		}
		else
		{
			ParticlesButton.Stop();
			ParticlesButton.gameObject.SetActive(false);
			buttonGacha.spriteName = "bt-transparent_50";
			GachaAvailable.SetActive(false);
			GachaNotAvailable.SetActive(true);
			buttonGacha.GetComponent<TweenRotation>().enabled = false;
			buttonGacha.transform.localRotation = Quaternion.identity;
		}
	}
}
