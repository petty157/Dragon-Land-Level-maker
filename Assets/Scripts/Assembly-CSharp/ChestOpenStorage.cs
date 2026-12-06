using UnityEngine;

public class ChestOpenStorage : MonoBehaviour
{
	private enum PhaseOpening
	{
		NONE = 0,
		OPENING = 1,
		CLOSING = 2
	}

	public int idRecommended;

	private PhaseOpening _phaseOpening;

	private float TimeToOpen = 0.5f;

	private float _timeCount;

	private Transform tapa;

	private Vector3 ClosedRotation;

	private Vector3 OpenRotation;

	private bool _collided;

	private bool _destroy;

	private bool _showDestroyAnimation;

	private Transform chest;

	private void Start()
	{
		chest = base.transform;
		TutorialConfigData tutorialConfigDataById = GameData.Instance.GetTutorialConfigDataById(2);
		if ((bool)GetComponent<BoxCollider>())
		{
			if (UserState.Instance.ExistTutorial(tutorialConfigDataById.IdRootTutorial))
			{
				chest = base.transform.parent;
			}
			else
			{
				_destroy = true;
			}
		}
		if (!_destroy)
		{
			ParticleManager.Instance.CreatePoolParticles(ParticleGroup.CHEST);
			tapa = chest.GetChild(0).Find("prp_chest_lid_01");
			ClosedRotation = tapa.transform.rotation.eulerAngles;
			ClosedRotation.x = -90f;
			OpenRotation = ClosedRotation;
			OpenRotation.x = 0f;
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void ChangePhaseClose()
	{
		_phaseOpening = PhaseOpening.CLOSING;
		_timeCount = 0f;
		_showDestroyAnimation = true;
	}

	private void Update()
	{
		if (_phaseOpening == PhaseOpening.NONE)
		{
			return;
		}
		_timeCount += Time.deltaTime;
		Vector3 zero = Vector3.zero;
		float num = TimeToOpen;
		if (_phaseOpening == PhaseOpening.OPENING)
		{
			zero = Vector3.Lerp(ClosedRotation, OpenRotation, _timeCount / num);
		}
		else
		{
			num /= 2f;
			zero = Vector3.Lerp(OpenRotation, ClosedRotation, _timeCount / num);
		}
		tapa.rotation = Quaternion.Euler(zero);
		if (!(_timeCount >= num))
		{
			return;
		}
		if (_phaseOpening == PhaseOpening.OPENING)
		{
			CheckRecommended();
			if (TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.BOOSTER_CHEST, EnableDragon))
			{
				EventTrackerHelper.Funnel("GameEvent", 6005);
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
		}
		else
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
			SharedDataDragon.Instance.Chest = null;
			BoxCollider component = GetComponent<BoxCollider>();
			if ((bool)component)
			{
				component.enabled = false;
			}
			if (_showDestroyAnimation)
			{
				chest.gameObject.AddComponent<ChestDestroy>();
			}
		}
		_phaseOpening = PhaseOpening.NONE;
	}

	private void CheckRecommended()
	{
		if (idRecommended != -1)
		{
			SharedDataDragon.Instance.IdRecommendedItem = idRecommended;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!_collided && other.tag == "Player")
		{
			SharedDataDragon.Instance.Chest = this;
			other.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			_phaseOpening = PhaseOpening.OPENING;
			_timeCount = 0f;
			_timeCount = 0f;
			_collided = true;
		}
	}

	private void EnableDragon()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
	}
}
