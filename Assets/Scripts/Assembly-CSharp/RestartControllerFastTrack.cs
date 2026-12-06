using UnityEngine;

public class RestartControllerFastTrack : IRestartController
{
	public override void RestartPlayer(ProxyPlayer player, bool waterDeath, int damage = 0)
	{
		StateMachineRestartDragon stateMachineRestartDragon = base.gameObject.AddComponent<StateMachineRestartDragon>();
		SaveStateGame(player, true);
		stateMachineRestartDragon.AddCallback(0f, delegate
		{
			PrepareDead(player, waterDeath, damage);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			RestoreCameraOrientative(player);
		});
	}

	public override void Revive(ProxyPlayer player)
	{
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
			player.GetDragon().GetCollisionController().InfiniteInmune(false);
		});
	}

	protected override void RestorePositionDead(DragonCharacterController dcc)
	{
		Transform transform = Object.FindObjectOfType<SpawnPlayer>().transform;
		dcc.DragonSafePositionController.RestorePositionDead(transform.position, transform.rotation);
		base.RestorePositionDead(dcc);
	}

	protected override void PrepareRestorePosition(ProxyPlayer player)
	{
		player.GetDragon().SetAnimatorBool("live", true);
		RestorePositionDead(player.GetDragon());
		if (IGameController.IGCInstance.Is2DLevel)
		{
			player.GetDragon().transform.Rotate(Vector3.up * 90f);
		}
		CheckRestoreCamera(player, false);
	}

	protected override void PrepareRevive(ProxyPlayer player)
	{
		player.GetDragon().DragonSafePositionController.IsInWater = false;
		player.GetDragon().SetAnimatorBool("live", true);
		CameraHelper.RestoreParametersCameraScrolling();
	}
}
