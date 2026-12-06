using UnityEngine;

namespace DarkTonic.MasterAudio
{
	public class MechanimStateSounds : StateMachineBehaviour
	{
		public bool SoundFollowsObject;

		[SoundGroup]
		public string enterSoundGroup;

		[SoundGroup]
		public string exitSoundGroup;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (SoundFollowsObject)
			{
				MasterAudio.PlaySound3DFollowTransformAndForget(enterSoundGroup, animator.transform);
			}
			else
			{
				MasterAudio.PlaySound3DAtTransformAndForget(enterSoundGroup, animator.transform);
			}
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (SoundFollowsObject)
			{
				MasterAudio.PlaySound3DFollowTransformAndForget(exitSoundGroup, animator.transform);
			}
			else
			{
				MasterAudio.PlaySound3DAtTransformAndForget(exitSoundGroup, animator.transform);
			}
		}
	}
}
