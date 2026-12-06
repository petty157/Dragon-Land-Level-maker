using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class IRestartController : MonoBehaviour
{
	private const float kOfffsetRaycast = 2f;

	protected const float kTimeDelayPreparation = 0f;

	protected const float kTimeDelayCameraOriented = 0.3f;

	protected const float kTimeDelayRestorePosition = 1f;

	protected const float kTimeDelayAppearParticle = 0.3f;

	protected const float kTimeDelayUnlockControls = 0.5f;

	protected const float kTimeDelayRevive = 0.5f;

	private Transform _safePositionOverride;

	public bool ForceZoneUnsafeBySecretRoom { get; set; }

	public RoomController TeleportReturnRevive { get; set; }

	public Vector3 LastSafePosition { get; set; }

	public Quaternion LastSafeRotation { get; set; }

	public Quaternion RotationDefaultCamera { get; set; }

	public GameObject RotationSpawnPlayer { get; set; }

	public virtual void Init()
	{
		ForceZoneUnsafeBySecretRoom = false;
		LastSafePosition = Vector3.zero;
		LastSafeRotation = Quaternion.identity;
		RotationDefaultCamera = Quaternion.identity;
	}

	public virtual void RestartPlayer(ProxyPlayer player, bool waterDeath, int damage = 0)
	{
	}

	public virtual void Revive(ProxyPlayer player)
	{
	}

	protected virtual void PrepareRevive(ProxyPlayer player)
	{
	}

	public void SetForcePosition(Transform safePositionOverride)
	{
		_safePositionOverride = safePositionOverride;
	}

	public void ResetPosition()
	{
		RestorePositionDead(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon());
	}

	public void StopTimerByDead()
	{
		if ((bool)TeleportReturnRevive)
		{
			TeleportReturnRevive.StopTimer();
		}
	}

	protected virtual void RestorePositionDead(DragonCharacterController dcc)
	{
		dcc.transform.rotation = dcc.DragonSafePositionController.GetSafeRotation();
		RestorePosition(dcc);
		dcc.transform.setPositionInGround();
		dcc.DragonMovementController.ResetMovement();
	}

	protected void RestorePosition(DragonCharacterController dcc)
	{
		Vector3 position = dcc.DragonSafePositionController.GetSafePosition();
		Vector3 vector = ((!IGameController.IGCInstance.Is2DLevel) ? dcc.transform.forward : Vector3.right);
		Vector3 position2 = position - vector * 2f;
		dcc.transform.position = position2;
		if (!PhysicsHelper.IsCollisionTerrain(dcc.transform) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f) || !dcc.DragonSafePositionController.DragonIsInsideSafeZone(true))
		{
			position2 = position + vector * 2f;
			dcc.transform.position = position2;
			if (!PhysicsHelper.IsCollisionTerrain(dcc.transform) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f) || !dcc.DragonSafePositionController.DragonIsInsideSafeZone(true))
			{
				dcc.transform.position = position;
			}
		}
		if (IGameController.IGCInstance.ForceRespawnWithoutOffset)
		{
			dcc.transform.position = position;
		}
		if (!PhysicsHelper.IsGroundCollision(position, 2f) && dcc.DragonSafePositionController.GetMinDistanceSafepositions(ref position))
		{
			position = PhysicsHelper.GetGroundCollision(position);
			dcc.transform.position = position;
		}
		if (_safePositionOverride != null)
		{
			dcc.transform.position = _safePositionOverride.transform.position;
			dcc.transform.rotation = _safePositionOverride.transform.rotation;
		}
	}

	protected void UpdateBots(ProxyPlayer player)
	{
		if (player.GetDragon().IsBot)
		{
			player.GetDragon().GetComponent<DragonMovementControllerBot>().ResetPathInPosition();
		}
	}

	protected void SaveStateGame(ProxyPlayer player, bool saveCamera)
	{
		bool isInWater = player.GetDragon().DragonSafePositionController.IsInWater;
		player.GetDragon().DragonSafePositionController.IsInWater = true;
		player.GetDragon().GetInputController().IgnoreInput = true;
		if ((bool)CameraController.Instance && (saveCamera || !isInWater))
		{
			CameraController.Instance.SavePositionDead();
		}
	}

	protected virtual void PrepareDead(ProxyPlayer player, bool waterDeath, int damage)
	{
		if (player.GetDragon() == null)
		{
			return;
		}
		bool needChangeCamera = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		int lifes = PrototypeHelper.GetLifes(player);
		if (lifes > 0)
		{
			if (player.GetDragon() == GetComponent<DragonCharacterController>())
			{
				MasterAudio.PlaySoundAndForget("GPDragonDeath");
			}
			if (waterDeath)
			{
				CreateParticlesWater(player);
			}
			bool takeDamage = !PrototypeHelper.IsRaceType() && waterDeath;
			CheckTakeDamage(player, takeDamage, damage);
			CameraHelper.PrepareCamerasByWaterDead(player, needChangeCamera);
		}
		CameraHelper.PrepareWaterCamera(player, true);
	}

	protected void RestoreCameraOrientative(ProxyPlayer player)
	{
		if (!(player.GetDragon() == null))
		{
			bool needChangeCamera = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			CameraHelper.RestoreKinematicCamera(needChangeCamera);
		}
	}

	protected virtual void PrepareRestorePosition(ProxyPlayer player)
	{
	}

	protected bool HaveToRespawn(ProxyPlayer player)
	{
		int lifes = PrototypeHelper.GetLifes(player);
		return lifes >= 1 || UserState.Instance.CurrentLevel == 1;
	}

	protected void AppearDragonInTerrain(ProxyPlayer player, ref GameObject particle, bool needCheckLive)
	{
		if (!(player.GetDragon() == null) && (!needCheckLive || HaveToRespawn(player)))
		{
			particle = Object.Instantiate(ResourcesEx.Load("tornado_spawn"), player.GetDragon().transform.position, Quaternion.identity) as GameObject;
			if (player != null)
			{
				SoundRespawn(player);
			}
			player.GetDragon().DragonSafePositionController.IsInWater = false;
			UIController.Instance.HideBlockScreen();
		}
	}

	protected virtual void SoundRespawn(ProxyPlayer player)
	{
	}

	protected void UnlockPlayer(ProxyPlayer player, GameObject particle, bool needCheckLife)
	{
		if (!(player.GetDragon() == null) && (!needCheckLife || HaveToRespawn(player)))
		{
			if (particle != null)
			{
				particle.GetComponentInChildren<ParticleSystem>().Stop();
				Object.Destroy(particle, 1f);
			}
			if (player != null)
			{
				player.GetDragon().GetInputController().IgnoreInput = false;
			}
		}
	}

	protected void CheckRestoreCamera(ProxyPlayer player, bool needCheckLife)
	{
		if (needCheckLife && !HaveToRespawn(player))
		{
			return;
		}
		bool flag = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (flag)
		{
			if (!CameraController.Instance)
			{
				StartCoroutine(ResetCamera(player));
			}
			else
			{
				CameraController.Instance.RestorePositionDead(false);
			}
		}
		CameraHelper.RestoreTriggerCameraOld(flag);
		CameraHelper.PrepareWaterCamera(player, false);
	}

	protected IEnumerator ResetCamera(ProxyPlayer player)
	{
		yield return new WaitForSeconds(0.4f);
		Vector3 eulerAngles = RotationDefaultCamera.eulerAngles;
		eulerAngles.z = 0f;
		Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
		if ((bool)Camera.main.transform.GetComponent<CameraOrientativeTrigger>())
		{
			Camera.main.transform.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = true;
		}
	}

	private void CheckTakeDamage(ProxyPlayer player, bool takeDamage, int damage)
	{
		if (takeDamage)
		{
			player.GetDragon().GetCollisionController().FellIntoWater(damage);
		}
	}

	protected void CreateParticlesWater(ProxyPlayer player)
	{
		GameObject obj = Object.Instantiate(ResourcesEx.Load("deathWater"), player.GetDragon().transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject;
		GameObject obj2 = Object.Instantiate(ResourcesEx.Load("water_explosion"), player.GetDragon().transform.position, player.GetDragon().transform.rotation) as GameObject;
		Object.Destroy(obj2, 5f);
		Object.Destroy(obj, 5f);
	}
}
