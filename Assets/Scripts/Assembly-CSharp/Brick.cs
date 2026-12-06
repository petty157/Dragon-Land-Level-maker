using DarkTonic.MasterAudio;
using UnityEngine;

public class Brick : MonoBehaviour
{
	private const float TimeToPlaceUI = 1.5f;

	[HideInInspector]
	public int idSpawn;

	private GameObject parent;

	private float speed = 60f;

	private float ForwardCam = 17f;

	private bool _firstEnter = true;

	private GameObject widget;

	private void Start()
	{
		parent = base.transform.parent.gameObject;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _firstEnter)
		{
			_firstEnter = false;
			CatchCollectableBrick();
		}
	}

	public void CatchCollectableBrick(bool applyLabelBrick = true)
	{
		GameController.instance.GameMode.SetElementToGUI(parent);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, parent.transform.position);
		MasterAudio.PlaySoundAndForget("GPExtraItem");
		GetFinalPositionWidget();
		CollectableItemEffect collectableItemEffect = parent.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = ForwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = speed;
		collectableItemEffect.SetFinishAction(PlaceItem);
		collectableItemEffect.SetPositionAction(PositionWidget);
		GameController.instance.GuiMain.ItemsGenericVisualContainer.KTimeShown = 1.25f;
		GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowAndHide();
		if (applyLabelBrick)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("LabelCollectedBrick")) as GameObject;
			gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.GetComponent<UILabel>().text = "+" + 0 + " Brick";
		}
		parent.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		Shadow component = GetComponent<Shadow>();
		if ((bool)component)
		{
			Object.Destroy(component);
		}
	}

	private void PlaceItem()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("Brick_GUI")) as GameObject;
		gameObject.transform.localScale = parent.transform.localScale;
		GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowCollectableItemInWidget(gameObject, widget);
		GameController.instance.GameMode.RemoveElementToGUI(parent);
		Object.Destroy(parent);
	}

	private void GetFinalPositionWidget()
	{
		widget = GameController.instance.GuiMain.ItemsGenericVisualContainer.GetGameObjectCurrentNewWidget();
	}

	private Vector3 PositionWidget()
	{
		return GameController.instance.GuiMain.ItemsGenericVisualContainer.GetViewportPositionForSpawnItem(widget);
	}
}
