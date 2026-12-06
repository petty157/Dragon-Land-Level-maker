using System.Collections.Generic;

public class TutorialStepRemoveComplementary : TutorialStep
{
	private List<int> _tutorialsToRemove;

	public TutorialStepRemoveComplementary(TutorialStepData step)
		: base(step)
	{
		_tutorialsToRemove = new List<int>();
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_tutorialsToRemove.Add(array[i].ToInt());
			}
		}
	}

	public override void OnBegin()
	{
		OnEnd();
	}

	private void RemoveComplementaryTutorials()
	{
		for (int i = 0; i < _tutorialsToRemove.Count; i++)
		{
			TutorialManager.Instance.SkipTutorial(_tutorialsToRemove[i]);
		}
	}

	public override void OnEnd()
	{
		RemoveComplementaryTutorials();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
