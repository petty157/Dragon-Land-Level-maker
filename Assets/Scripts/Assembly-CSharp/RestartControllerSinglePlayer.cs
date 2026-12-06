using DarkTonic.MasterAudio;
using UnityEngine;

public class RestartControllerSinglePlayer : IRestartController
{
	public override void Init()
	{
		SpawnPlayer spawnPlayer = Object.FindObjectOfType<SpawnPlayer>();
		if ((bool)spawnPlayer)
		{
			base.RotationSpawnPlayer = spawnPlayer.gameObject;
		}
		base.Init();
	}

	public override void RestartPlayer(ProxyPlayer player, bool waterDeath, int damage = 0)
	{
		StateMachineRestartDragon stateMachineRestartDragon = base.gameObject.AddComponent<StateMachineRestartDragon>();
		GameObject particle = null;
		SaveStateGame(player, true);
		stateMachineRestartDragon.AddCallback(0f, delegate
		{
			PrepareDead(player, waterDeath, damage);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			RestoreCameraOrientative(player);
		});
		stateMachineRestartDragon.AddCallback(1f, delegate
		{
			PrepareRestorePosition(player);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			AppearDragonInTerrain(player, ref particle, true);
		});
		stateMachineRestartDragon.AddCallback(0.5f, delegate
		{
			UnlockPlayer(player, particle, true);
		});
	}

	public override void Revive(ProxyPlayer player)
	{
		if (GameController.instance != null)
		{
			GameController.instance.ThrowEventPMaker("Revive");
		}
		StateMachineRestartDragon stateMachineRestartDragon = base.gameObject.AddComponent<StateMachineRestartDragon>();
		GameObject particle = null;
		SaveStateGame(player, false);
		stateMachineRestartDragon.AddCallback(0f, delegate
		{
			PrepareRevive(player);
		});
		stateMachineRestartDragon.AddCallback((!CameraHelper.IsCameraScroll()) ? 0f : 0.5f, delegate
		{
			PrepareRestorePosition(player);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			AppearDragonInTerrain(player, ref particle, true);
		});
		stateMachineRestartDragon.AddCallback(0.5f, delegate
		{
			UnlockPlayer(player, particle, true);
		});
	}

	protected override void SoundRespawn(ProxyPlayer player)
	{
		if (player == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			MasterAudio.PlaySoundAndForget("GPRespawn");
		}
	}

	protected override void RestorePositionDead(DragonCharacterController dcc)
	{
		base.RestorePositionDead(dcc);
	}

	protected override void PrepareRestorePosition(ProxyPlayer player)
	{
		if (HaveToRespawn(player))
		{
			player.GetDragon().SetAnimatorBool("live", true);
			player.GetDragon().ResetAnimatorTrigger("Death");
			if ((bool)base.TeleportReturnRevive)
			{
				player.GetDragon().GetInputController().IgnoreInput = true;
				base.TeleportReturnRevive.ResetRoomByDead();
				base.TeleportReturnRevive = null;
				base.ForceZoneUnsafeBySecretRoom = false;
			}
			RestorePositionDead(player.GetDragon());
			if (IGameController.IGCInstance.Is2DLevel)
			{
				if ((bool)base.RotationSpawnPlayer)
				{
					player.GetDragon().transform.rotation = base.RotationSpawnPlayer.transform.rotation;
				}
				player.GetDragon().transform.Rotate(Vector3.up * 90f);
			}
			CheckRestoreCamera(player, true);
			UpdateBots(player);
		}
		else
		{
			UIController.Instance.HideBlockScreen();
		}
	}

	protected override void PrepareRevive(ProxyPlayer player)
	{
		if (!player.GetDragon().DragonSafePositionController.IsInWater && (bool)CameraController.Instance && !base.TeleportReturnRevive && !IGameController.IGCInstance.Is2DLevel)
		{
			CameraController.Instance.SavePositionDead();
		}
		player.GetDragon().GetCollisionController().TemporallyInmuneInGUIScene(3f);
		player.GetDragon().DragonSafePositionController.IsInWater = false;
		player.GetDragon().SetAnimatorBool("live", true);
		CameraHelper.RestoreParametersCameraScrolling();
	}
}
