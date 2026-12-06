using DarkTonic.MasterAudio;

namespace HutongGames.PlayMaker.Actions
{
	[Tooltip("Play Sound with Master Audio")]
	[ActionCategory(ActionCategory.Audio)]
	public class PlaySoundMasterAudio : FsmStateAction
	{
		[RequiredField]
		public FsmString nameAudio;

		public override void Reset()
		{
			nameAudio = new FsmString();
		}

		public override void OnEnter()
		{
			MasterAudio.PlaySoundAndForget(nameAudio.Value);
			Finish();
		}
	}
}
