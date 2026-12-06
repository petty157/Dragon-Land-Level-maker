using UnityEngine;

public class CoinSpawn : MonoBehaviour
{
	public float _spawnOffset = 2f;

	public Vector3 directionSpawn = Vector3.up;

	public float time = 2f;

	public float speedSinceWidget = 60f;

	public float timeToPlaceUI = 1.5f;

	private Transform _finalTarget;

	[HideInInspector]
	public bool sound = true;

	private float _deltaTime;

	private bool _end;

	private void Update()
	{
		base.transform.Rotate(Vector3.up * Time.deltaTime * 360f);
		_deltaTime += Time.deltaTime;
		if (_end)
		{
			return;
		}
		if (_deltaTime < time)
		{
			base.transform.position += directionSpawn * _spawnOffset * Time.deltaTime * time;
			return;
		}
		CollectableElementToGUI collectableElementToGUI = base.gameObject.AddComponent<CollectableElementToGUI>();
		collectableElementToGUI.targetWidget = GameController.instance.GuiMain.CoinsSpriteGO;
		collectableElementToGUI.onFinishAction = SpawnParticle;
		collectableElementToGUI.SpawnParticlePicked = false;
		collectableElementToGUI.timeToPlaceUI = timeToPlaceUI;
		collectableElementToGUI.speed = speedSinceWidget;
		collectableElementToGUI.SoundActive = sound;
		collectableElementToGUI.CoinSound = true;
		_end = true;
		if (collectableElementToGUI.targetWidget != null)
		{
			_finalTarget = collectableElementToGUI.targetWidget.transform;
		}
	}

	private void SpawnParticle()
	{
		GameController.instance.CoinPicked();
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FRUIT_GUI, base.transform.position);
		if (gameObject != null)
		{
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
			gameObject.transform.parent = _finalTarget;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale *= 0.25f;
		}
		GetComponent<MeshRenderer>().enabled = false;
	}
}
