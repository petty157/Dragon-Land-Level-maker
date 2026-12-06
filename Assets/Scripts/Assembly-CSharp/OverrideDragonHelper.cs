public class OverrideDragonHelper
{
	public static bool NeedOverrideDragon(int levelId, ref int idDragon)
	{
#if UNITY_EDITOR
        if(DL_LevelMakerNativeSession.FreeLevelActive)return false;
#endif
		return GameData.Instance.GetDragonOverrideInLevel(levelId, ref idDragon);
	}
}
