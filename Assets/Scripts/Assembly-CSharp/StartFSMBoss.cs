using UnityEngine;

public class StartFSMBoss : MonoBehaviour
{
	public PlayMakerFSM FSM;

	public string FsmEvent = "Boss_Start";

	public void InitFSMBoss()
	{
		if (FSM != null)
		{
			FSM.SendEvent(FsmEvent);
		}
	}
}
