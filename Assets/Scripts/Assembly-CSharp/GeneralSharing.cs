using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

public class GeneralSharing : MonoBehaviour
{
	private void ScreenshotSaved(string text, string subject, string path)
	{
		UIController.Instance.HideBlockScreen();
	}

	private IEnumerator SaveAndShare(string imagenName, string text, string subject)
	{
		yield return new WaitForEndOfFrame();
#if UNITY_ANDROID && !UNITY_EDITOR
		AndroidJavaClass androidClass = new AndroidJavaClass("es.socialpoint.unity.utils.ShareUtils");
		androidClass.CallStatic("shareImage", Path.Combine(Application.persistentDataPath, imagenName), text, subject);
#endif
	}

	public void OnShareTextWithImage(Texture2D texture, string text, string subject)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}_{1}_{2}.png", "DRAGON_LAND", ScreenshotHandler.ScreenShotNumber++.ToString(), DateTime.Now.ToString("dd-MM-yy"));
		UIController.Instance.HideBlockScreen();
		PrototypeHelper.SaveFileToDisk(texture, stringBuilder.ToString());
		StartCoroutine(SaveAndShare(stringBuilder.ToString(), text, subject));
	}

	public void OnShareTextWithFile(string filePath)
	{
		StartCoroutine(SaveAndShare(filePath, string.Empty, string.Empty));
	}
}
