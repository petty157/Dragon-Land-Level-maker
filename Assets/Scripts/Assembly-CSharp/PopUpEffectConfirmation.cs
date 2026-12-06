using UnityEngine;
using UnityEngine.SceneManagement;

public class PopUpEffectConfirmation : ViewController
{
	public UILabel labelText;

	public UITexture textureBase;

	private JoystickController _jc;

	private bool _tapButton;

	public static PopUpEffectConfirmation Create()
	{
		GameObject original = Resources.Load("Popups/PopUpConfirmation") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectConfirmation component = gameObject.GetComponent<PopUpEffectConfirmation>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		Time.timeScale = 0f;
		switch (GameData.Instance.IsInfiniteLivesEnabled())
		{
		case true:
			labelText.SetKey("LoseProgresion");
			textureBase.mainTexture = Resources.Load("gr-sad-dragon") as Texture2D;
			break;
		case false:
			labelText.SetKey("LoseLife");
			textureBase.mainTexture = Resources.Load("broken-heart") as Texture2D;
			break;
		}
	}

	public void onclickPlay()
	{
		if (!_tapButton)
		{
			IGameController.IGCInstance.LevelEnd(false);
			DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
			UserState.Instance.LevelComplete(0, false, false, true, false, (int)GameController.instance.GetTime(), GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, (!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID) : 0, false);
			Time.timeScale = 1f;
			UserState.Instance.LifeLost("Campaign");
			TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name);
			_tapButton = true;
		}
	}

	public override void OnClose()
	{
		if ((bool)_jc)
		{
			_jc.ActivateCurrentJoystick();
		}
		base.OnClose();
	}
}
