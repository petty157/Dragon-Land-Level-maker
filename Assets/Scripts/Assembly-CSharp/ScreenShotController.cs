using System;
using System.IO;
using UnityEngine;

public class ScreenShotController : MonoBehaviour
{
	private const string startScreenShotFileName = "BASE_SCREENSHOT.png";

	public Texture2D startScreenShotTexture;

	private FirstUseScreenShot firstUseScreenShot = FirstUseScreenShot.UseFirstScreenShotToMemory;

	private string _textToShare = string.Empty;

	private string _subjectToShare = string.Empty;

	private GeneralSharing generalSharing;

	private static ScreenShotController _instance;

	private SharePolaroidController _spc;

	public static ScreenShotController Instance
	{
		get
		{
			return _instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return _instance != null;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	public void MakeFirstScreenShot()
	{
		if (firstUseScreenShot == FirstUseScreenShot.UseFirstScreenShotToFile)
		{
			PrototypeHelper.GetScreenShotTextureAndSave(Camera.main, "BASE_SCREENSHOT.png", true, true);
			return;
		}
		UnloadScreenShot();
		startScreenShotTexture = PrototypeHelper.GetScreenShotTexture(Camera.main, true, true);
	}

	private void UnloadScreenShot()
	{
		if (startScreenShotTexture != null)
		{
			UnityEngine.Object.Destroy(startScreenShotTexture);
			startScreenShotTexture = null;
		}
	}

	public Texture2D GetFirstTexture()
	{
		if (firstUseScreenShot == FirstUseScreenShot.UseFirstScreenShotToFile)
		{
			string path = Path.Combine(Application.persistentDataPath, "BASE_SCREENSHOT.png");
			byte[] array = File.ReadAllBytes(path);
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGB24, false);
			if (array != null)
			{
				texture2D.LoadImage(array);
				return texture2D;
			}
			return null;
		}
		return startScreenShotTexture;
	}

	public void GeneralShare(Texture2D text)
	{
		UIController.Instance.HideBlockScreen();
		generalSharing.OnShareTextWithImage(text, _textToShare, _subjectToShare);
	}

	public void DeletePolaroid()
	{
		if (_spc != null)
		{
			UnityEngine.Object.Destroy(_spc.gameObject);
		}
	}

	public void ShareScreenShot(Transform parent, Texture2D texture, string TextToShare, string SubjectToShare, Action afterShareAction, Action afterFailShareAction)
	{
		_textToShare = TextToShare;
		_subjectToShare = SubjectToShare;
		if (generalSharing == null)
		{
			generalSharing = base.gameObject.AddComponent<GeneralSharing>();
		}
		if (_spc == null)
		{
			_spc = UnityEngine.Object.FindObjectOfType<SharePolaroidController>();
		}
		if (generalSharing != null)
		{
			if (_spc == null)
			{
				GameObject original = Resources.Load("SharePolaroidUI") as GameObject;
				GameObject gameObject = UnityEngine.Object.Instantiate(original);
				gameObject.transform.parent = parent;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localPosition = Vector3.zero;
				_spc = gameObject.GetComponent<SharePolaroidController>();
				_spc.Init(texture, afterShareAction, afterFailShareAction);
			}
			else
			{
				generalSharing.OnShareTextWithImage(texture, _textToShare, _subjectToShare);
			}
		}
		else
		{
			UIController.Instance.HideBlockScreen();
		}
	}

	public void Clear()
	{
		UnloadScreenShot();
		if (generalSharing != null)
		{
			UnityEngine.Object.Destroy(generalSharing);
			generalSharing = null;
		}
	}
}
