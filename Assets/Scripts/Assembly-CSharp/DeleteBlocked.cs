using UnityEngine;

public class DeleteBlocked : MonoBehaviour
{
	public GameObject enemy;

	private bool _destroy;

	private bool _disableTutorial;

	private bool _startCallback;

	private void Update()
	{
		if (!_startCallback)
		{
			TutorialController instance = TutorialController.instance;
			if ((bool)instance)
			{
				GUITutorial tutorialScreen = instance.GetTutorialScreen();
				if ((bool)tutorialScreen && tutorialScreen.TutorialText.gameObject.activeSelf)
				{
					_startCallback = true;
					tutorialScreen.OnDissapear += OnDisappear;
				}
			}
		}
		if (!enemy && !_destroy)
		{
			TutorialController.instance.TutorialEventComplete();
			_destroy = true;
			Object.Destroy(base.gameObject);
		}
	}

	private bool OnDisappear()
	{
		if (!_disableTutorial)
		{
			float num = Vector3.SqrMagnitude(GameController.instance.PlayerControllerProxyRef.GetDragon().transform.position - enemy.transform.position);
			if (num < GameData.Instance.GetGlobalsEnemyByKey("distance_sqrt_delete_enemy", 100f))
			{
				_disableTutorial = true;
				return true;
			}
		}
		return false;
	}
}
