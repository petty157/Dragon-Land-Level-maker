using System.Collections;
using UnityEngine;

public class TransitionScreenController : MonoBehaviour
{
	private static TransitionType tType;

	private static string sceneName = string.Empty;

	private static bool withLoading;

	public UITexture backText;

	public UISprite loadingObject;

	public static void GoToInitScreen(bool reset = false, bool loading = true)
	{
#if UNITY_EDITOR
        if (DL_LevelMakerNativeSession.Active) { UnityEditor.EditorApplication.isPlaying = false; return; }
#endif
		if (reset && ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.Reset();
		}

		// When coming from LoginScene or StartScene, advance directly to InitScreen!
		string current = Application.loadedLevelName;
		if (current == "LoginScene" || current == "StartScene")
		{
			Debug.Log("[TransitionScreenController] Directly loading InitScreen from " + current);
			if (ServiceLocator.IsValid)
			{
				ServiceLocator.Instance.LoadInitScreen(reset);
				return;
			}
		}

		tType = TransitionType.INITSCREEN;
		withLoading = loading;
		GoTransitionScene();
	}

	public static void GoToScene(string scene, bool loading = true)
	{
		sceneName = scene;
		tType = TransitionType.SCENE;
		withLoading = loading;
		GoTransitionScene();
	}

	private static void GoTransitionScene()
	{
		EndLevelInfo.Instance.GenerateEndTexture();
		ServiceLocator.Instance.LoadingManager.LoadLevel("TransitionScene");
	}

	private void Awake()
	{
		AssignTexture();
	}

	private void AssignTexture()
	{
		if (backText != null)
		{
			Texture tex = EndLevelInfo.Instance.GetEndTexture(true);
			if (tex != null)
			{
				backText.mainTexture = tex;
				backText.color = new Color(0.15f, 0.15f, 0.18f, 1f); // Sleek dark overlay instead of pure white
			}
			else
			{
				backText.enabled = false;
			}
		}
	}

	private void Start()
	{
		StartCoroutine(Unload());
	}

	private void GoToNextScene()
	{
		switch (tType)
		{
		case TransitionType.INITSCREEN:
			Debug.Log("[TransitionScreenController] GoToNextScene: Loading InitScreen");
			if (ServiceLocator.IsValid)
			{
				ServiceLocator.Instance.LoadInitScreen();
			}
			else
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("InitScreen");
			}
			break;
		case TransitionType.SCENE:
			Debug.Log("[TransitionScreenController] GoToNextScene: Loading Scene " + sceneName);
			ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(sceneName);
			break;
		default:
			Debug.LogError("INVALID TRANSITION TYPE");
			break;
		}
	}

	private IEnumerator Unload()
	{
		yield return null;
		AsyncOperation asyncOp = Resources.UnloadUnusedAssets();
		while (!asyncOp.isDone)
		{
			yield return null;
		}
		GoToNextScene();
		if (withLoading && loadingObject != null)
		{
			loadingObject.gameObject.SetActive(true);
			TweenAlpha.Begin(loadingObject.gameObject, 0.2f, 1f).from = 0f;
		}
	}

	private void OnDestroy()
	{
		if (backText != null && backText.mainTexture != null)
		{
			Object.Destroy(backText.mainTexture);
		}
	}
}
