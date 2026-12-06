public class BoxMagnetZone : MagnetBehavior
{
	private void Start()
	{
		MagnetRadius = 3.5f;
		MagnetForce = GameData.Instance.GetGlobalSettingsByKey("box_magnet_force");
		EffectAirUp = true;
	}
}
