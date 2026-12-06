using UnityEngine;

public class HitEnemyPlayMaker : MonoBehaviour
{
	public PlayMakerFSM playMakerFSM;

	public string nameEventPlayMaker;

	public void EventTakesDamage()
	{
		if (playMakerFSM != null)
		{
			playMakerFSM.SendEvent(nameEventPlayMaker);
		}
	}
}
