using UnityEngine;

public class EnemyGhostMicroChallenge : MonoBehaviour
{
	private const int kAttackPower = 1000;

	private const string FastTrackGhostSource = "FastTrackGhost";

	private float _speed = 2.5f;

	private Rigidbody _myRigidbody;

	private void Start()
	{
		Object.Destroy(Object.Instantiate(Resources.Load("PFX_CartoonSpawn_dark"), base.transform.position, Quaternion.LookRotation(Vector3.up)), 5f);
		_myRigidbody = GetComponent<Rigidbody>();
		if (UserState.Instance.IsMicroSerieActive())
		{
			float asFloat = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_start_speed").AsFloat;
			float asFloat2 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_speed_per_level").AsFloat;
			float asFloat3 = GameData.Instance.GetGlobalMicroSeriesByKey("ghost_max_speed").AsFloat;
			_speed = asFloat + asFloat2 * (float)UserState.Instance.GetCurrentMicroSerie().LevelsCompleted;
			_speed = Mathf.Min(_speed, asFloat3);
		}
	}

	private void FixedUpdate()
	{
		if (!(IGameController.IGCInstance != null) || IGameController.IGCInstance.PlayerControllerProxyRef == null)
		{
			return;
		}
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (dragon != null)
		{
			if (IGameController.IGCInstance.LevelStarted)
			{
				Vector3 forward = dragon.transform.position + Vector3.up - base.transform.position;
				Vector3 position = base.transform.position + forward.normalized * _speed * Time.deltaTime;
				_myRigidbody.MovePosition(position);
				_myRigidbody.MoveRotation(Quaternion.LookRotation(forward));
			}
			if (!IGameController.IGCInstance || IGameController.IGCInstance.LevelEnded || dragon.GetLifePlayer().GetHP() <= 0)
			{
				Object.Destroy(Object.Instantiate(Resources.Load("PFX_CartoonSpawn_dark"), base.transform.position, Quaternion.LookRotation(Vector3.up)), 5f);
				Object.Destroy(base.gameObject);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			Vector3 hitFrom = component.transform.position - base.transform.position;
			component.DragonCollisionController.HitByTrap(hitFrom, 1000, "FastTrackGhost");
			component.Dead();
			GUIManager.instance.ShowInfoMessage(true, "tid_hit_by_ghost", Color.red);
			if ((bool)CameraController.Instance && CameraController.Instance.IsCameraScroll())
			{
				CameraController.Instance.StopCameraScroll();
			}
		}
	}
}
