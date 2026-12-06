using UnityEngine;
using UnityEngine.SceneManagement;

public class LogoAnimation : MonoBehaviour
{
	public SkeletonAnimation skeletonAnimation;
	private bool _launched;

	public void Start()
	{
		if (skeletonAnimation != null && skeletonAnimation.state != null)
		{
			skeletonAnimation.state.End += delegate
			{
				LaunchGame();
			};
		}
		// Fallback safety: guarantee game launches within 3.5 seconds even if animation event is missed
		Invoke("LaunchGame", 3.5f);
	}

	private void LaunchGame()
	{
		if (_launched) return;
		_launched = true;
		CancelInvoke("LaunchGame");
		SceneManager.LoadSceneAsync("StartScene");
	}
}
