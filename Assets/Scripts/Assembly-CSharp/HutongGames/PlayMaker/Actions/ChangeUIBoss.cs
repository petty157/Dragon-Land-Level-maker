using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	[Tooltip("Sets the icon boss")]
	[ActionCategory(ActionCategory.GUI)]
	public class ChangeUIBoss : FsmStateAction
	{
		[RequiredField]
		public FsmObject objectValue;

		public FsmString nameIcon;

		public override void Reset()
		{
			objectValue = null;
			nameIcon = null;
		}

		public override void OnEnter()
		{
			GameObject gameObject = objectValue.Value as GameObject;
			if (GUIMain.Instance != null && objectValue != null && gameObject != null && nameIcon != null && nameIcon.Value != string.Empty)
			{
				IEnemy component = gameObject.GetComponent<IEnemy>();
				if (component != null && component.Tier == IEnemy.EnemyTier.TBOSS)
				{
					GUIMain.Instance.ActivateBoss(component, nameIcon.Value);
				}
			}
			Finish();
		}
	}
}
