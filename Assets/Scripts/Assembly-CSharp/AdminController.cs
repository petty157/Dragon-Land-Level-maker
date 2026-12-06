using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdminController : MonoBehaviour
{
	private static bool ExceptionThrown;

	public UILabel _nameScene;

	public UIButton button;

	private Color redAlpha = new Color(1f, 0f, 0f, 0.5f);

	private void Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		SharedDataDragon.Instance.adminController = this;
		Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
		_nameScene.text = activeScene.name;
		CheckButtonState();
		LogCallbackHandler.RegisterLogCallback(HandleLog);
	}

	private void OnDestroy()
	{
		LogCallbackHandler.UnregisterLogCallback(HandleLog);
	}

	private void OnLevelWasLoaded(int level)
	{
		Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
		_nameScene.SetText(activeScene.name);
		button.GetComponent<Collider>().enabled = true;
	}

	private void Update()
	{
		if (!button.GetComponent<Collider>().enabled)
		{
			button.GetComponent<Collider>().enabled = true;
		}
	}

	public void SetSceneName(string name)
	{
		_nameScene.text = name;
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		if (type == LogType.Exception)
		{
			ExceptionThrown = true;
			CheckButtonState();
		}
	}

	private void CheckButtonState()
	{
		if (ExceptionThrown)
		{
			button.defaultColor = redAlpha;
		}
	}
}
