using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Decrease life")]
	public class HitEnemy : FsmStateAction
	{
		[RequiredField]
		public FsmObject objectValue;

		[RequiredField]
		public FsmInt DamageValue;

		public override void Reset()
		{
			objectValue = null;
			DamageValue = null;
		}

		public override void OnEnter()
		{
			GameObject gameObject = objectValue.Value as GameObject;
			if (objectValue != null && gameObject != null)
			{
				IEnemy component = gameObject.GetComponent<IEnemy>();
				if (component != null && DamageValue != null && component.Tier == IEnemy.EnemyTier.TBOSS)
				{
					component.TakesDamagePlayMaker(DamageValue.Value);
				}
			}
			Finish();
		}
	}
}
