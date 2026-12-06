using UnityEngine;

public class EnemyMagnetZone : MagnetBehavior
{
	private void Start()
	{
		if (UserState.Instance.CurrentLevel <= (int)GameData.Instance.GetGlobalsEnemyByKey("enemy_tunning_max_level"))
		{
			GetComponent<SphereCollider>().radius *= GameData.Instance.GetGlobalsEnemyByKey("enemy_magnet_multiplier");
		}
		MagnetRadius = GetComponent<SphereCollider>().radius;
		MagnetForce = GameData.Instance.GetGlobalsEnemyByKey("enemy_magnet_force");
		EffectAirDown = true;
		DisableJoystickAlways = GameData.Instance.GetGlobalsEnemyByKey("always_disable_joystick") > 0f;
	}

	private void OnDrawGizmosSelected()
	{
	}
}
