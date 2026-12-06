using UnityEngine;

public class NGUIButtonController : MonoBehaviour
{
	public static void LockAndroidBackButton(bool lockAndroid)
	{
		if (UIController.IsValid)
		{
			if (lockAndroid)
			{
				UIController.Instance.LockBackButton();
			}
			else
			{
				UIController.Instance.UnLockBackButton();
			}
		}
	}
}
