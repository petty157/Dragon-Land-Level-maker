using DarkTonic.MasterAudio;
using UnityEngine;

public class RestartControllerMultiplayer : IRestartController
{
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
		stateMachineRestartDragon.AddCallback(1f, delegate
		{
			AppearDragonInTerrain(player, ref particle, false);
		});
		stateMachineRestartDragon.AddCallback(0.5f, delegate
		{
			UnlockPlayer(player, particle, false);
		});
	}

	public override void Revive(ProxyPlayer player)
	{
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

	protected override void PrepareDead(ProxyPlayer player, bool waterDeath, int damage)
	{
		bool needChangeCamera = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (player.GetDragon() == GetComponent<DragonCharacterController>())
		{
			MasterAudio.PlaySoundAndForget("GPDragonDeath");
		}
		if (waterDeath)
		{
			CreateParticlesWater(player);
		}
		CameraHelper.PrepareCamerasByWaterDead(player, needChangeCamera);
		CameraHelper.PrepareWaterCamera(player, true);
	}

	protected override void PrepareRestorePosition(ProxyPlayer player)
	{
		if (!(player.GetDragon() == null))
		{
			player.GetDragon().SetAnimatorBool("live", true);
			RestorePositionDead(player.GetDragon());
			UpdateBots(player);
			CheckRestoreCamera(player, false);
		}
	}
}
