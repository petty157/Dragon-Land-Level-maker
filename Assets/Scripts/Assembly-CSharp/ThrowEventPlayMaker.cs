using System.Collections.Generic;
using UnityEngine;

public class ThrowEventPlayMaker : MonoBehaviour
{
	public string playMakerName;

	private PlayMakerFSM _playMakerFSM;

	private void Start()
	{
		List<PlayMakerFSM> fsmList = PlayMakerFSM.FsmList;
		for (int i = 0; i < fsmList.Count; i++)
		{
			if (fsmList[i].FsmName.Contains(playMakerName))
			{
				_playMakerFSM = fsmList[i];
				break;
			}
		}
	}

	public void ThrowEventPMaker(string name)
	{
		if (_playMakerFSM != null)
		{
			_playMakerFSM.SendEvent(name);
		}
	}
}
