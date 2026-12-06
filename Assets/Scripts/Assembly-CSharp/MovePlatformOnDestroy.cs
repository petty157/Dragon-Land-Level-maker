using UnityEngine;

public class MovePlatformOnDestroy : MonoBehaviour
{
	public MovingPlatform Platform;

	private void OnDestroy()
	{
		Platform.Quiet = false;
		EventController.instance.EventPlatformActivate(Platform);
	}
}
