using DarkTonic.MasterAudio;
using UnityEngine;

public class CollectableElementToGUI : MonoBehaviour
{
	public bool SpawnParticlePicked = true;

	public GameObject targetWidget;

	public OnFinishAction onFinishAction;

	public float timeToPlaceUI = 1.5f;

	public float speed = 60f;

	public float forwardCam = 19f;

	public ParticleManager.ParticleType particleType = ParticleManager.ParticleType.ITEM;

	public bool CoinSound;

	public bool SoundActive = true;

	private void Start()
	{
		if (GameController.instance.GuiMain != null)
		{
			MoveElementToGUI();
		}
	}

	private void MoveElementToGUI()
	{
		if (SpawnParticlePicked)
		{
			if (particleType == ParticleManager.ParticleType.ITEM)
			{
				ParticleManager.Instance.SpawnParticle(particleType, base.transform.position);
			}
			else if (!ScreenResolution.Instance.IsLowResolution)
			{
				ParticleManager.Instance.SpawnParticle(particleType, base.transform.position);
			}
		}
		if (CoinSound && SoundActive)
		{
			MasterAudio.PlaySoundAndForget("GPCoinSpawn");
		}
		else if (SoundActive)
		{
			MasterAudio.PlaySoundAndForget("GPExtraItem");
		}
		CollectableItemEffect collectableItemEffect = base.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = forwardCam;
		collectableItemEffect.TimeToPlaceUI = timeToPlaceUI;
		collectableItemEffect.RotationSpeed = speed;
		collectableItemEffect.SetFinishAction(PlaceItem);
		collectableItemEffect.SetPositionAction(PositionWidget);
		base.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
	}

	private void PlaceItem()
	{
		if (onFinishAction != null)
		{
			onFinishAction();
		}
	}

	public Vector3 PositionWidget()
	{
		Vector3 result = Vector3.zero;
		if (GameController.instance.GuiMain.MyCamera != null)
		{
			result = GameController.instance.GuiMain.MyCamera.WorldToViewportPoint(targetWidget.transform.position);
		}
		return result;
	}
}
